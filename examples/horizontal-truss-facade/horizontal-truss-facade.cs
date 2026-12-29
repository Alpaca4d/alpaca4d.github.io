// Horizontal Truss Facade: a glass facade 24 m wide and 12 m tall, its mullions held at the top and, in
// between, by two horizontal wind trusses spanning the whole width between the building's columns.
// https://alpaca4d.github.io/examples/horizontal-truss-facade/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Collections.Generic;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using Alpaca4d.Geometry;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// From Shared/Frames: mullions 2 m apart, two trusses 1.5 m deep behind them.
var facade = Structures.WindTruss(width: 24.0, height: 12.0, spacing: 2.0, depth: 1.5, trusses: 2);

// --- sections and elements ---
// Hollow mullions, their depth across the facade (ZAxis along x); tube chords and posts; the diagonals
// as Trusses. The posts are beams, built into the mullions, to carry the inner chord.
var s355 = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var mullions = facade.Mullions.Select(line => ForceBeamColumn(line, SteelSectionLibrary("150x100x5", s355), zAxis: new Vector3(1, 0, 0))).ToList();
var elements = new List<IElement>(mullions);
elements.AddRange(facade.Chords.Select(line => ForceBeamColumn(line, SteelSectionLibrary("114.3x5", s355))));
elements.AddRange(facade.Posts.Select(line => ForceBeamColumn(line, SteelSectionLibrary("76.1x4", s355))));
elements.AddRange(facade.Diagonals.Select(line => Truss(line, SteelSectionLibrary("60.3x4", s355))));

// --- supports ---
// The mullions' feet and tops, and the trusses' ends on the building's columns, which also stop the
// trusses rolling about their chords.
var supports = facade.Base.Select(p => Support(p, rx: false, ry: false))
    .Concat(facade.Tops.Select(p => Support(p, tx: false, tz: false, rx: false, ry: false)))
    .Concat(facade.TrussEnds.Select(p => Support(p, ry: false, rz: false)))
    .ToList();

// --- loads ---
// 1 kN/m² of wind on each piece of mullion, over the width of facade it catches.
var wind = mullions.Zip(facade.MullionWidths, (m, w) => (ILoad)LinearLoad(m, new Vector3(0, 1.0 * w, 0)));
var patterns = new[]
{
    LoadPattern(new ILoad[] { GravityLoad() }, name: "Own weight"),
    LoadPattern(wind, name: "Wind"),
};

// --- model and analysis ---
var model = AssembleModel(elements, supports, patterns);
var solved = RunAnalysis(model);

// --- results ---
var displacements = NodalDisplacements(solved);
Console.WriteLine($"Largest displacement: {displacements.Displacement.Max(d => d.Length) * 1000:F1} mm");

// --- web page ---
ModelView(solved, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 100).Save("horizontal-truss-facade.html");
