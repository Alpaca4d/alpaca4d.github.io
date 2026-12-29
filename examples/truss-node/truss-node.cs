// Truss Node: where a node of a space truss needs its steel, found by SIMP and BESO, and by
// Multi-Material in steel and aluminium, in a cube of bricks 1 m a side, where two chords along x, two along y, a post and four diagonals meet.
// https://alpaca4d.github.io/examples/truss-node/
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

// --- materials ---
var steel = ElasticIsotropic("S355", e: 210000000, g: 80769231, nu: 0.3, rho: 7850);
var aluminium = ElasticIsotropic("Aluminium", e: 70000000, g: 26300000, nu: 0.33, rho: 2700);

// --- elements ---
// The node (Shared/Optimisation/Bricks.cs), 20 bricks a metre every way: its plan meshed once,
// copied up a layer at a time, and a brick between each pair.
var plan = Bricks.MeshPlane(new Point3(0, 0, 0), new Point3(1, 0, 0), new Point3(1, 1, 0), 20, 20);
var node = MeshSeriesToBrick(Bricks.Levels(plan, Bricks.Series(0.0, 0.05, 21)))
    .Select(mesh => (IElement)SSPBrick(mesh, steel, elementId: "Node"));

// The members, a stub of bricks each, 0.2 m square and 0.2 m long, from x0 to x1, y0 to y1 and z0 to z1.
var members = new (double X0, double X1, double Y0, double Y1, double Z0, double Z1)[]
{
    (1.0, 1.2, 0.4, 0.6, 0.4, 0.6), (-0.2, 0.0, 0.4, 0.6, 0.4, 0.6),     // chords along x
    (0.4, 0.6, 1.0, 1.2, 0.4, 0.6), (0.4, 0.6, -0.2, 0.0, 0.4, 0.6),     // chords along y
    (0.4, 0.6, 0.4, 0.6, 1.0, 1.2),                                       // the post
    (0.0, 0.2, 0.0, 0.2, -0.2, 0.0), (0.8, 1.0, 0.0, 0.2, -0.2, 0.0),    // the diagonals
    (0.0, 0.2, 0.8, 1.0, -0.2, 0.0), (0.8, 1.0, 0.8, 1.0, -0.2, 0.0),
};
var stubs = members.SelectMany(m => MeshSeriesToBrick(Bricks.Box(m.X0, m.X1, m.Y0, m.Y1, m.Z0, m.Z1, 20)))
    .Select(mesh => (IElement)SSPBrick(mesh, steel, elementId: "Member"));

// --- supports ---
// Every node of the diagonals' feet held: each foot the rectangle from a to b and on to c.
var feet = new[]
{
    (new Point3(0.0, 0.0, -0.2), new Point3(0.2, 0.0, -0.2), new Point3(0.2, 0.2, -0.2)),
    (new Point3(0.8, 0.0, -0.2), new Point3(1.0, 0.0, -0.2), new Point3(1.0, 0.2, -0.2)),
    (new Point3(0.0, 0.8, -0.2), new Point3(0.2, 0.8, -0.2), new Point3(0.2, 1.0, -0.2)),
    (new Point3(0.8, 0.8, -0.2), new Point3(1.0, 0.8, -0.2), new Point3(1.0, 1.0, -0.2)),
};
var supports = feet.SelectMany(f => Bricks.EndNodes(f.Item1, f.Item2, f.Item3, 20))
    .Select(p => Support(p, rx: false, ry: false, rz: false)).ToList();

// --- loads ---
// The chords pulled with 450 and 250 kN and pushed with 300 and 150 kN, the post bringing 600 kN
// down: each end's force shared evenly over the nodes of the rectangle from a to b and on to c.
var ends = new[]
{
    (new Point3(1.2, 0.4, 0.4), new Point3(1.2, 0.6, 0.4), new Point3(1.2, 0.6, 0.6), new Vector3(450, 0, 0)),
    (new Point3(-0.2, 0.4, 0.4), new Point3(-0.2, 0.6, 0.4), new Point3(-0.2, 0.6, 0.6), new Vector3(-250, 0, 0)),
    (new Point3(0.4, 1.2, 0.4), new Point3(0.6, 1.2, 0.4), new Point3(0.6, 1.2, 0.6), new Vector3(0, -300, 0)),
    (new Point3(0.4, -0.2, 0.4), new Point3(0.6, -0.2, 0.4), new Point3(0.6, -0.2, 0.6), new Vector3(0, 150, 0)),
    (new Point3(0.4, 0.4, 1.2), new Point3(0.6, 0.4, 1.2), new Point3(0.6, 0.6, 1.2), new Vector3(0, 0, -600)),
};
var pointLoads = new List<ILoad>();
foreach (var (a, b, c, force) in ends)
{
    var nodes = Bricks.EndNodes(a, b, c, 20);
    pointLoads.AddRange(nodes.Select(p => PointLoad(p, force / nodes.Count)));
}
var loads = LoadPattern(pointLoads);

// --- model ---
var model = AssembleModel(node.Concat(stubs), supports, new[] { loads });

// --- optimisation ---
// Three ways to the design. SIMP and BESO keep 12% of the node;
// Multi-Material puts at most 4% of it in steel and 8% in aluminium.
// Keep names the members' stubs, which stay solid.
var keep = new[] { "Member" };
const double volumeFraction = 0.12;
var simp = TopologyOptimisation(model, keep, volumeFraction: volumeFraction, iterations: 200);
var beso = TopologyOptimisationBeso(model, keep, volumeFraction: volumeFraction, iterations: 300);
var multi = TopologyOptimisationMultiMaterial(model, keep, materials: new[] { steel, aluminium },
                                              volumeFractions: new[] { 0.04, 0.08 }, iterations: 300);

// --- analysis ---
// Each design is a model of its own, analysed as any other.
var simpSolved = RunAnalysis(simp.AlpacaModel);
var besoSolved = RunAnalysis(beso.AlpacaModel);
var multiSolved = RunAnalysis(multi.AlpacaModel);

// --- results ---
Console.WriteLine($"SIMP: compliance {simp.Compliance.Last():F4} kNm after {simp.History.Count} iterations, Von Mises up to {BrickStresses(simpSolved).VonMises.Max() / 1000:F0} N/mm²");
Console.WriteLine($"BESO: compliance {beso.Compliance.Last():F4} kNm after {beso.History.Count} iterations, Von Mises up to {BrickStresses(besoSolved).VonMises.Max() / 1000:F0} N/mm²");
Console.WriteLine($"Multi-Material: compliance {multi.Compliance.Last():F4} kNm after {multi.History.Count} iterations, Von Mises up to {BrickStresses(multiSolved).VonMises.Max() / 1000:F0} N/mm²");

// --- web page ---
ModelView(simpSolved, results: new[] { "Brick stresses: VonMises" }, extruded: false).Save("truss-node-simp.html");
ModelView(besoSolved, results: new[] { "Brick stresses: VonMises" }, extruded: false).Save("truss-node-beso.html");
ModelView(multiSolved, results: new[] { "Brick stresses: VonMises" }, extruded: false).Save("truss-node-multi-material.html");
