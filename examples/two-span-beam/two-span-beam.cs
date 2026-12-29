// Two-Span Beam: a curved steel beam about 30 m long, built in at both ends and pinned between the
// spans, sized element by element from a list of HEAs by the Section Optimiser.
// https://alpaca4d.github.io/examples/two-span-beam/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using Alpaca4d.Geometry;
using Alpaca4d.Visualisation;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// From Shared/Curve.cs: a curve through five points over a 28.7 m span and a 4.5 m rise,
// split at the middle support, each span cut into elements of about 0.25 m.
double[] along = { 0, 0.25, 0.5, 0.75, 1 };
double[] height = { 0, 0.7, 1, 0.55, 0.25 };
var curve = Curve.Interpolate(along.Zip(height, (a, h) => new Point3(a * 28.7, 0, h * 4.5)).ToList());
double middle = curve.ClosestParameter(curve.PointAtNormalised(0.5));
var (firstSpan, secondSpan) = curve.Split(middle);
var spans = new[] { firstSpan, secondSpan };
var counts = spans.Select(span => (int)Math.Round(span.Length / 0.25)).ToList();
var nodes = spans.Zip(counts, (span, count) => span.Divide(count)).ToList();
var lines = nodes.SelectMany(points => points.Zip(points.Skip(1), (a, b) => new Line3(a, b))).ToList();

// --- sections and elements ---
// HEA300 in S235 to begin with; the ElementId names the beams the design group sizes.
var s235 = (IUniaxialMaterial)MaterialLibraryElastic("S235");
var hea300 = SteelSectionLibrary("HEA300", s235);
var beams = lines.Select(line => ForceBeamColumn(line, hea300, elementId: "Beam")).ToList();

// --- supports ---
var supports = new[]
{
    Support(curve.PointAtStart),
    Support(curve.PointAtEnd),
    Support(curve.PointAt(middle), rx: false, ry: false, rz: false),
};

// --- loads ---
// 150 kN and 200 kN at the nodes nearest a quarter and three quarters of the way, and ten times the
// self-weight.
var allNodes = nodes.SelectMany(n => n).ToList();
var first = allNodes.MinBy(node => node.DistanceToSquared(curve.PointAtNormalised(0.25)));
var second = allNodes.MinBy(node => node.DistanceToSquared(curve.PointAtNormalised(0.75)));
var loads = LoadPattern(new ILoad[]
{
    PointLoad(first, new Vector3(0, 0, -150)),
    PointLoad(second, new Vector3(0, 0, -200)),
    GravityLoad(factor: 10),
});

// --- model ---
var model = AssembleModel(beams, supports, new[] { loads });

// --- analysis ---
// One design group over the whole beam, uniform off: each element takes the first HEA that holds it.
// Each element buckles over its span's length, and the beam is held sideways every 0.25 m.
string[] heas =
{
    "HEA100", "HEA120", "HEA140", "HEA160", "HEA180", "HEA200", "HEA220", "HEA240", "HEA260", "HEA280", "HEA300", "HEA320",
    "HEA340", "HEA360", "HEA400", "HEA450", "HEA500", "HEA550", "HEA600", "HEA650", "HEA700", "HEA800", "HEA900", "HEA1000",
};
var group = DesignGroup("Whole beam", new[] { "Beam" }, heas.Select(name => SteelSectionLibrary(name, s235)), uniform: false);
var spanLengths = spans.Zip(counts, (span, count) => Enumerable.Repeat(span.Length, count)).SelectMany(l => l).ToList();
var sized = SectionOptimiser(model, new[] { group }, maxUtilisation: 1.0, iterations: 20,
                             lengthY: spanLengths, lengthZ: spanLengths, lengthLT: new[] { 0.25 });

// --- results ---
Console.WriteLine($"{sized.Mass.Last():F1} kg after {sized.History.Count} rounds, utilisation up to {sized.Utilisation.Max():F3}");

// --- web page ---
ModelView(sized.AlpacaModel, colourBy: ColourBy.Section).Save("two-span-beam.html");
