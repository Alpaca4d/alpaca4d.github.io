// Wave Roof Hall: a hall 50 m across and 60 m long, glulam arches whose rise swings along it, on steel
// columns, under load combinations to EN 1990; an arch checked to EN 1995-1-1, a column to EN 1993-1-1,
// and timber and steel sized together. https://alpaca4d.github.io/examples/wave-roof-hall/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Design;
using Alpaca4d.Elements;
using Alpaca4d.Generic;
using Alpaca4d.Geometry;
using Alpaca4d.Loads;
using Alpaca4d.Visualisation;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// From WaveHall.cs: thirteen arches 5 m apart on 6 m columns, each in 20 pieces, their rise 7.5 m
// give or take 2.5 m along a wave 30 m long, and a purlin at every other node.
var hall = WaveHall.Frame(span: 50.0, length: 60.0, bay: 5.0, height: 6.0, rise: 7.5, wave: 2.5, wavelength: 30.0, segments: 20, purlinEvery: 2);

// --- materials and sections ---
// Glulam from the Material Library, in wood colour, and steel S355.
var wood = Color.FromArgb(255, 214, 160, 92);
var s355 = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var gl30 = (IUniaxialMaterial)MaterialLibraryElastic("GL30h", colour: wood);
var gl24 = (IUniaxialMaterial)MaterialLibraryElastic("GL24h", colour: wood);
var arch = RectangleCS("GL30h 240x1200", 0.24, 1.2, gl30);
var purlin = RectangleCS("GL24h 140x400", 0.14, 0.4, gl24);
var column = SteelSectionLibrary("HEB300", s355);
var eave = SteelSectionLibrary("HEA200", s355);
var rod = CircleCS("Tie rod 80", 0.08, 0.0, s355);
var bar = CircleCS("Bar 30", 0.03, 0.0, s355);

// --- elements ---
// Every member with the ElementId the checks and the optimiser pick it by, in the order of WaveHall.Order.
// The columns' strong axis across the hall, their local z along y. The tie rods and the crosses' bars are
// Trusses, the bars in tension only: of each cross, the diagonal the load stretches carries it, the other
// goes slack.
var windwardGable = hall.Lines["WindwardGable"].Select(line => ForceBeamColumn(line, arch, elementId: "Arch")).ToList();
var leewardGable = hall.Lines["LeewardGable"].Select(line => ForceBeamColumn(line, arch, elementId: "Arch")).ToList();
var purlins = hall.Lines["Purlins"].Select(line => ForceBeamColumn(line, purlin, elementId: "Purlin")).ToList();
var eaves = hall.Lines["Eaves"].Select(line => ForceBeamColumn(line, eave, elementId: "Eave")).ToList();
var windward = hall.Lines["WindwardColumns"].Select(line => ForceBeamColumn(line, column, zAxis: new Vector3(0, 1, 0), elementId: "Column")).ToList();
var leeward = hall.Lines["LeewardColumns"].Select(line => ForceBeamColumn(line, column, zAxis: new Vector3(0, 1, 0), elementId: "Column")).ToList();
var elements = new List<IElement>();
elements.AddRange(hall.Lines["Arches"].Select(line => ForceBeamColumn(line, arch, elementId: "Arch")));
elements.AddRange(windwardGable);
elements.AddRange(leewardGable);
elements.AddRange(purlins);
elements.AddRange(eaves);
elements.AddRange(windward);
elements.AddRange(leeward);
elements.AddRange(hall.Lines["Ties"].Select(line => Truss(line, rod, elementId: "Tie")));
elements.AddRange(hall.Lines["WallBraces"].Select(line => Truss(line, bar, worksIn: AxialBehaviour.Tension, elementId: "WallBrace")));
elements.AddRange(hall.Lines["RoofBraces"].Select(line => Truss(line, bar, worksIn: AxialBehaviour.Tension, elementId: "RoofBrace")));

// --- supports ---
// The columns built in across the hall, free to turn along it, where the wall crosses hold them.
var supports = hall.Feet.Select(p => Support(p, rx: false)).ToList();

// --- loads ---
// Each load in kN/m² times the width of roof, wall or gable the member carries. Each pattern is named for
// the combinations, with the load duration timber's k_mod is set by.
var roof = purlins.Concat(eaves).ToList();
var roofWidths = hall.Widths["PurlinWidths"].Concat(hall.Widths["EaveWidths"]).ToList();
var g = LoadPattern(new ILoad[] { GravityLoad() }.Concat(roof.Zip(roofWidths, (m, w) => (ILoad)LinearLoad(m, new Vector3(0, 0, -0.5 * w)))),
    name: "G", duration: LoadDuration.Permanent);
var s = LoadPattern(roof.Zip(roofWidths, (m, w) => (ILoad)LinearLoad(m, new Vector3(0, 0, -1.0 * w))),
    name: "S", duration: LoadDuration.ShortTerm);
// The wind across the hall: 0.7 kN/m² of pressure on the windward wall, 0.4 kN/m² of suction on the
// leeward wall and the roof; along it, the same on the gables.
var wx = LoadPattern(windward.Zip(hall.Widths["ColumnWidths"], (m, w) => (ILoad)LinearLoad(m, new Vector3(0.7 * w, 0, 0)))
        .Concat(leeward.Zip(hall.Widths["ColumnWidths"], (m, w) => (ILoad)LinearLoad(m, new Vector3(0.4 * w, 0, 0))))
        .Concat(roof.Zip(roofWidths, (m, w) => (ILoad)LinearLoad(m, new Vector3(0, 0, 0.4 * w)))),
    name: "Wx", duration: LoadDuration.Instantaneous);
