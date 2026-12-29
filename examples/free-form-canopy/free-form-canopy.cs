// Free-form Canopy: a concrete shell 6 m by 4 m and 150 mm thick, a NURBS surface with a round hole and
// a slot cut through it, on six columns under its weight and snow, meshed by Mesh Surface on the curved
// surface itself. https://alpaca4d.github.io/examples/free-form-canopy/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using Alpaca4d.Geometry;
using Alpaca4d.Meshing;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// From Surface.cs: the surface, rising 0.8 m, cut by gmsh into a CAD file; two points and two
// curves on it, the holes' edges, and the columns: its four corners and the two points.
var canopy = Canopy.Build(length: 6, width: 4, rise: 0.8, hole: 1.0, slot: 1.2, meshSize: 0.2, holeSize: 0.05);
var surface = ReadCad(canopy.File)[0];

// --- mesh ---
// Quads of 0.2 m with a node on each point and edges along each curve, a smooth one through its
// points, and 5 cm along the holes' edges.
var refinements = canopy.Edges.Select(e => MeshRefinement(e, size: 0.05)).ToList();
var curves = canopy.Curves.Select(c => new InclusionCurve(c, straight: false));
var meshed = MeshSurface(new object[] { surface }, size: new[] { 0.2 }, refinements: refinements, points: canopy.Points, curves: curves);

// --- sections and elements ---
var concrete = ElasticIsotropic("Concrete", e: 30e6, g: 30e6 / 2.4, nu: 0.2, rho: 2500);
var shells = ASDShell(meshed.Mesh, PlateFiberSection("Thickness", thickness: 0.15, material: concrete));

// --- supports ---
// Each column holds its node in X, Y and Z.
var supports = canopy.Columns.Select(c => Support(c, rx: false, ry: false, rz: false)).ToList();

// --- loads ---
// Its own weight, and 1 kN/m² of snow on every shell.
var pattern = LoadPattern(new ILoad[] { GravityLoad(), MeshLoad(null, new Vector3(0, 0, -1)) }, name: "Weight and snow");

// --- model and analysis ---
// Tolerance 1 mm: the 1 cm default is near the smallest elements.
var model = AssembleModel(shells, supports, new[] { pattern }, tolerance: 0.001);
var solved = RunAnalysis(model, AnalysisSettings());

// --- results ---
var reactions = ReactionForces(solved);
Console.WriteLine($"{meshed.Mesh.Faces.Count} shells; the columns carry {reactions.ReactionForce.Sum(r => r.Z):F1} kN");

// --- web page ---
ModelView(solved, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 200).Save("free-form-canopy.html");
