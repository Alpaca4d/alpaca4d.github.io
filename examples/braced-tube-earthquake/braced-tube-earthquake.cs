// Braced Tube in an Earthquake: after the John Hancock Center in Chicago, a tapering steel box of 100
// storeys, its faces crossed by diagonals, shaken along x by all 31 s of El Centro 1940.
// https://alpaca4d.github.io/examples/braced-tube-earthquake/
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
// From Shared/Earthquakes: 80 x 50 m at the ground, 48 x 30 m at the roof, an X every 18
// storeys, and each floor's mass, 800 kg/m² of its area, shared between its nodes.
var tower = Structures.Braced(length: 80, width: 50, topLength: 48, topWidth: 30, storeys: 100, storeyHeight: 3.44,
                              xStoreys: 18, floorMass: 800);

// --- materials and sections ---
// Steel box columns and diagonals, HEM1000 spandrels.
var steel = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var column = RectangleHollowCS("Column box 900 x 80", 0.9, 0.9, 0.08, 0.08, 0.08, steel);
var spandrel = SteelSectionLibrary("HEM1000", steel);
var diagonal = RectangleHollowCS("Diagonal box 900 x 80", 0.9, 0.9, 0.08, 0.08, 0.08, steel);

// --- elements ---
var elements = new List<IElement>();
elements.AddRange(tower.Columns.Select(line => ForceBeamColumn(line, column)));
elements.AddRange(tower.Spandrels.Select(line => ForceBeamColumn(line, spandrel)));
elements.AddRange(tower.Diagonals.Select(line => ForceBeamColumn(line, diagonal)));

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
ModelView(solved, step: 150, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 40)
    .Save("braced-tube-earthquake.html");
