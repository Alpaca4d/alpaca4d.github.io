// Girder Bridge in an Earthquake: a concrete deck over three spans, 40, 50 and 40 m, on two piers,
// shaken across by the first 12 s of El Centro 1940.
// https://alpaca4d.github.io/examples/girder-bridge-earthquake/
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
// From Shared/Earthquakes: each pier two round columns, a strut and a cap; elements 5 m long.
var bridge = Structures.Girder(sideSpan: 40.0, mainSpan: 50.0, pierHeight: 18.0, segment: 5.0);

// --- materials and sections ---
// Concrete girders, cross girders and piers, and a 250 mm slab.
var concrete = (IUniaxialMaterial)MaterialLibraryElastic("C30_37");
var girder = RectangleCS("Girder 1 x 2.2 m", 1.0, 2.2, concrete);
var cross = RectangleCS("Cross girder 0.4 x 1.6 m", 0.4, 1.6, concrete);
var cap = RectangleCS("Pier cap 2 x 2.2 m", 2.0, 2.2, concrete);
var column = CircleCS("Column 1.6 m", 1.6, 0.8, concrete);
var strut = RectangleCS("Strut 1 x 1.2 m", 1.0, 1.2, concrete);
var slab = PlateFiberSection("250 mm", 0.25, ElasticIsotropic("Concrete", 30e6, 30e6 / 2.4, 0.2, 2500));

// --- elements ---
var elements = new List<IElement>();
elements.AddRange(bridge.Girders.Select(line => ForceBeamColumn(line, girder)));
elements.AddRange(bridge.CrossGirders.Select(line => ForceBeamColumn(line, cross)));
elements.AddRange(bridge.PierCaps.Select(line => ForceBeamColumn(line, cap)));
elements.AddRange(bridge.Columns.Select(line => ForceBeamColumn(line, column)));
elements.AddRange(bridge.Struts.Select(line => ForceBeamColumn(line, strut)));
elements.AddRange(bridge.Slab.SelectMany(mesh => ASDShell(mesh, slab)));

// --- supports ---
// The columns built in; the deck slides along its abutments, held across.
var supports = bridge.Feet.Select(p => Support(p))
    .Concat(bridge.Bearings.Select(p => Support(p, tx: false, rx: false, ry: false, rz: false)))
    .ToList();

// --- loads ---
// The ground motion: El Centro across the bridge, along y (Shared/ElCentro.cs).
var (times, accelerations, steps) = ElCentro.First(duration: 12.0, scale: 1.0);
var quake = UniformExcitation(Direction.Y, PathTimeSeries(times, accelerations), name: "El Centro along Y");

// --- model ---
var model = AssembleModel(elements, supports, new object[] { quake });

// --- analysis ---
// Newmark, 0.02 s steps, Rayleigh damping of 5% at 0.8 Hz and 8 Hz.
double w1 = 2 * Math.PI * 0.8, w2 = 2 * Math.PI * 8.0, zeta = 0.05;
var settings = AnalysisSettings(
    damping: Damping(2 * zeta * w1 * w2 / (w1 + w2), betaKComm: 2 * zeta / (w1 + w2)),
    algorithm: AlgorithmType.Linear,
    integrator: Newmark(),
    analysisType: AnalysisType.Transient,
    analysisSteps: AnalysisStep(steps, dt: ElCentro.Dt));
var solved = RunAnalysis(model, settings);

// --- results ---
// The bridge at step 150, 3.02 s in. The page's slider plays the earthquake.
var displacements = NodalDisplacements(solved, step: 150);
Console.WriteLine($"Largest displacement at 3.02 s: {displacements.Displacement.Max(d => d.Length) * 1000:F0} mm");

// --- web page ---
ModelView(solved, step: 150, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 60)
    .Save("girder-bridge-earthquake.html");
