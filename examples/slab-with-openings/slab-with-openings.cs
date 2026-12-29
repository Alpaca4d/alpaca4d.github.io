// Slab with Openings: a concrete slab 12 m by 8 m and 250 mm thick on twelve columns, with a stair
// opening and a round shaft, carrying 10 kN/m², meshed by Mesh Surface.
// https://alpaca4d.github.io/examples/slab-with-openings/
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

// --- geometry ---
// The slab, anticlockwise seen from above so that it faces up, with a stair opening 2.4 m by 1.2 m
// and a shaft 1 m across, a polygon of 21 sides; a column every 4 m each way.
var stair = new List<Point3> { new Point3(4.8, 1.4, 0), new Point3(7.2, 1.4, 0), new Point3(7.2, 2.6, 0), new Point3(4.8, 2.6, 0) };
var shaft = Enumerable.Range(0, 21)
    .Select(k => new Point3(10 + 0.5 * Math.Cos(2 * Math.PI * k / 21), 6 + 0.5 * Math.Sin(2 * Math.PI * k / 21), 0))
    .ToList();
var outline = new List<Point3> { new Point3(0, 0, 0), new Point3(12, 0, 0), new Point3(12, 8, 0), new Point3(0, 8, 0) };
var slab = new FlatSurface3(outline, new[] { stair, shaft });
var columns = (from y in new[] { 0.0, 4, 8 } from x in new[] { 0.0, 4, 8, 12 } select new Point3(x, y, 0)).ToList();

// --- mesh ---
// Quads of 0.4 m with a node at every column, 0.1 m round the columns and 0.15 m along the openings' edges.
var refinements = columns.Select(c => MeshRefinement(c, size: 0.1))
    .Concat(new[] { stair, shaft }.Select(hole => MeshRefinement(hole.Append(hole[0]).ToList(), size: 0.15)))
    .ToList();
var meshed = MeshSurface(new object[] { slab }, size: new[] { 0.4 }, refinements: refinements, points: columns);

// --- sections and elements ---
var concrete = ElasticIsotropic("Slab concrete", e: 30e6, g: 30e6 / 2.4, nu: 0.2, rho: 2500);
var shells = ASDShell(meshed.Mesh, PlateFiberSection("250 mm", thickness: 0.25, material: concrete));

// --- supports ---
// Each column holds the node at its top in X, Y and Z, and lets it turn.
var supports = columns.Select(c => Support(c, rx: false, ry: false, rz: false)).ToList();

// --- loads ---
// 10 kN/m² down on every shell.
var pattern = LoadPattern(new ILoad[] { MeshLoad(null, new Vector3(0, 0, -10)) }, name: "Load");

// --- model and analysis ---
// Tolerance 1 mm: the 1 cm default is near the smallest elements.
var model = AssembleModel(shells, supports, new[] { pattern }, tolerance: 0.001);
var solved = RunAnalysis(model, AnalysisSettings());

// --- results ---
var reactions = ReactionForces(solved);
Console.WriteLine($"The columns carry {reactions.ReactionForce.Sum(r => r.Z):F0} kN, {reactions.ReactionForce.Max(r => r.Z):F0} kN the most");

// --- web page ---
ModelView(solved, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 100).Save("slab-with-openings.html");
