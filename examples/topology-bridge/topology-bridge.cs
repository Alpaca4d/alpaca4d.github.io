// Topology Bridge: where a bridge needs its material in a steel block 16 m long, 2 m wide and 4 m
// high, pinned along both ends of its bottom, its top layer a solid deck carrying 10 kN/m², found by
// SIMP, BESO and Multi-Material side by side. https://alpaca4d.github.io/examples/topology-bridge/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using Alpaca4d.Geometry;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- parameters ---
double layer = 1.0 / 3;   // three bricks a metre

// --- mesh ---
// The block (Shared/Optimisation/Bricks.cs), 3 bricks a metre: its plan meshed once, copied up a
// layer at a time, and a brick between each pair; the domain from the bottom to the deck's underside,
// the deck the one layer above.
var plan = Bricks.MeshPlane(new Point3(0, 0, 0), new Point3(16, 0, 0), new Point3(16, 2, 0), 48, 6);
var domainMeshes = MeshSeriesToBrick(Bricks.Levels(plan, Bricks.Series(0.0, layer, 12)));
var deckMeshes = MeshSeriesToBrick(Bricks.Levels(plan, Bricks.Series(4 - layer, layer, 2)));

// --- materials and elements ---
// Steel bricks, the ElementId telling the domain from the deck; concrete for Multi-Material.
var steel = ElasticIsotropic("S355", e: 210000000, g: 80769231, nu: 0.3, rho: 7850);
var concrete = ElasticIsotropic("C30/37", e: 33000000, g: 13750000, nu: 0.2, rho: 2500);
var domain = domainMeshes.Select(mesh => (IElement)SSPBrick(mesh, steel, elementId: "Domain"));
var deck = deckMeshes.Select(mesh => (IElement)SSPBrick(mesh, steel, elementId: "Deck"));

// --- supports ---
// Every node along the bottom of both ends, pinned.
var supports = new[] { 0.0, 16.0 }
    .SelectMany(x => Enumerable.Range(0, 7).Select(i => Support(new Point3(x, i * layer, 0), rx: false, ry: false, rz: false))).ToList();

// --- loads ---
// 10 kN/m² over the deck, shared equally among the nodes of its top: the plan's vertices, 4 m up.
var top = plan.Vertices.Select(p => p + new Vector3(0, 0, 4)).ToList();
var share = new Vector3(0, 0, -10.0 * 16 * 2 / top.Count);
var loads = LoadPattern(top.Select(p => (ILoad)PointLoad(p, share)).ToList());

// --- model ---
var model = AssembleModel(domain.Concat(deck), supports, new[] { loads });

// --- analysis ---
// Keep names the deck, which stays solid. SIMP and BESO keep a fifth of the rest; Multi-Material
// puts at most 5% of the block in steel and 15% in concrete.
var keep = new[] { "Deck" };
var simp = TopologyOptimisation(model, keep, volumeFraction: 0.2, iterations: 100);
var beso = TopologyOptimisationBeso(model, keep, volumeFraction: 0.2, iterations: 200);
var multi = TopologyOptimisationMultiMaterial(model, keep, materials: new[] { steel, concrete }, volumeFractions: new[] { 0.05, 0.15 },
                                              iterations: 300);

// --- check of the design ---
// SIMP's design analysed as a model of its own.
var solved = RunAnalysis(simp.AlpacaModel);
var stresses = BrickStresses(solved);

// --- results ---
Console.WriteLine($"Compliance [kNm]: SIMP {simp.Compliance.Last():F5}; BESO {beso.Compliance.Last():F5}; Multi-Material {multi.Compliance.Last():F5}");
Console.WriteLine($"SIMP's design: Von Mises up to {stresses.VonMises.Max() / 1000:F2} N/mm²");

// --- web page ---
ModelView(solved, results: new[] { "Brick stresses: VonMises" }, extruded: false).Save("topology-bridge.html");
