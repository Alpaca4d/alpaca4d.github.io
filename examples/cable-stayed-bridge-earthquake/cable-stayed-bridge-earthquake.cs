// Cable-Stayed Bridge in an Earthquake: two 80 m spans of a concrete deck hung by two planes of steel
// stays from one H-shaped pylon, shaken across by the first 12 s of El Centro 1940.
// https://alpaca4d.github.io/examples/cable-stayed-bridge-earthquake/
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
// From Shared/Structures.cs: the pylon, the deck's girders and floor beams, and the stays.
var bridge = Structures.CableStayed(span: 80.0, deckHeight: 10.0, pylonHeight: 35.0, width: 12.0, stays: 6);

// --- materials and sections ---
// A concrete deck and pylon, steel stays.
var concrete = (IUniaxialMaterial)MaterialLibraryElastic("C30_37");
var steel = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var girder = RectangleCS("Girder 1.5 x 2.5 m", 1.5, 2.5, concrete);
var floor = RectangleCS("Floor beam 0.6 x 1.2 m", 0.6, 1.2, concrete);
var leg = RectangleHollowCS("Leg 3.5 x 3.5 m", 3.5, 3.5, 0.5, 0.5, 0.5, concrete);
var cross = RectangleHollowCS("Cross beam 2.5 x 3 m", 2.5, 3.0, 0.4, 0.4, 0.4, concrete);
var stay = CircleCS("Stay 110 mm", 0.11, 0.055, steel);

// --- elements ---
var elements = new List<IElement>();
elements.AddRange(bridge.Girders.Select(line => ForceBeamColumn(line, girder)));
elements.AddRange(bridge.FloorBeams.Select(line => ForceBeamColumn(line, floor)));
elements.AddRange(bridge.Legs.Select(line => ForceBeamColumn(line, leg)));
elements.AddRange(bridge.CrossBeams.Select(line => ForceBeamColumn(line, cross)));
elements.AddRange(bridge.Cables.Select(line => Truss(line, stay)));

// --- supports ---
// The pylon built in; the deck slides along its abutments, held across and up.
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
// Newmark, 0.02 s steps, Rayleigh damping of 5% at 0.4 Hz and 5 Hz.
double w1 = 2 * Math.PI * 0.4, w2 = 2 * Math.PI * 5.0, zeta = 0.05;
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
ModelView(solved, step: 150, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 40)
    .Save("cable-stayed-bridge-earthquake.html");
