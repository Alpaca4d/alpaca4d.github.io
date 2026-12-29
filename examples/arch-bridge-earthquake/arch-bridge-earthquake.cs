// Arch Bridge in an Earthquake: a concrete deck arch 80 m across and 20 m high, two ribs leaning in
// under a deck on spandrel columns, shaken across by the first 12 s of El Centro 1940.
// https://alpaca4d.github.io/examples/arch-bridge-earthquake/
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
// From Shared/Earthquakes: nine pairs of spandrel columns, the deck 2 m over the crown.
var bridge = Structures.Arch(span: 80.0, rise: 20.0, columns: 9, deckAbove: 2.0);

// --- materials and sections ---
// Concrete box ribs, struts, columns, girders and floor beams, and a 250 mm slab.
var concrete = (IUniaxialMaterial)MaterialLibraryElastic("C30_37");
var rib = RectangleHollowCS("Rib 3 x 1.6 m", 3.0, 1.6, 0.35, 0.3, 0.3, concrete);
var strut = RectangleCS("Strut 0.8 x 1 m", 0.8, 1.0, concrete);
var girder = RectangleCS("Girder 0.9 x 1.4 m", 0.9, 1.4, concrete);
var floor = RectangleCS("Floor beam 0.4 x 1 m", 0.4, 1.0, concrete);
var column = RectangleCS("Column 0.9 x 0.9 m", 0.9, 0.9, concrete);
var slab = PlateFiberSection("250 mm", 0.25, ElasticIsotropic("Concrete", 30e6, 30e6 / 2.4, 0.2, 2500));

// --- elements ---
var elements = new List<IElement>();
elements.AddRange(bridge.Ribs.Select(line => ForceBeamColumn(line, rib)));
elements.AddRange(bridge.Struts.Select(line => ForceBeamColumn(line, strut)));
elements.AddRange(bridge.Girders.Select(line => ForceBeamColumn(line, girder)));
elements.AddRange(bridge.FloorBeams.Select(line => ForceBeamColumn(line, floor)));
elements.AddRange(bridge.SpandrelColumns.Select(line => ForceBeamColumn(line, column)));
elements.AddRange(bridge.Slab.SelectMany(mesh => ASDShell(mesh, slab)));

// --- supports ---
// The ribs built in at their springings; the deck slides along its abutments, held across.
var supports = bridge.Springings.Select(p => Support(p))
    .Concat(bridge.Abutments.Select(p => Support(p, tx: false, rx: false, ry: false, rz: false)))
    .ToList();

// --- loads ---
// The ground motion: El Centro across the bridge, along y (Shared/ElCentro.cs).
var (times, accelerations, steps) = ElCentro.First(duration: 12.0, scale: 1.0);
var quake = UniformExcitation(Direction.Y, PathTimeSeries(times, accelerations), name: "El Centro along Y");

// --- model ---
var model = AssembleModel(elements, supports, new object[] { quake });

// --- analysis ---
// Newmark, 0.02 s steps, Rayleigh damping of 5% at 1 Hz and 10 Hz.
double w1 = 2 * Math.PI * 1.0, w2 = 2 * Math.PI * 10.0, zeta = 0.05;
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
ModelView(solved, step: 150, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 100)
    .Save("arch-bridge-earthquake.html");
