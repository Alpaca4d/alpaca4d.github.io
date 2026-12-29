// Printed Cylinder: a cylinder of fresh concrete, 250 mm in radius, printed in layers 40 x 10 mm at 5 m/min
// in a mortar that stiffens with age, checked for buckling under its own weight 9.42 minutes in, at 30
// layers, as SSP Bricks. https://alpaca4d.github.io/examples/printed-cylinder/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s; minutes for the printing.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// The bricks printed by 9.42 min, each with its age: 60 layers of a filament round at its sides, along a
// circle divided into segments of at most 40 mm, two bricks up a layer (PrintedLayers.cs).
var printed = PrintedLayers.Cylinder(radius: 0.25, segment: 0.04, layers: 60, width: 0.04, height: 0.01, rounding: 1.0,
                                     across: 1, up: 2, speed: 5.0, time: 9.42);

// --- sections and elements ---
// TU/e's mortar (Wolfs, Bos and Salet, 2018): E = 0.078 + 0.0012 t MPa, t its age in minutes; each brick
// its own material, and coloured by age, orange just printed, blue the oldest (Shared/Plasticity/Printing).
double oldest = printed.Bricks.Max(b => b.Age);
var bricks = printed.Bricks.Select(b =>
{
    double e = (0.078 + 0.0012 * b.Age) * 1000;
    var concrete = ElasticIsotropic($"Fresh concrete, {b.Age:F2} min", e: e, g: e / (2 * (1 + 0.3)), nu: 0.3, rho: 2070);
    return SSPBrick(Printing.Hexahedron(b.Corners), concrete, Printing.AgeColour(b.Age, oldest));
}).ToList();

// --- supports and loads ---
// The print bed holds the first layer where it rests; the concrete's own weight is the only load.
var supports = printed.Base.Select(p => Support(p)).ToList();
var weight = LoadPattern(new ILoad[] { GravityLoad() });

// --- model ---
// A tolerance below the distance between two rows of nodes.
var model = AssembleModel(bricks, supports, new[] { weight }, tolerance: 0.0005);

// --- analysis and results ---
// The factor on the concrete's weight at which the wall buckles. Over 4 000 equations, Linear Buckling
// needs an OpenSees newer than 3.8.0.
var buckled = LinearBuckling(model);
Console.WriteLine($"The wall buckles at {buckled.BucklingFactors[0]:F2} times its own weight");

// --- web page ---
ModelView(buckled, deformed: true).Save("printed-cylinder.html");
