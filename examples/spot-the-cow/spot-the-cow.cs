// Spot the Cow: a solid concrete cow, 2.4 m long, standing on its four hooves under its own weight,
// in 5 030 Ten Node Tetrahedra read from a mesher's file.
// https://alpaca4d.github.io/docs/basics/elements/ten-node-tetrahedron.html#spot-the-cow
// Spot by Keenan Crane, from his 3D model repository, dedicated to the public domain (CC0).
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// The tetrahedra, each a four vertex mesh (Shared/Solids/Tetrahedra.cs).
var meshes = Tetrahedra.Meshes("SpotTheCow.txt");

// --- sections and elements ---
var concrete = ElasticIsotropic("C30/37", e: 33e6, g: 13.75e6, nu: 0.2, rho: 2500);
var elements = meshes.Select(m => TenNodeTetrahedron(m, concrete)).ToList();

// --- supports ---
// Pinned at every node on the ground: the elements' ten nodes each, those below 1 mm, once each.
var hooves = Tetrahedra.NodesBelow(elements, height: 0.001, tolerance: 0.001);
var supports = hooves.Select(p => Support(p, rx: false, ry: false, rz: false)).ToList();

// --- loads ---
var pattern = LoadPattern(new ILoad[] { GravityLoad() });

// --- model and analysis ---
var model = AssembleModel(elements, supports, new[] { pattern });
var solved = RunAnalysis(model, AnalysisSettings());

// --- results ---
// The vertical stress in the legs 20 cm up: the tetrahedra whose middles are within 3 cm of it.
var stresses = BrickStresses(solved);
var legs = Enumerable.Range(0, meshes.Count).Where(i => Math.Abs(meshes[i].Vertices.Average(v => v.Z) - 0.2) < 0.03);
Console.WriteLine($"Vertical stress in the legs: {legs.Average(i => stresses.Sigma33[i]) / 1000:F3} MPa");

// --- web page ---
// σ33 over -0.15 to 0.15 MPa: fitted to everything, the pinned nodes' -1.4 MPa would leave the cow one colour.
ModelView(solved, results: new[] { "Brick stresses: σ33" }, range: new[] { (-0.15, 0.15) }, extruded: false).Save("spot-the-cow.html");
