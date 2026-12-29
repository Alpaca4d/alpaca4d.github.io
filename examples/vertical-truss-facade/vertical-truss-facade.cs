// Vertical Truss Facade: a glass wall 12 m wide and 10.8 m tall, held only at its foot and its top, its
// mullions stiffened against the wind by vertical trusses behind them.
// https://alpaca4d.github.io/examples/vertical-truss-facade/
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
// From Shared/Frames: eight bays of 1.5 m, six panels high, a truss 0.9 m deep behind every mullion.
var facade = Structures.Facade(bays: 8, bayWidth: 1.5, height: 10.8, levels: 6, depth: 0.9, trussEvery: 1);

// --- sections and elements ---
// Hollow mullions and transoms, tube chords, and posts and diagonals as Trusses. ZAxis along x turns the
// mullions' depth across the wall, along y, which the wind bends them in.
var s355 = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var mullions = facade.Mullions.Select(line => ForceBeamColumn(line, SteelSectionLibrary("120x60x4", s355), zAxis: new Vector3(1, 0, 0))).ToList();
var transoms = facade.Transoms.Select(line => ForceBeamColumn(line, SteelSectionLibrary("100x50x4", s355))).ToList();
var elements = new List<IElement>(mullions);
elements.AddRange(transoms);
elements.AddRange(facade.Chords.Select(line => ForceBeamColumn(line, SteelSectionLibrary("76.1x4", s355))));
elements.AddRange(facade.Posts.Select(line => Truss(line, SteelSectionLibrary("48.3x4", s355))));
elements.AddRange(facade.Diagonals.Select(line => Truss(line, SteelSectionLibrary("48.3x4", s355))));

// --- supports ---
// The mullions stand on their feet and are held across the wall at the top; the inner chords too, and
// along the wall at the top as well.
var supports = facade.Base.Select(p => Support(p, rx: false, ry: false))
    .Concat(facade.Tops.Select(p => Support(p, tx: false, tz: false, rx: false, ry: false)))
    .Concat(facade.ChordBase.Select(p => Support(p, rx: false, ry: false)))
    .Concat(facade.ChordTops.Select(p => Support(p, tz: false, rx: false, ry: false)))
    .ToList();

// --- loads ---
// 0.5 kN/m² of glass on each transom over the height of a panel; 1.2 kN/m² of wind on each piece of
// mullion over the width of wall it catches.
var glass = transoms.Select(t => (ILoad)LinearLoad(t, new Vector3(0, 0, -0.5 * facade.PanelHeight)));
var wind = mullions.Zip(facade.MullionWidths, (m, w) => (ILoad)LinearLoad(m, new Vector3(0, 1.2 * w, 0)));
var patterns = new[]
{
    LoadPattern(new ILoad[] { GravityLoad() }.Concat(glass), name: "Own weight"),
    LoadPattern(wind, name: "Wind"),
};

// --- model and analysis ---
var model = AssembleModel(elements, supports, patterns);
var solved = RunAnalysis(model);

// --- results ---
var displacements = NodalDisplacements(solved);
Console.WriteLine($"Largest displacement: {displacements.Displacement.Max(d => d.Length) * 1000:F2} mm");

// --- web page ---
ModelView(solved, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 200).Save("vertical-truss-facade.html");
