// Buttressed Core in an Earthquake: after the Burj Khalifa in Dubai, 160 storeys of concrete walls, three
// wings round a hexagonal core, and a steel spire, shaken along x by the first 20 s of El Centro 1940.
// https://alpaca4d.github.io/examples/buttressed-core-earthquake/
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
// From Shared/Earthquakes: wings of 9 m modules stepping back one after another, a 220 m
// spire, and each floor's mass, 900 kg/m² of its area, shared between its nodes.
var tower = Structures.Buttressed(core: 12, corridor: 6, wingWidth: 26, module: 9, modules: 6, storeys: 160, storeyHeight: 3.7,
                                  spire: 220, floorMass: 900);

// --- materials and sections ---
// 800 mm concrete walls, concrete columns and beams, a steel spire.
var concrete = (IUniaxialMaterial)MaterialLibraryElastic("C30_37");
var steel = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var wall = PlateFiberSection("800 mm", 0.8, ElasticIsotropic("Concrete", 30e6, 30e6 / 2.4, 0.2, 2500));
var column = RectangleCS("Column 1.2 x 1.2 m", 1.2, 1.2, concrete);
var beam = RectangleCS("Beam 0.6 x 1 m", 0.6, 1.0, concrete);
var mast = CircleCS("Spire tube 8 m x 60 mm", 8.0, 0.06, steel);

// --- elements ---
var elements = new List<IElement>();
elements.AddRange(tower.Walls.SelectMany(mesh => ASDShell(mesh, wall)));
elements.AddRange(tower.Columns.Select(line => ForceBeamColumn(line, column)));
elements.AddRange(tower.Beams.Select(line => ForceBeamColumn(line, beam)));
elements.AddRange(tower.Spire.Select(line => ForceBeamColumn(line, mast)));

// --- constraints and supports ---
// Built in at the ground; every floor a rigid diaphragm, moved by one of its nodes.
var supports = tower.Feet.Select(p => Support(p)).ToList();
var floors = tower.Floors.Zip(tower.Masters, (floor, master) => RigidDiaphragm(floor, retainedPoint: master)).ToList();

// --- masses and loads ---
// The floors' masses, and the ground motion: El Centro along x (Shared/ElCentro.cs).
var masses = tower.MassPoints.Zip(tower.Masses, (point, mass) => MassPoint(point, mass));
var (times, accelerations, steps) = ElCentro.First(duration: 20.0, scale: 1.0);
var quake = UniformExcitation(Direction.X, PathTimeSeries(times, accelerations), name: "El Centro along X");

// --- model ---
// Record the displacements alone.
var recorder = MPCORecorder(nodeResults: new[] { "displacement" }, elementResults: new string[0]);
var model = AssembleModel(elements, supports, masses.Cast<object>().Append(quake), floors, new[] { recorder });

// --- analysis ---
// Newmark, 0.02 s steps, Rayleigh damping of 2% at 0.14 Hz and 2 Hz.
double w1 = 2 * Math.PI * 0.14, w2 = 2 * Math.PI * 2.0, zeta = 0.02;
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
    .Save("buttressed-core-earthquake.html");
