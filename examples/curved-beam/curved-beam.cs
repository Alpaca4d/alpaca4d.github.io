// Curved Beam: a 12 m steel beam curving up and down, built in at its start, held up twice and free
// beyond, a cantilever with 50 kN near its far end. Two Section Optimisers size it from the one
// model: element by element within the IPE family, and as one section from a Design Group of IPEs.
// https://alpaca4d.github.io/examples/curved-beam/
// The Section Optimiser needs a licence: Alpaca4d reads the licence the plugin was given.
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
// From Shared/Curve.cs: a curve in the XZ plane through five points, 12 m long and 2 m high,
// divided into 30 equal lengths.
double[] along = { 0, 0.33, 0.6, 0.88, 1 };
double[] height = { 0, 0.65, 0.45, 0.45, 1 };
var curve = Curve.Interpolate(along.Zip(height, (a, h) => new Point3(a * 12, 0, h * 2)).ToList());
var nodes = curve.Divide(30);
var lines = nodes.Zip(nodes.Skip(1), (a, b) => new Line3(a, b)).ToList();

// --- sections and elements ---
// IPE300 in S355 to begin with. Left without a ZAxis, a beam's local z is horizontal: the depth of
// the I lies in the plane the beam curves in.
var s355 = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var ipe300 = SteelSectionLibrary("IPE300", s355);
var beams = lines.Select(line => ForceBeamColumn(line, ipe300, elementId: "Beam")).ToList();

// --- supports ---
// Built in at the start; held up, free to slide and turn, at the nodes nearest 15% and 33% of the way.
var supports = new[]
{
    Support(nodes[0]),
    Support(nodes[4], tx: false, ty: false, tz: true, rx: false, ry: false, rz: false),
    Support(nodes[10], tx: false, ty: false, tz: true, rx: false, ry: false, rz: false),
};

// --- loads ---
// 50 kN down at the node nearest 88% of the way, and the self-weight.
var loads = LoadPattern(new ILoad[] { PointLoad(nodes[26], new Vector3(0, 0, -50)), GravityLoad() });

// --- model ---
var model = AssembleModel(beams, supports, new[] { loads });

// --- analysis ---
// Element by element: no design group, each element takes the first IPE that holds it, smallest area
// first. The top flange is held sideways every 0.5 m.
var each = SectionOptimiser(model, maxUtilisation: 1.0, lengthLT: new[] { 0.5 });

// One section for the whole beam: a design group over the ElementId Beam, its IPEs tried in the order given.
string[] ipes =
{
    "IPE80", "IPE100", "IPE120", "IPE140", "IPE160", "IPE180", "IPE200", "IPE220", "IPE240",
    "IPE270", "IPE300", "IPE330", "IPE360", "IPE400", "IPE450", "IPE500", "IPE550", "IPE600",
};
var group = DesignGroup("Whole beam", new[] { "Beam" }, ipes.Select(name => SteelSectionLibrary(name, s355)));
var one = SectionOptimiser(model, new[] { group }, maxUtilisation: 1.0, lengthLT: new[] { 0.5 });

// --- results ---
Console.WriteLine($"Element by element: {each.Mass.Last():F1} kg");
Console.WriteLine($"One section: {one.Section[0]}, {one.Mass.Last():F1} kg");

// --- web page ---
ModelView(each.AlpacaModel, colourBy: ColourBy.Section).Save("curved-beam.html");
