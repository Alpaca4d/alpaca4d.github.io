// The Rebellious Slave: Michelangelo's marble figure, 2.13 m on its plinth, in 28 119 Ten Node
// Tetrahedra read from a mesher's file: how its own weight comes down through it, and its first modes.
// https://alpaca4d.github.io/docs/basics/elements/ten-node-tetrahedron.html#the-rebellious-slave
// Michelangelo, Rebellious Slave, about 1513, Musée du Louvre. 3D scan of the plaster cast KAS86,
// SMK - Statens Museum for Kunst, in the public domain.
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
var meshes = Tetrahedra.Meshes("RebelliousSlave.txt");

// --- sections and elements ---
var marble = ElasticIsotropic("Carrara marble", e: 50e6, g: 20e6, nu: 0.25, rho: 2700);
var elements = meshes.Select(m => TenNodeTetrahedron(m, marble)).ToList();

// --- supports ---
// Held at every node under the plinth: the elements' ten nodes each, those below 1 mm, once each.
var plinth = Tetrahedra.NodesBelow(elements, height: 0.001, tolerance: 0.001);
var supports = plinth.Select(p => Support(p, rx: false, ry: false, rz: false)).ToList();

// --- loads ---
var pattern = LoadPattern(new ILoad[] { GravityLoad() });

// --- model and analysis ---
// Tolerance 0.1 mm: the 1 cm default is half an element here, and would weld an edge's middle node to its corners.
var model = AssembleModel(elements, supports, new[] { pattern }, tolerance: 0.0001);
var solved = RunAnalysis(model, AnalysisSettings());
var modal = NaturalVibration(model, vibrationModes: 6);

// --- results ---
// The vertical stress above the hips, 1.1 m up, and its first modes.
var stresses = BrickStresses(solved);
var aboveHips = Enumerable.Range(0, meshes.Count).Where(i => meshes[i].Vertices.Average(v => v.Z) > 1.1);
Console.WriteLine($"Vertical stress above the hips: {aboveHips.Min(i => stresses.Sigma33[i]) / 1000:F3} MPa at most");
Console.WriteLine($"Modes: {string.Join("; ", modal.Frequencies.Select(f => $"{f:F1} Hz"))}");

// --- web page ---
// σ33 over -0.4 to 0 MPa, and the first mode at its own size.
ModelView(solved, results: new[] { "Brick stresses: σ33" }, range: new[] { (-0.4, 0.0) }, extruded: false).Save("rebellious-slave.html");
ModelView(modal, step: 0, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 1.0, extruded: false)
    .Save("rebellious-slave-modes.html");
