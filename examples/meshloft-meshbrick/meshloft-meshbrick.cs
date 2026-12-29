// Mesh Loft - Mesh Series to Brick: a concrete barrel vault 8 m across, 2.5 m high, 6 m long and 400 mm
// thick, built of bricks from nothing but polylines, carrying its own weight to its springings.
// https://alpaca4d.github.io/examples/meshloft-meshbrick/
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
// The vault, and its bricks: round the arc, along it and through its thickness.
double span = 8, rise = 2.5, length = 6, thickness = 0.4;
int around = 24, along = 12, layers = 5;

// Layers + 1 surfaces through the thickness, inside to outside, each a row of polylines across the
// vault, each round an arc through the feet and the crown.
double radius = (span * span / 4 + rise * rise) / (2 * rise);
double sweep = Math.Asin(span / 2 / radius);
var surfaces = new List<List<List<Point3>>>();
for (int k = 0; k <= layers; k++)
{
    double r = radius - thickness / 2 + thickness * k / layers;
    surfaces.Add(Enumerable.Range(0, along + 1).Select(j => Enumerable.Range(0, around + 1)
        .Select(i => -sweep + 2 * sweep * i / around)
        .Select(a => new Point3(r * Math.Sin(a), length * j / along, rise - radius + r * Math.Cos(a)))
        .ToList()).ToList());
}

// --- sections and elements ---
// Mesh Loft makes each surface a mesh of quads; Mesh Series to Brick puts a layer of eight node
// bricks between each two meshes.
var meshes = surfaces.Select(rows => MeshLoft(rows)).ToList();
var concrete = ElasticIsotropic("C30/37", e: 33e6, g: 33e6 / 2.4, nu: 0.2, rho: 2500);
var bricks = MeshSeriesToBrick(meshes).Select(h => SSPBrick(h, concrete)).ToList();

// --- supports ---
// Every node of both springings held; a brick's node has no rotations to hold.
var feet = surfaces.SelectMany(rows => rows).SelectMany(row => new[] { row[0], row[^1] });
var supports = feet.Select(p => Support(p, rx: false, ry: false, rz: false)).ToList();

// --- loads ---
var pattern = LoadPattern(new ILoad[] { GravityLoad() }, name: "Own weight");

// --- model and analysis ---
var model = AssembleModel(bricks, supports, new[] { pattern });
var solved = RunAnalysis(model, AnalysisSettings());

// --- results ---
var reactions = ReactionForces(solved);
var stresses = BrickStresses(solved);
double thrust = Enumerable.Range(0, reactions.SupportPosition.Count).Where(i => reactions.SupportPosition[i].Origin.X < 0).Sum(i => reactions.ReactionForce[i].X);
Console.WriteLine($"Each springing: {reactions.ReactionForce.Sum(f => f.Z) / 2 / length:F1} kN/m down, {thrust / length:F1} kN/m of thrust");
Console.WriteLine($"Von Mises: {stresses.VonMises.Min() / 1000:F3} to {stresses.VonMises.Max() / 1000:F3} MPa");

// --- web page ---
ModelView(solved, results: new[] { "Brick stresses: Von Mises" }, deformed: true, deformScale: 2000).Save("meshloft-meshbrick.html");
