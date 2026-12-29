// Femur: a thigh bone held at the knee with the force of the hip on its head, in Ten Node Tetrahedra
// that Mesh Solid makes from its surface, finer along the neck; and its first six modes.
// https://alpaca4d.github.io/docs/basics/elements/ten-node-tetrahedron.html#femur
// The Standardised Femur by Marco Viceconti, University of Sheffield, licensed under CC BY 4.0
// (https://doi.org/10.15131/shef.data.3839766.v1), its outer surface rebuilt as a closed solid.
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using Alpaca4d.Geometry;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// The bone's closed surface: the outer faces of a mesher's tetrahedra (Shared/Solids/Tetrahedra.cs).
var surface = Tetrahedra.Surface("Femur.txt");

// --- mesh ---
// Tetrahedra of 8 mm, 3 mm along the neck, from the middle of the head down to the shaft, back to 8 mm 3 cm away.
var neck = new Line3(new Point3(-0.045, -0.004, 0.427), new Point3(-0.005, -0.004, 0.395));
var meshed = MeshSolid(new object[] { surface }, size: new[] { 0.008 }, refinements: new[] { MeshRefinement(neck, size: 0.003, reach: 0.03) });

// --- sections and elements ---
var bone = ElasticIsotropic("Cortical bone", e: 17e6, g: 6.54e6, nu: 0.3, rho: 1900);
var elements = meshed.Tetrahedra[0].Select(t => TenNodeTetrahedron(t, bone)).ToList();

// --- supports ---
// Held at the knee, as in a pot of cement: the elements' ten nodes each, those in the bottom 2 cm, once each.
var knee = Tetrahedra.NodesBelow(elements, height: 0.02, tolerance: 0.0001);
var supports = knee.Select(p => Support(p, rx: false, ry: false, rz: false)).ToList();

// --- loads ---
// The hip's force when walking, 2 kN leaning 13° from the shaft, shared among the nodes within 15 mm
// of the top of the head.
var nodes = elements.SelectMany(e => e.Mesh.Vertices).ToList();
var top = nodes.OrderBy(p => p.Z).Last();
var head = Tetrahedra.Once(nodes.Where(p => p.DistanceTo(top) < 0.015), tolerance: 0.0001);
var hip = new Vector3(0.45, 0.0, -1.949) * (1.0 / head.Count);
var pattern = LoadPattern(head.Select(p => (ILoad)PointLoad(p, hip)).ToList());

// --- model and analysis ---
// Tolerance 0.1 mm: the 1 cm default would weld the tetrahedra's nodes.
var model = AssembleModel(elements, supports, new[] { pattern }, tolerance: 0.0001);
var solved = RunAnalysis(model, AnalysisSettings());
var modal = NaturalVibration(model, vibrationModes: 6);

// --- results ---
var displacements = NodalDisplacements(solved);
Console.WriteLine($"The head moves {displacements.Displacement.Max(d => d.Length) * 1000:F1} mm");
Console.WriteLine($"Modes: {string.Join(", ", modal.Frequencies.Select(f => $"{f:F0}"))} Hz");

// --- web page ---
ModelView(solved, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 20, extruded: false).Save("femur.html");
ModelView(modal, step: 0, results: new[] { "Displacement: Magnitude" }, deformed: true, extruded: false).Save("femur-modes.html");
