// Cantilever Penalties: the cantilever papers on topology optimisation compare themselves on, twice as
// long as it is high, held along one end and loaded at the middle of the other, found by SIMP at every
// penalty from 1 to 5, by BESO and by Multi-Material. https://alpaca4d.github.io/examples/cantilever-penalties/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: unit values, as the papers have them: a modulus of 1, bricks 1 a side, a load of 1.

using System;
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
// The domain (Shared/Optimisation/Bricks.cs): the cantilever's side, 80 x 40, meshed in unit
// squares facing +y, a copy moved 1 along y, and a brick between each pair of faces.
var side = Bricks.MeshPlane(new Point3(0, 0, 0), new Point3(0, 0, 40), new Point3(80, 0, 40), 40, 80);
var faces = Bricks.Moved(side, new[] { new Vector3(0, 0, 0), new Vector3(0, 1, 0) });
var bricks = MeshSeriesToBrick(faces).Select(mesh => SSPBrick(mesh, stiff)).ToList();

// --- supports ---
// Every node of the left end held, on both faces.
var supports = Enumerable.Range(0, 41)
    .SelectMany(z => new[] { 0, 1 }.Select(y => Support(new Point3(0, y, z), rx: false, ry: false, rz: false))).ToList();

// --- loads ---
// 1 down at the middle of the free end, half on each face.
var loads = LoadPattern(new ILoad[]
{
    PointLoad(new Point3(80, 0, 20), new Vector3(0, 0, -0.5)),
    PointLoad(new Point3(80, 1, 20), new Vector3(0, 0, -0.5)),
});

// --- model ---
var model = AssembleModel(bricks, supports, new[] { loads });

// --- analysis ---
// 40% of the volume kept. SIMP at each penalty with top3d's filter radius; BESO with its own filter;
// Multi-Material with 60% of what is kept in the stiff material and 40% in the soft.
var simp = new[] { 1, 2, 3, 4, 5 }
    .Select(penalty => TopologyOptimisation(model, volumeFraction: 0.4, iterations: 300, penalty: penalty, filterRadius: 1.5))
    .ToList();
var beso = TopologyOptimisationBeso(model, volumeFraction: 0.4, iterations: 300);
var multi = TopologyOptimisationMultiMaterial(model, materials: new[] { stiff, soft },
                                              volumeFractions: new[] { 0.6 * 0.4, 0.4 * 0.4 }, iterations: 300, filterRadius: 1.5);

// --- results ---
Console.WriteLine($"Compliance, SIMP at penalties 1 to 5: {string.Join("; ", simp.Select(run => run.Compliance.Last().ToString("F1")))}");
Console.WriteLine($"Compliance, BESO: {beso.Compliance.Last():F1}; Multi-Material: {multi.Compliance.Last():F1}");

// --- web page ---
// SIMP's design at penalty 3, its solid bricks.
ModelView(simp[2].AlpacaModel).Save("cantilever-penalties.html");
