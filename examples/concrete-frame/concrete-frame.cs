// Concrete Frame: two reinforced concrete frames of two storeys and two bays, joined by tie beams, each main
// beam in three pieces a bay with bars of their own, under load combinations to EN 1990 and checked to
// EN 1992-1-1. https://alpaca4d.github.io/examples/concrete-frame/
// Units: kN, m and s.

using System;
using System.Collections.Generic;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using Alpaca4d.Geometry;
using Alpaca4d.Loads;
using Alpaca4d.Visualisation;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// From Frame.cs: bays of 6 m, the frames 5 m apart, storeys of 3.5 m; each main beam a piece over
// each support, a quarter of the span long, and a piece in the span.
var frame = Structures.ConcreteFrame(bays: 2, span: 6.0, width: 5.0, storeys: 2, height: 3.5, share: 0.25);

// --- sections ---
// A Reinforced Concrete Section for each kind of piece, C30/37 and B500B with 30 mm cover: elastic in the
// analysis, gross concrete; its bars and stirrups are read by the check.
var column = ConcreteSectionRectangle(width: 0.30, height: 0.30, top: "3Ø16", bottom: "3Ø16", sides: "1Ø16", stirrups: "Ø8/150", sectionName: "Column 300x300");
var overSupport = ConcreteSectionRectangle(width: 0.30, height: 0.50, top: "3Ø20", bottom: "2Ø16", stirrups: "Ø8/150", sectionName: "Beam over a support");
var inSpan = ConcreteSectionRectangle(width: 0.30, height: 0.50, top: "2Ø12", bottom: "3Ø20", stirrups: "Ø8/200", sectionName: "Beam in the span");
var tie = ConcreteSectionRectangle(width: 0.30, height: 0.40, top: "2Ø16", bottom: "2Ø16", stirrups: "Ø8/200", sectionName: "Tie beam 300x400");

// --- elements ---
var windward = frame.WindwardColumns.Select(line => ForceBeamColumn(line, column, elementId: "Column")).ToList();
var mainBeams = frame.Supports.Select(line => ForceBeamColumn(line, overSupport, elementId: "Beam"))
    .Concat(frame.Spans.Select(line => ForceBeamColumn(line, inSpan, elementId: "Beam"))).ToList();
var elements = new List<IElement>();
elements.AddRange(frame.Columns.Select(line => ForceBeamColumn(line, column, elementId: "Column")));
elements.AddRange(windward);
elements.AddRange(mainBeams);
elements.AddRange(frame.Ties.Select(line => ForceBeamColumn(line, tie)));

// --- supports ---
var supports = frame.Feet.Select(p => Support(p)).ToList();

// --- loads ---
// The slab on the main beams, over half the width between the frames: G 5 kN/m², Q 3 kN/m². The wind,
// W 0.8 kN/m², on the columns of the wall at x = 0, over the width of wall each catches.
var widths = frame.SupportWidths.Concat(frame.SpanWidths).ToList();
var g = LoadPattern(new ILoad[] { GravityLoad() }.Concat(mainBeams.Zip(widths, (b, w) => (ILoad)LinearLoad(b, new Vector3(0, 0, -5.0 * w)))), name: "G");
var q = LoadPattern(mainBeams.Zip(widths, (b, w) => (ILoad)LinearLoad(b, new Vector3(0, 0, -3.0 * w))), name: "Q");
var wind = LoadPattern(windward.Zip(frame.WallWidths, (c, w) => (ILoad)LinearLoad(c, new Vector3(0.8 * w, 0, 0))), name: "W");

// --- model ---
var model = AssembleModel(elements, supports, new[] { g, q, wind });

// --- load combinations and analysis ---
// EN 1990's Table A1.2(B), with ψ0 = 0.7 for the imposed load of a building. Run Analysis solves each.
var combined = LoadCombination(model,
    combination: new[] { "1.35 G + 1.5 Q", "1.35 G + 1.05 Q + 1.5 W", "G + 1.5 W", "G + Q" },
    name: new[] { "ULS 1", "ULS 2", "ULS 3", "SLS 1" },
    type: new[] { CombinationKind.ULS, CombinationKind.ULS, CombinationKind.ULS, CombinationKind.SLSCharacteristic });
var solved = RunAnalysis(combined);

// --- results ---
// Results are read one combination at a time. Utilisation reads the buckling lengths from the model:
// nothing braces the frame, so each storey is taken as swaying.
var sls = NodalDisplacements(solved, combination: "SLS 1");
var check = UtilisationConcrete(solved, combination: "ULS 2");
int worst = check.Max.IndexOf(check.Max.Max());
Console.WriteLine($"SLS 1, largest displacement: {sls.Displacement.Max(d => d.Length) * 1000:F2} mm");
Console.WriteLine($"ULS 2, largest utilisation: {check.Max[worst]:F2}, by {check.Governing[worst]}");
Console.WriteLine($"ULS 2, stirrups needed for Vy at most: {check.AswY.Max():F2} cm²/m");

// --- web page ---
ModelView(solved, combination: "SLS 1", colourBy: ColourBy.Section).Save("concrete-frame.html");
