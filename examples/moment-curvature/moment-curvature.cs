// Moment Curvature: a 300 x 500 reinforced concrete section bent until it fails while 400 kN of
// compression is held on it: its curve, first yield, ultimate state and ductility.
// https://alpaca4d.github.io/examples/moment-curvature/
// Moment Curvature needs a licence: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Geometry;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// The outline meshed 12 x 20 (Shared/Sections): a Patch makes a fibre of each face. y runs along X, z along Y.
var outline = Fibres.Rectangle(-0.15, -0.25, 0.15, 0.25, u: 12, v: 20);

// --- materials ---
// Concrete01 and ReinforcingSteel with their presets, C25/30 and B450C.
var concrete = Concrete01();
var rebar = ReinforcingSteel();

// --- sections ---
// φ24 bars 30 mm in from the faces: eight along the bottom, three along the top.
var bottom = Enumerable.Range(0, 8).Select(i => new Point3(-0.12 + 0.24 * i / 7, -0.22, 0));
var top = Enumerable.Range(0, 3).Select(i => new Point3(-0.12 + 0.12 * i, 0.22, 0));
var bars = bottom.Concat(top).Select(p => FiberPoint(p, areaFiber: Fibres.Area(24), material: rebar));

var section = FiberSection(pointFiber: bars, patch: new[] { Patch(outline, concrete) });

// --- analysis ---
// 400 kN of compression held while the curvature grows, in 200 increments, until a fibre reaches its
// ultimate strain. Direction 180 puts the eight bars in tension; 0, the other way, the three.
var bent = MomentCurvature(section, axial: -400, direction: 180, numIncr: 200);
var other = MomentCurvature(section, axial: -400, direction: 0, numIncr: 200);

// --- results ---
Console.WriteLine($"First yield {bent.YieldMoment:F0} kNm, ultimate {bent.UltimateMoment:F0} kNm");
Console.WriteLine($"Ductility {bent.Ductility:F2}: {bent.Failure}");

// --- web page ---
// Both curves on a chart, first yield and the ultimate state marked, as a web page.
SectionCharts(new[] { bent, other }).Save("moment-curvature.html");
