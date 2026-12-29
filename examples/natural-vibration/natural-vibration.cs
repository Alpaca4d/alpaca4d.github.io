// Natural Vibration of a Tank: a round concrete tank 4 m across and 5 m tall, its wall 200 mm thick,
// built in round its base and open at the top, and its first hundred natural modes.
// https://alpaca4d.github.io/examples/natural-vibration/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Collections.Generic;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Geometry;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// Geometry: a cylinder of radius 2 m and 5 m tall, 64 quads round and 30 up, standing on z = 0.
const int around = 64, up = 30;
var vertices = new List<Point3>();
for (int j = 0; j <= up; j++)
    for (int i = 0; i < around; i++)
        vertices.Add(new Point3(2.0 * Math.Cos(2 * Math.PI * i / around), 2.0 * Math.Sin(2 * Math.PI * i / around), 5.0 * j / up));
var faces = new List<MeshFace3>();
for (int j = 0; j < up; j++)
    for (int i = 0; i < around; i++)
        faces.Add(new MeshFace3(j * around + i, j * around + (i + 1) % around, (j + 1) * around + (i + 1) % around, (j + 1) * around + i));
// Its vertices in single precision, as Rhino keeps a mesh's (Shared/Dynamics/RhinoMesh.cs).
var tank = RhinoMesh.Of(vertices, faces);

// --- sections and elements ---
// A 200 mm concrete wall of ASD Shells.
var concrete = ElasticIsotropic("Concrete", e: 30e6, g: 30e6 / 2.4, nu: 0.2, rho: 2500);
var shells = ASDShell(tank, PlateFiberSection("Wall", thickness: 0.2, material: concrete));

// --- supports ---
// Built in at every node round the base: the first ring of vertices.
var supports = vertices.Take(around).Select(p => Support(p)).ToList();

// --- model and analysis ---
// No load: the tank's own weight is the mass that swings.
var model = AssembleModel(shells, supports);
var solved = NaturalVibration(model, vibrationModes: 100);

// --- results ---
var frequencies = solved.Frequencies;
Console.WriteLine($"Mode 1: {frequencies[0]:F1} Hz, mode 100: {frequencies[99]:F1} Hz");

// --- web page ---
// The first mode; the page's menu has the rest.
ModelView(solved, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 0.6).Save("natural-vibration.html");