var wy = LoadPattern(windwardGable.Zip(hall.Widths["WindwardHeights"], (m, w) => (ILoad)LinearLoad(m, new Vector3(0, 0.7 * w, 0)))
        .Concat(leewardGable.Zip(hall.Widths["LeewardHeights"], (m, w) => (ILoad)LinearLoad(m, new Vector3(0, 0.4 * w, 0)))),
    name: "Wy", duration: LoadDuration.Instantaneous);

// --- model ---
var model = AssembleModel(elements, supports, new[] { g, s, wx, wy });

// --- load combinations and analysis ---
// EN 1990, Table A1.2(B): ψ0 0.5 for snow below 1000 m, 0.6 for wind. ULS 1, the permanent load alone, is
// there for the timber: its k_mod is lowest under it.
var combined = LoadCombination(model,
    combination: new[] { "1.35 G", "1.35 G + 1.5 S", "1.35 G + 1.5 S + 0.9 Wx", "1.35 G + 0.75 S + 1.5 Wx",
                         "1.35 G + 0.75 S + 1.5 Wy", "G + 1.5 Wx", "G + S", "G" },
    name: new[] { "ULS 1", "ULS 2", "ULS 3", "ULS 4", "ULS 5", "ULS 6", "SLS 1", "SLS 2" },
    type: new[] { CombinationKind.ULS, CombinationKind.ULS, CombinationKind.ULS, CombinationKind.ULS, CombinationKind.ULS,
                  CombinationKind.ULS, CombinationKind.SLSCharacteristic, CombinationKind.SLSQuasiPermanent });
var solved = RunAnalysis(combined);

// --- checks ---
// The checks under ULS 2, snow leading, which governs both. The arches held sideways at every purlin,
// buckling in their plane over 0.6 of their length, loaded on top.
var arches = UtilisationTimber(solved, elementId: new[] { "Arch" }, combination: "ULS 2",
    lengthY: new[] { hall.PurlinSpacing }, lengthZ: new[] { 0.6 * hall.ArchLength }, lengthLT: new[] { hall.PurlinSpacing },
    load: new[] { LoadPosition.Destabilising });
// The columns, 6 m tall, buckling across the hall as cantilevers, twice their height, and along it between
// their foot and the eave beam.
var columns = UtilisationSteel(solved, elementId: new[] { "Column" }, combination: "ULS 2",
    lengthY: new[] { 6.0 }, lengthZ: new[] { 2 * 6.0 }, lengthLT: new[] { 6.0 });

// --- section optimiser ---
// One Section Optimiser over the six ULS combinations, each member to the code of its material: a Design
// Group a kind of member, the whole kind on one section, from the sections it may take, lightest first.
var groups = new[]
{
    DesignGroup("Arches", new[] { "Arch" }, new[] { 0.585, 0.675, 0.765, 0.855, 0.945, 1.035, 1.125, 1.215 }
        .Select(d => RectangleCS($"GL30h 215x{d * 1000:g6}", 0.215, d, gl30))),
    DesignGroup("Purlins", new[] { "Purlin" }, new[] { 0.225, 0.27, 0.315, 0.36, 0.405, 0.45 }
        .Select(d => RectangleCS($"GL24h 140x{d * 1000:g6}", 0.14, d, gl24))),
    DesignGroup("Columns", new[] { "Column" }, new[] { "HEB200", "HEB220", "HEB240", "HEB260", "HEB280", "HEB300", "HEB320", "HEB340" }
        .Select(name => SteelSectionLibrary(name, s355))),
    DesignGroup("Eave beams", new[] { "Eave" }, new[] { "HEA140", "HEA160", "HEA180", "HEA200", "HEA220", "HEA240" }
        .Select(name => SteelSectionLibrary(name, s355))),
    DesignGroup("Tie rods", new[] { "Tie" }, new[] { 0.04, 0.045, 0.05, 0.056, 0.063, 0.07, 0.08, 0.09 }
        .Select(d => CircleCS($"Tie rod {d * 1000:g6}", d, 0.0, s355))),
    DesignGroup("Wall crosses", new[] { "WallBrace" }, new[] { 0.012, 0.016, 0.02, 0.024, 0.03, 0.036 }
        .Select(d => CircleCS($"Bar {d * 1000:g6}", d, 0.0, s355))),
    DesignGroup("Roof crosses", new[] { "RoofBrace" }, new[] { 0.012, 0.016, 0.02, 0.024, 0.03, 0.036 }
        .Select(d => CircleCS($"Bar {d * 1000:g6}", d, 0.0, s355))),
};

// The buckling lengths and where the load acts, one per beam in the model's order: the arches and the
// columns as in their checks, the rest over their own length.
var perBeam = hall.PerBeam(height: 6.0, inPlane: 0.6 * hall.ArchLength);
var sized = SectionOptimiser(combined, groups, iterations: 10,
    lengthY: perBeam.Y, lengthZ: perBeam.Z, lengthLT: perBeam.LT, load: perBeam.Load);

// --- results ---
Console.WriteLine($"Arches under ULS 2: largest utilisation {arches.Max.Max():F2}, k_mod {arches.Kmod[0]:F1}");
Console.WriteLine($"Columns under ULS 2: largest utilisation {columns.Max.Max():F2}");
Console.WriteLine($"Sized: {sized.Mass[0] / 1000:F0} t as drawn, {sized.Mass.Last() / 1000:F0} t after {sized.Mass.Count} iteration(s)");

// --- web page ---
// The hall in its materials, the page's menus showing each combination's results; and as sized.
ModelView(solved, combination: "SLS 1", colourBy: ColourBy.Material).Save("wave-roof-hall.html");
ModelView(sized.AlpacaModel, combination: "ULS 2", colourBy: ColourBy.Section).Save("wave-roof-hall-sized.html");
