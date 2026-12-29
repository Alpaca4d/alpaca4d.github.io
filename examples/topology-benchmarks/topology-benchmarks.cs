// Topology Benchmarks: two problems of top3d (Liu and Tovar, 2014), a cantilever 60 x 4 x 20 bricks
// and a simply supported beam 120 x 4 x 20, each found by SIMP, BESO and Multi-Material side by side.
// https://alpaca4d.github.io/examples/topology-benchmarks/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: top3d's: a modulus of 1, bricks 1 a side, loads of 1.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using Alpaca4d.Geometry;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- materials ---
// top3d's material: a modulus of 1, Poisson's ratio 0.3 and no weight; and one half as stiff.
var unit = ElasticIsotropic("top3d", e: 1, g: 0.384615384615385, nu: 0.3, rho: 0);
var soft = ElasticIsotropic("Soft", e: 0.5, g: 0.192307692307692, nu: 0.3, rho: 0);

// --- elements ---
// The blocks (Shared/Optimisation/Bricks.cs): each plan meshed in unit squares, copied up 20 levels,
// and a brick between each pair. The simply supported beam starts at x = 80, beside the cantilever.
var cantileverPlan = Bricks.MeshPlane(new Point3(0, 0, 0), new Point3(60, 0, 0), new Point3(60, 4, 0), 60, 4);
var cantileverBricks = MeshSeriesToBrick(Bricks.Levels(cantileverPlan, Bricks.Series(0.0, 1.0, 21)))
    .Select(mesh => SSPBrick(mesh, unit)).ToList();
var simplePlan = Bricks.MeshPlane(new Point3(80, 0, 0), new Point3(200, 0, 0), new Point3(200, 4, 0), 120, 4);
var simpleBricks = MeshSeriesToBrick(Bricks.Levels(simplePlan, Bricks.Series(0.0, 1.0, 21)))
    .Select(mesh => SSPBrick(mesh, unit)).ToList();

// --- supports and loads ---
// The cantilever: every node of its left end held, -1 at each node of the bottom edge of its free end.
var held = Enumerable.Range(0, 5)
    .SelectMany(y => Enumerable.Range(0, 21).Select(z => Support(new Point3(0, y, z), rx: false, ry: false, rz: false))).ToList();
var tipLoad = LoadPattern(Enumerable.Range(0, 5).Select(y => (ILoad)PointLoad(new Point3(60, y, 0), new Vector3(0, 0, -1))).ToList());

// The simply supported beam: pinned along the bottom edge of its left end, on rollers (free along x)
// along that of its right end, -1 at each node of the top edge at mid-span.
var ends = Enumerable.Range(0, 5).Select(y => Support(new Point3(80, y, 0), rx: false, ry: false, rz: false))
    .Concat(Enumerable.Range(0, 5).Select(y => Support(new Point3(200, y, 0), tx: false, rx: false, ry: false, rz: false))).ToList();
var middleLoad = LoadPattern(Enumerable.Range(0, 5).Select(y => (ILoad)PointLoad(new Point3(140, y, 20), new Vector3(0, 0, -1))).ToList());

// --- model ---
var cantilever = AssembleModel(cantileverBricks, held, new[] { tipLoad });
var simple = AssembleModel(simpleBricks, ends, new[] { middleLoad });

// --- analysis ---
// 30% of the volume kept, with top3d's filter radius of 1.5: SIMP and BESO for at most 200 iterations,
// Multi-Material 300, with 60% of what is kept in the unit material and 40% in the soft.
var cantileverSimp = TopologyOptimisation(cantilever, volumeFraction: 0.3, iterations: 200, filterRadius: 1.5);
var cantileverBeso = TopologyOptimisationBeso(cantilever, volumeFraction: 0.3, iterations: 200, filterRadius: 1.5);
var cantileverMulti = TopologyOptimisationMultiMaterial(cantilever, materials: new[] { unit, soft },
                                                        volumeFractions: new[] { 0.3 * 0.6, 0.3 * 0.4 }, iterations: 300, filterRadius: 1.5);
var simpleSimp = TopologyOptimisation(simple, volumeFraction: 0.3, iterations: 200, filterRadius: 1.5);
var simpleBeso = TopologyOptimisationBeso(simple, volumeFraction: 0.3, iterations: 200, filterRadius: 1.5);
var simpleMulti = TopologyOptimisationMultiMaterial(simple, materials: new[] { unit, soft },
                                                    volumeFractions: new[] { 0.3 * 0.6, 0.3 * 0.4 }, iterations: 300, filterRadius: 1.5);

// --- results ---
Console.WriteLine($"Cantilever, compliance: SIMP {cantileverSimp.Compliance.Last():F1}; BESO {cantileverBeso.Compliance.Last():F1}; " +
                  $"Multi-Material {cantileverMulti.Compliance.Last():F1}");
Console.WriteLine($"Simply supported, compliance: SIMP {simpleSimp.Compliance.Last():F1}; BESO {simpleBeso.Compliance.Last():F1}; " +
                  $"Multi-Material {simpleMulti.Compliance.Last():F1}");

// --- web page ---
// The cantilever's SIMP design, its solid bricks.
ModelView(cantileverSimp.AlpacaModel).Save("topology-benchmarks.html");
