// Crescent in an Earthquake: a concrete block of fourteen storeys curved in plan, 150° of a ring, shaken
// across it by the first 20 s of El Centro 1940: it twists as well as sways.
// https://alpaca4d.github.io/examples/crescent-earthquake/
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
// From Shared/Earthquakes: twelve bays along the arc and two deep, 7.5 m each.
var block = Structures.Crescent(bays: 12, depth: 2, bay: 7.5, radius: 30.0, sweep: 150, storeys: 14, storeyHeight: 3.5);

// --- materials and sections ---
// Concrete columns, beams and 220 mm slabs.
var concrete = (IUniaxialMaterial)MaterialLibraryElastic("C30_37");
var column = RectangleCS("Column 0.7 x 0.7 m", 0.7, 0.7, concrete);
var beam = RectangleCS("Beam 0.4 x 0.7 m", 0.4, 0.7, concrete);
var slab = PlateFiberSection("220 mm", 0.22, ElasticIsotropic("Concrete", 30e6, 30e6 / 2.4, 0.2, 2500));

// --- elements ---
var elements = new List<IElement>();
elements.AddRange(block.Columns.Select(line => ForceBeamColumn(line, column)));
elements.AddRange(block.Beams.Select(line => ForceBeamColumn(line, beam)));
elements.AddRange(block.Slabs.SelectMany(mesh => ASDShell(mesh, slab)));

// --- supports ---
var supports = block.Feet.Select(p => Support(p)).ToList();

// --- loads ---
// The ground motion: El Centro along x, across the block's middle (Shared/ElCentro.cs).
var (times, accelerations, steps) = ElCentro.First(duration: 20.0, scale: 1.0);
var quake = UniformExcitation(Direction.X, PathTimeSeries(times, accelerations), name: "El Centro along X");

// --- model ---
// Record the displacements alone.
var recorder = MPCORecorder(nodeResults: new[] { "displacement" }, elementResults: new string[0]);
var model = AssembleModel(elements, supports, new object[] { quake }, recorders: new[] { recorder });

// --- analysis ---
// Newmark, 0.02 s steps, Rayleigh damping of 5% at 0.48 Hz and 5 Hz.
double w1 = 2 * Math.PI * 0.48, w2 = 2 * Math.PI * 5.0, zeta = 0.05;
var settings = AnalysisSettings(
    damping: Damping(2 * zeta * w1 * w2 / (w1 + w2), betaKComm: 2 * zeta / (w1 + w2)),
    algorithm: AlgorithmType.Linear,
    integrator: Newmark(),
    analysisType: AnalysisType.Transient,
    analysisSteps: AnalysisStep(steps, dt: ElCentro.Dt));
var solved = RunAnalysis(model, settings);

// --- results ---
// The block at step 150, 3.02 s in. The page's slider plays the earthquake.
var displacements = NodalDisplacements(solved, step: 150);
Console.WriteLine($"Largest displacement at 3.02 s: {displacements.Displacement.Max(d => d.Length) * 1000:F0} mm");

// --- web page ---
ModelView(solved, step: 150, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 25)
    .Save("crescent-earthquake.html");
