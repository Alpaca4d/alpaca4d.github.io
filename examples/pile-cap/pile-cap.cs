// Pile Cap: a column brings 4 000 kN down onto a concrete cap 3 m square and 1 m deep on four piles,
// the six solids filled with Ten Node Tetrahedra by Mesh Solid. https://alpaca4d.github.io/examples/pile-cap/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Drawing;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// From Shared/Solids/PileCap.cs: a column 0.6 m square, the cap, and four piles 600 mm
// across, 1.8 m apart, which gmsh builds as cylinders in a CAD file.
var solids = PileCap.Solids(spacing: 1.8, diameter: 0.6, depth: 1.0, column: 0.6, edge: 0.6);
var piles = ReadCad(solids.Piles);

// --- mesh ---
// Mesh Solid meshes the six as one, sharing their nodes, 0.1 m where the column and the piles meet the cap.
var refinements = solids.Corners.Select(c => MeshRefinement(c, size: 0.1)).ToList();
var meshed = MeshSolid(new object[] { solids.Column, solids.Cap }.Concat(piles), size: new[] { 0.25 }, refinements: refinements);
var tetrahedra = meshed.Tetrahedra.SelectMany(t => t).ToList();

// --- materials and elements ---
var concrete = ElasticIsotropic("C30/37", e: 33e6, g: 33e6 / 2.4, nu: 0.2, rho: 2500);
var elements = tetrahedra.Select(t => TenNodeTetrahedron(t, concrete)).ToList();

// --- supports ---
// Face Nodes, [solid][face]: the column (solid 0) has its top at z = 2 m, the piles (2 to 5) their ends at z = -1.5 m.
var top = meshed.FaceNodes[0].First(f => f.Count > 0 && f.All(p => Math.Abs(p.Z - 2.0) < 1e-9));
var ends = meshed.FaceNodes.Skip(2).SelectMany(faces => faces.First(f => f.Count > 0 && f.All(p => Math.Abs(p.Z + 1.5) < 1e-9)));
var supports = ends.Select(p => Support(p, rx: false, ry: false, rz: false)).ToList();

// --- loads ---
// Its own weight, and 4 000 kN on the column's top shared as a uniform pressure (Shared/Solids/PileCap.cs).
var (points, forces) = PileCap.TopLoad(tetrahedra, top, load: 4000);
var loads = new ILoad[] { GravityLoad() }.Concat(points.Zip(forces, (p, f) => PointLoad(p, f)));
var pattern = LoadPattern(loads, name: "Weight and load");

// --- model and analysis ---
// Tolerance 1 mm, below the tetrahedra's size.
var model = AssembleModel(elements, supports, new[] { pattern }, tolerance: 0.001);
var solved = RunAnalysis(model, AnalysisSettings());

// --- results ---
// The piles carry the load and the concrete's weight; the cap's underside is in tension between them.
var reactions = ReactionForces(solved);
var stresses = BrickStresses(solved);
var capSigma11 = stresses.Sigma11.Skip(meshed.Tetrahedra[0].Count).Take(meshed.Tetrahedra[1].Count);
Console.WriteLine($"The piles carry {reactions.ReactionForce.Sum(r => r.Z):F0} kN; largest σ11 in the cap: {capSigma11.Max() / 1000:F2} MPa");

// --- web page ---
// σ11 from -1.5 to 1.5 MPa: compression blue, none pale grey, tension orange.
var colours = new[] { Color.FromArgb(0x42, 0x88, 0xF7), Color.FromArgb(0xF4, 0xF4, 0xF4), Color.FromArgb(0xEB, 0x6C, 0x3F) };
ModelView(solved, results: new[] { "Brick stresses: σ11" }, colours: colours, range: new[] { (-1.5, 1.5) }).Save("pile-cap.html");
