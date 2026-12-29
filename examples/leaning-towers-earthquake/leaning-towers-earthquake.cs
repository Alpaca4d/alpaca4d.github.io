// Leaning Towers in an Earthquake: two steel towers of twenty-six and twenty storeys, leaning 15° towards
// each other over a street, shaken along the way they lean by the first 20 s of El Centro 1940.
// https://alpaca4d.github.io/examples/leaning-towers-earthquake/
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
// From Shared/Earthquakes: three bays by four of 7.5 m each, 60 m apart at the ground.
var towers = Structures.Leaning(baysX: 3, baysY: 4, bay: 7.5, storeys: 26, eastStoreys: 20, storeyHeight: 3.6, lean: 15, gap: 60);

// --- materials and sections ---
// Steel box columns, HEB600 beams and 200 mm concrete slabs.
var steel = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var column = RectangleHollowCS("Column box 600 x 40", 0.6, 0.6, 0.04, 0.04, 0.04, steel);
var beam = SteelSectionLibrary("HEB600", steel);
var slab = PlateFiberSection("200 mm", 0.2, ElasticIsotropic("Concrete", 30e6, 30e6 / 2.4, 0.2, 2500));

// --- elements ---
var elements = new List<IElement>();
elements.AddRange(towers.Columns.Select(line => ForceBeamColumn(line, column)));
elements.AddRange(towers.Beams.Select(line => ForceBeamColumn(line, beam)));
elements.AddRange(towers.Slabs.SelectMany(mesh => ASDShell(mesh, slab)));

// --- supports ---
var supports = towers.Feet.Select(p => Support(p)).ToList();

// --- loads ---
// The ground motion: El Centro along x (Shared/ElCentro.cs).
var (times, accelerations, steps) = ElCentro.First(duration: 20.0, scale: 1.0);
var quake = UniformExcitation(Direction.X, PathTimeSeries(times, accelerations), name: "El Centro along X");

// --- model ---
// Record the displacements alone.
var recorder = MPCORecorder(nodeResults: new[] { "displacement" }, elementResults: new string[0]);
var model = AssembleModel(elements, supports, new object[] { quake }, recorders: new[] { recorder });

// --- analysis ---
// Newmark, 0.02 s steps, Rayleigh damping of 5% at 0.33 Hz and 3 Hz.
double w1 = 2 * Math.PI * 0.33, w2 = 2 * Math.PI * 3.0, zeta = 0.05;
var settings = AnalysisSettings(
    damping: Damping(2 * zeta * w1 * w2 / (w1 + w2), betaKComm: 2 * zeta / (w1 + w2)),
    algorithm: AlgorithmType.Linear,
    integrator: Newmark(),
    analysisType: AnalysisType.Transient,
    analysisSteps: AnalysisStep(steps, dt: ElCentro.Dt));
var solved = RunAnalysis(model, settings);

// --- results ---
// The towers at step 150, 3.02 s in. The page's slider plays the earthquake.
var displacements = NodalDisplacements(solved, step: 150);
Console.WriteLine($"Largest displacement at 3.02 s: {displacements.Displacement.Max(d => d.Length) * 1000:F0} mm");

// --- web page ---
ModelView(solved, step: 150, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 15)
    .Save("leaning-towers-earthquake.html");
