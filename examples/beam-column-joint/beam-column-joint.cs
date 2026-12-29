// Beam-Column Joint: where an interior joint needs its material, found by SIMP and BESO, and by
// Multi-Material in steel and concrete, in a cube of bricks 1 m a side, where a column and four beams meet.
// https://alpaca4d.github.io/examples/beam-column-joint/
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
var concrete = ElasticIsotropic("Concrete C30/37", e: 33000000, g: 13750000, nu: 0.2, rho: 2500);

// --- elements ---
// The joint (Shared/Optimisation/Bricks.cs), 20 bricks a metre every way: its plan meshed once,
// copied up a layer at a time, and a brick between each pair.
var plan = Bricks.MeshPlane(new Point3(0, 0, 0), new Point3(1, 0, 0), new Point3(1, 1, 0), 20, 20);
var joint = MeshSeriesToBrick(Bricks.Levels(plan, Bricks.Series(0.0, 0.05, 21)))
    .Select(mesh => (IElement)SSPBrick(mesh, steel, elementId: "Node"));

// The members, a stub of bricks 0.2 m long each, from x0 to x1, y0 to y1 and z0 to z1: the column,
// 0.4 m square, below and above, and the beams, 0.2 m wide and 0.4 m deep.
var members = new (double X0, double X1, double Y0, double Y1, double Z0, double Z1)[]
{
    (0.3, 0.7, 0.3, 0.7, -0.2, 0.0), (0.3, 0.7, 0.3, 0.7, 1.0, 1.2),
    (1.0, 1.2, 0.4, 0.6, 0.4, 0.8), (-0.2, 0.0, 0.4, 0.6, 0.4, 0.8),
    (0.4, 0.6, 1.0, 1.2, 0.4, 0.8), (0.4, 0.6, -0.2, 0.0, 0.4, 0.8),
};
var stubs = members.SelectMany(m => MeshSeriesToBrick(Bricks.Box(m.X0, m.X1, m.Y0, m.Y1, m.Z0, m.Z1, 20)))
    .Select(mesh => (IElement)SSPBrick(mesh, steel, elementId: "Member"));

// --- supports ---
// Every node of the column's foot held: the rectangle from a to b and on to c.
var foot = Bricks.EndNodes(new Point3(0.3, 0.3, -0.2), new Point3(0.7, 0.3, -0.2), new Point3(0.7, 0.7, -0.2), 20);
var supports = foot.Select(p => Support(p, rx: false, ry: false, rz: false)).ToList();

// --- loads ---
// Each end's force shared evenly over its nodes. The column brings 1 500 kN down at its head.
var pointLoads = new List<ILoad>();
var head = Bricks.EndNodes(new Point3(0.3, 0.3, 1.2), new Point3(0.7, 0.3, 1.2), new Point3(0.7, 0.7, 1.2), 20);
pointLoads.AddRange(head.Select(p => PointLoad(p, new Vector3(0, 0, -1500) / head.Count)));

// Each beam's end, from (x0, y0) to (x1, y1) and 0.4 to 0.8 m up, brings its shear down over the whole
// end, and its hogging moment as a couple: the top half pulled out, the bottom half pushed in, by 2M/0.4.
foreach (var (x0, y0, x1, y1, outward, shear, moment) in new[]
{
    (1.2, 0.4, 1.2, 0.6, new Vector3(1, 0, 0), 150.0, 150.0),
    (-0.2, 0.4, -0.2, 0.6, new Vector3(-1, 0, 0), 150.0, 80.0),
    (0.4, 1.2, 0.6, 1.2, new Vector3(0, 1, 0), 100.0, 100.0),
    (0.4, -0.2, 0.6, -0.2, new Vector3(0, -1, 0), 100.0, 100.0),
})
{
    var end = Bricks.EndNodes(new Point3(x0, y0, 0.4), new Point3(x1, y1, 0.4), new Point3(x1, y1, 0.8), 20);
    var top = Bricks.EndNodes(new Point3(x0, y0, 0.6), new Point3(x1, y1, 0.6), new Point3(x1, y1, 0.8), 20);
    var bottom = Bricks.EndNodes(new Point3(x0, y0, 0.4), new Point3(x1, y1, 0.4), new Point3(x1, y1, 0.6), 20);
    var pulled = outward * (2 * moment / 0.4);
    pointLoads.AddRange(end.Select(p => PointLoad(p, new Vector3(0, 0, -shear) / end.Count)));
    pointLoads.AddRange(top.Select(p => PointLoad(p, pulled / top.Count)));
    pointLoads.AddRange(bottom.Select(p => PointLoad(p, -pulled / bottom.Count)));
}
var loads = LoadPattern(pointLoads);

// --- model ---
var model = AssembleModel(joint.Concat(stubs), supports, new[] { loads });

// --- optimisation ---
// Three ways to the design. SIMP and BESO keep 20% of the joint;
// Multi-Material puts at most 6% of it in steel and 14% in concrete.
// Keep names the members' stubs, which stay solid.
var keep = new[] { "Member" };
const double volumeFraction = 0.2;
var simp = TopologyOptimisation(model, keep, volumeFraction: volumeFraction, iterations: 200);
var beso = TopologyOptimisationBeso(model, keep, volumeFraction: volumeFraction, iterations: 300);
var multi = TopologyOptimisationMultiMaterial(model, keep, materials: new[] { steel, concrete },
                                              volumeFractions: new[] { 0.06, 0.14 }, iterations: 300);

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
ModelView(simpSolved, results: new[] { "Brick stresses: VonMises" }, extruded: false).Save("beam-column-joint-simp.html");
ModelView(besoSolved, results: new[] { "Brick stresses: VonMises" }, extruded: false).Save("beam-column-joint-beso.html");
ModelView(multiSolved, results: new[] { "Brick stresses: VonMises" }, extruded: false).Save("beam-column-joint-multi-material.html");
