// 3D Printed Structures: five shapes of fresh concrete printed layer by layer along their own sections, a
// filament 40 x 10 mm at 5 m/min, each checked for buckling under its own weight at a moment of its print,
// as SSP Bricks. https://alpaca4d.github.io/examples/3d-printed-structure/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s; minutes for the printing.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// Each shape cut every 10 mm up (PrintedLayers.cs), and the minutes into the print at which its
// definition checks it. The branching shell is a surface drawn in Rhino: its sections are read from
// PrintedStructure.txt, which Rhino cut.
var shapes = new[]
{
    (Name: "branching-shell", Levels: PrintedLayers.BranchingShell("PrintedStructure.txt"), Time: 4.0),
    (Name: "twisted-column", Levels: PrintedLayers.TwistedColumn(height: 0.01), Time: 8.0),
    (Name: "wavy-wall", Levels: PrintedLayers.WavyWall(height: 0.01), Time: 5.0),
    (Name: "dome", Levels: PrintedLayers.Dome(height: 0.01), Time: 6.0),
    (Name: "leaning-column", Levels: PrintedLayers.LeaningColumn(height: 0.01), Time: 10.0),
};

// --- each shape in turn ---
foreach (var shape in shapes)
{
    // The bricks printed by then, each with its age: a filament round at its sides, two bricks up a layer.
    var printed = PrintedLayers.Print(shape.Levels, shape.Time, width: 0.04, height: 0.01, rounding: 1.0, across: 1, up: 2,
                                      segment: 0.04, speed: 5.0);

    // --- materials and elements ---
    // TU/e's mortar (Wolfs, Bos and Salet, 2018): E = 0.078 + 0.0012 t MPa, t its age in minutes; each
    // brick its own material, and coloured by age, orange just printed, blue the oldest (Shared/Plasticity/Printing).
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

    // --- analysis ---
    // The factor on the concrete's weight at which the shape buckles. Over 4 000 equations, Linear
    // Buckling needs an OpenSees newer than 3.8.0.
    var buckled = LinearBuckling(model);
    Console.WriteLine($"{shape.Name}: buckles at {buckled.BucklingFactors[0]:F2} times its own weight, {shape.Time} min into the print");

    // --- web page ---
    ModelView(buckled, deformed: true).Save($"3d-printed-structure-{shape.Name}.html");
}
