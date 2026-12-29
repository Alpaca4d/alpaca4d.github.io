// L-Bracket: a square without its top right corner, held along the top of its upright leg and loaded
// down at the end of its lower one, found by SIMP, BESO and Multi-Material side by side.
// https://alpaca4d.github.io/examples/l-bracket/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: unit values: a modulus of 1, bricks 1 a side, a load of 1.

using System;
using System.Collections.Generic;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using Alpaca4d.Geometry;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- materials ---
// A modulus of 1, Poisson's ratio 0.3 and no weight; and a material half as stiff for Multi-Material.
var stiff = ElasticIsotropic("Stiff", e: 1, g: 0.384615384615385, nu: 0.3, rho: 0);
var soft = ElasticIsotropic("Soft", e: 0.5, g: 0.192307692307692, nu: 0.3, rho: 0);

// --- elements ---
// The domain (Shared/Optimisation/Bricks.cs): the upright leg, x 0 to 24 and z 0 to 60, and the
// lower leg, x 24 to 60 and z 0 to 24. Each side meshed in unit squares facing +y, a copy moved 1
// along y, and a brick between each pair of faces.
var bricks = new List<IElement>();
foreach (var (x0, x1, z0, z1) in new[] { (0, 24, 0, 60), (24, 60, 0, 24) })
{
    var side = Bricks.MeshPlane(new Point3(x0, 0, z0), new Point3(x0, 0, z1), new Point3(x1, 0, z1), z1 - z0, x1 - x0);
    var faces = Bricks.Moved(side, new[] { new Vector3(0, 0, 0), new Vector3(0, 1, 0) });
    bricks.AddRange(MeshSeriesToBrick(faces).Select(mesh => SSPBrick(mesh, stiff)));
}

// --- supports ---
// Every node of the top of the upright leg held, on both faces.
var supports = Enumerable.Range(0, 25)
    .SelectMany(x => new[] { 0, 1 }.Select(y => Support(new Point3(x, y, 60), rx: false, ry: false, rz: false))).ToList();

// --- loads ---
// 1 down at the middle of the end of the lower leg, half on each face.
var loads = LoadPattern(new ILoad[]
{
    PointLoad(new Point3(60, 0, 12), new Vector3(0, 0, -0.5)),
    PointLoad(new Point3(60, 1, 12), new Vector3(0, 0, -0.5)),
});

// --- model ---
var model = AssembleModel(bricks, supports, new[] { loads });

// --- analysis ---
// 40% of the volume kept. SIMP and Multi-Material with top3d's filter radius, BESO with its own;
// Multi-Material with 60% of what is kept in the stiff material and 40% in the soft.
var simp = TopologyOptimisation(model, volumeFraction: 0.4, iterations: 300, penalty: 3, filterRadius: 1.5);
var beso = TopologyOptimisationBeso(model, volumeFraction: 0.4, iterations: 300);
var multi = TopologyOptimisationMultiMaterial(model, materials: new[] { stiff, soft },
                                              volumeFractions: new[] { 0.6 * 0.4, 0.4 * 0.4 }, iterations: 300, filterRadius: 1.5);

// --- results ---
Console.WriteLine($"Compliance: SIMP {simp.Compliance.Last():F1}; BESO {beso.Compliance.Last():F1}; Multi-Material {multi.Compliance.Last():F1}");

// --- web page ---
// SIMP's design, its solid bricks.
ModelView(simp.AlpacaModel).Save("l-bracket.html");
