// Outrigger Tower in an Earthquake: after Taipei 101, 101 storeys of a braced steel core tied to super
// columns by outrigger trusses, with a tuned mass damper, shaken along x by all 31 s of El Centro 1940.
// https://alpaca4d.github.io/examples/outrigger-tower-earthquake/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Collections.Generic;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using Alpaca4d.Loads;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// From Shared/Earthquakes: eight flaring modules of eight storeys, a 660 t damper hung from the
// 92nd floor, and each floor's mass, 800 kg/m² of its area, shared between its nodes.
var tower = Structures.Outrigger(storeyHeight: 4.2, width: 25, flare: 4, damperMass: 660, damperPeriod: 9.7, damperDamping: 8,
                                 floorMass: 800);

// --- materials and sections ---
// Steel boxes and HEM sections.
var steel = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var coreColumn = RectangleHollowCS("Core column box 1200 x 80", 1.2, 1.2, 0.08, 0.08, 0.08, steel);
var hem600 = SteelSectionLibrary("HEM600", steel);
var coreBrace = RectangleHollowCS("Brace box 800 x 60", 0.8, 0.8, 0.06, 0.06, 0.06, steel);
var superColumn = RectangleHollowCS("Super column 2400 x 3000 x 200", 2.4, 3.0, 0.2, 0.2, 0.2, steel);
var outriggerBox = RectangleHollowCS("Outrigger box 1200 x 80", 1.2, 1.2, 0.08, 0.08, 0.08, steel);
var hem1000 = SteelSectionLibrary("HEM1000", steel);
var rod = CircleCS("Rod 300 mm", 0.3, 0.15, steel);

// --- elements ---
var elements = new List<IElement>();
elements.AddRange(tower.CoreColumns.Select(line => ForceBeamColumn(line, coreColumn)));
elements.AddRange(tower.CoreBeams.Select(line => ForceBeamColumn(line, hem600)));
elements.AddRange(tower.CoreBraces.Select(line => ForceBeamColumn(line, coreBrace)));
elements.AddRange(tower.Supers.Select(line => ForceBeamColumn(line, superColumn)));
elements.AddRange(tower.Perimeter.Select(line => ForceBeamColumn(line, hem600)));
elements.AddRange(tower.Rings.Select(line => ForceBeamColumn(line, hem600)));
elements.AddRange(tower.Outriggers.Select(line => ForceBeamColumn(line, outriggerBox)));
elements.AddRange(tower.Hangers.Select(line => ForceBeamColumn(line, hem1000)));

// --- sections and elements ---
// The damper: a rod holds the mass up, and a link swings it across the rod, along its local y and z
// (directions 2 and 3), each a spring and a dashpot: an elastic material with damping, tuned to the damper.
elements.AddRange(tower.Damper.Select(line => Truss(line, rod)));
var springs = new IUniaxialMaterial[]
{
    UniaxialElastic("Damper spring one way", e: tower.Stiffness, eNeg: tower.Stiffness, eta: tower.Dashpot),
    UniaxialElastic("Damper spring the other", e: tower.Stiffness, eNeg: tower.Stiffness, eta: tower.Dashpot),
};
elements.AddRange(SpringLink(tower.Damper, springs, direction: new[] { 2, 3 }));

// --- constraints and supports ---
// Built in at the ground; every floor a rigid diaphragm, moved by one of its nodes.
var supports = tower.Feet.Select(p => Support(p)).ToList();
var floors = tower.Floors.Zip(tower.Masters, (floor, master) => RigidDiaphragm(floor, retainedPoint: master)).ToList();

// --- masses and loads ---
// The floors' masses and the damper's, and the ground motion: El Centro along x (Shared/ElCentro.cs).
var masses = tower.MassPoints.Zip(tower.Masses, (point, mass) => MassPoint(point, mass))
    .Append(MassPoint(tower.DamperPoint, tower.DamperMasses));
var (times, accelerations, steps) = ElCentro.First(duration: 31.0, scale: 1.0);
var quake = UniformExcitation(Direction.X, PathTimeSeries(times, accelerations), name: "El Centro along X");

// --- model ---
// Record the displacements alone.
var recorder = MPCORecorder(nodeResults: new[] { "displacement" }, elementResults: new string[0]);
var model = AssembleModel(elements, supports, masses.Cast<object>().Append(quake), floors, new[] { recorder });

// --- analysis ---
// Newmark, 0.02 s steps, Rayleigh damping of 2% at 0.1 Hz and 2 Hz. Minutes on an OpenSees with Mumps,
// hours on OpenSees 3.8.0, which has none.
double w1 = 2 * Math.PI * 0.1, w2 = 2 * Math.PI * 2.0, zeta = 0.02;
var settings = AnalysisSettings(
    damping: Damping(2 * zeta * w1 * w2 / (w1 + w2), betaKComm: 2 * zeta / (w1 + w2)),
    algorithm: AlgorithmType.Linear,
    integrator: Newmark(),
    analysisType: AnalysisType.Transient,
    analysisSteps: AnalysisStep(steps, dt: ElCentro.Dt));
var solved = RunAnalysis(model, settings);

// --- results ---
// The tower at step 150, 3.02 s in. The page's slider plays the earthquake.
var displacements = NodalDisplacements(solved, step: 150);
Console.WriteLine($"Largest displacement at 3.02 s: {displacements.Displacement.Max(d => d.Length) * 1000:F0} mm");

// --- web page ---
ModelView(solved, step: 150, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 20)
    .Save("outrigger-tower-earthquake.html");
