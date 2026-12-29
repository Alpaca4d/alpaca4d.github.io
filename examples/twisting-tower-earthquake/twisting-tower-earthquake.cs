// Twisting Tower in an Earthquake: thirty concrete storeys, each floor turned 3° further than the one
// under it, shaken along x by the first 20 s of El Centro 1940.
// https://alpaca4d.github.io/examples/twisting-tower-earthquake/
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
// From Shared/Earthquakes: four bays of 7 m each way, 3.5 m storeys, a quarter turn in all.
var tower = Structures.Twisting(bays: 4, bay: 7.0, storeys: 30, storeyHeight: 3.5, twist: 90);

// --- materials and sections ---
// Concrete columns, beams and 220 mm slabs.
var concrete = (IUniaxialMaterial)MaterialLibraryElastic("C30_37");
var column = RectangleCS("Column 1 x 1 m", 1.0, 1.0, concrete);
var beam = RectangleCS("Beam 0.45 x 0.8 m", 0.45, 0.8, concrete);
var slab = PlateFiberSection("220 mm", 0.22, ElasticIsotropic("Concrete", 30e6, 30e6 / 2.4, 0.2, 2500));

// --- elements ---
var elements = new List<IElement>();
elements.AddRange(tower.Columns.Select(line => ForceBeamColumn(line, column)));
elements.AddRange(tower.Beams.Select(line => ForceBeamColumn(line, beam)));
elements.AddRange(tower.Slabs.SelectMany(mesh => ASDShell(mesh, slab)));

// --- supports ---
var supports = tower.Feet.Select(p => Support(p)).ToList();

// --- loads ---
// The ground motion: El Centro along x (Shared/ElCentro.cs).
var (times, accelerations, steps) = ElCentro.First(20.0, 1.0);
var quake = UniformExcitation(Direction.X, PathTimeSeries(times, accelerations), name: "El Centro along X");

// --- model ---
// Record the displacements alone.
var recorder = MPCORecorder(nodeResults: new[] { "displacement" }, elementResults: new string[0]);
var model = AssembleModel(elements, supports, new object[] { quake }, recorders: new[] { recorder });

// --- analysis ---
// Newmark, 0.02 s steps, Rayleigh damping of 5% at 0.3 Hz and 3 Hz.
double w1 = 2 * Math.PI * 0.3, w2 = 2 * Math.PI * 3.0, zeta = 0.05;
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
ModelView(solved, step: 150, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 15)
    .Save("twisting-tower-earthquake.html");
