// Bundled Tube in an Earthquake: after the Willis Tower in Chicago, nine square steel tubes of 108 storeys
// at the most, each floor a rigid diaphragm carrying its mass, shaken along x by all 31 s of El Centro 1940.
// https://alpaca4d.github.io/examples/bundled-tube-earthquake/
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
// From Shared/Earthquakes: tubes of 22.86 m stopping at the 50th, 66th, 90th and 108th floors,
// belt trusses at three floors, and each floor's mass, 800 kg/m² of its area, shared between its nodes.
var tower = Structures.Bundled(tube: 22.86, bays: 5, storeys: 108, storeyHeight: 4.09, floorMass: 800);

// --- materials and sections ---
// Steel box columns, HEM1000 spandrels and box braces in the belts.
var steel = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var column = RectangleHollowCS("Column box 900 x 60", 0.9, 0.9, 0.06, 0.06, 0.06, steel);
var spandrel = SteelSectionLibrary("HEM1000", steel);
var brace = RectangleHollowCS("Brace box 600 x 40", 0.6, 0.6, 0.04, 0.04, 0.04, steel);

// --- elements ---
var elements = new List<IElement>();
elements.AddRange(tower.Columns.Select(line => ForceBeamColumn(line, column)));
elements.AddRange(tower.Spandrels.Select(line => ForceBeamColumn(line, spandrel)));
elements.AddRange(tower.Belts.Select(line => ForceBeamColumn(line, brace)));

// --- constraints and supports ---
// Built in at the ground; every floor a rigid diaphragm, moved by one of its nodes.
var supports = tower.Feet.Select(p => Support(p)).ToList();
var floors = tower.Floors.Zip(tower.Masters, (floor, master) => RigidDiaphragm(floor, retainedPoint: master)).ToList();

// --- masses and loads ---
// The floors' masses, and the ground motion: El Centro along x (Shared/ElCentro.cs).
var masses = tower.MassPoints.Zip(tower.Masses, (point, mass) => MassPoint(point, mass));
var (times, accelerations, steps) = ElCentro.First(duration: 31.0, scale: 1.0);
var quake = UniformExcitation(Direction.X, PathTimeSeries(times, accelerations), name: "El Centro along X");

// --- model ---
// Record the displacements alone.
var recorder = MPCORecorder(nodeResults: new[] { "displacement" }, elementResults: new string[0]);
var model = AssembleModel(elements, supports, masses.Cast<object>().Append(quake), floors, new[] { recorder });

// --- analysis ---
// Newmark, 0.02 s steps, Rayleigh damping of 2% at 0.12 Hz and 2 Hz.
double w1 = 2 * Math.PI * 0.12, w2 = 2 * Math.PI * 2.0, zeta = 0.02;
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
ModelView(solved, step: 150, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 30)
    .Save("bundled-tube-earthquake.html");
