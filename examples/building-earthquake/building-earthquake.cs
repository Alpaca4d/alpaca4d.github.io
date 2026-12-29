// Building in an Earthquake: an eight-storey steel office building, three bays by three of 6 m,
// shaken along x by the first 12 s of El Centro 1940.
// https://alpaca4d.github.io/examples/building-earthquake/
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
// From Shared/Earthquakes: a steel frame and a slab at every floor, meshed twice a bay.
var building = Structures.OfficeBuilding(baysX: 3, baysY: 3, bay: 6.0, storeys: 8, storeyHeight: 3.5);

// --- materials and sections ---
// HEB400 columns, IPE450 beams and 200 mm concrete slabs.
var steel = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var column = SteelSectionLibrary("HEB400", steel);
var beam = SteelSectionLibrary("IPE450", steel);
var slab = PlateFiberSection("200 mm", 0.2, ElasticIsotropic("Concrete", 30e6, 30e6 / 2.4, 0.2, 2500));

// --- elements ---
var elements = new List<IElement>();
elements.AddRange(building.Columns.Select(line => ForceBeamColumn(line, column)));
elements.AddRange(building.Beams.Select(line => ForceBeamColumn(line, beam)));
elements.AddRange(building.Slabs.SelectMany(mesh => ASDShell(mesh, slab)));

// --- supports ---
var supports = building.Feet.Select(p => Support(p)).ToList();

// --- loads ---
// The ground motion: El Centro along x (Shared/ElCentro.cs).
var (times, accelerations, steps) = ElCentro.First(duration: 12.0, scale: 1.0);
var quake = UniformExcitation(Direction.X, PathTimeSeries(times, accelerations), name: "El Centro along X");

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
// The building at step 150, 3.02 s in. The page's slider plays the earthquake.
var displacements = NodalDisplacements(solved, step: 150);
Console.WriteLine($"Largest displacement at 3.02 s: {displacements.Displacement.Max(d => d.Length) * 1000:F0} mm");

// --- web page ---
ModelView(solved, step: 150, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 40)
    .Save("building-earthquake.html");
