// Beam Grid: a 20 m square grid of steel beams, ten bays each way, on pins at its four corners, every
// element sized on its own by the Section Optimiser within the family of the section it starts with.
// https://alpaca4d.github.io/examples/beam-grid/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Collections.Generic;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using Alpaca4d.Geometry;
using Alpaca4d.Visualisation;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// A grid line every 2 m along x and along y, cut at every crossing so that the beams meet at the nodes.
var at = Enumerable.Range(0, 11).Select(i => i * 2.0).ToList();
var lines = new List<Line3>();
foreach (double y in at)
    lines.AddRange(at.Zip(at.Skip(1), (x0, x1) => new Line3(new Point3(x0, y, 0), new Point3(x1, y, 0))));
foreach (double x in at)
    lines.AddRange(at.Zip(at.Skip(1), (y0, y1) => new Line3(new Point3(x, y0, 0), new Point3(x, y1, 0))));

// --- sections and elements ---
// An RHS 300x200x10 of S355 to begin with. Left without a ZAxis, a beam's local y points up: the
// depth of the section is vertical.
var s355 = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var rhs = SteelSectionLibrary("300x200x10", s355);
var beams = lines.Select(line => ForceBeamColumn(line, rhs, elementId: "Grid")).ToList();

// --- supports ---
var corners = new[] { new Point3(0, 0, 0), new Point3(20, 0, 0), new Point3(0, 20, 0), new Point3(20, 20, 0) };
var supports = corners.Select(p => Support(p, rx: false, ry: false, rz: false)).ToList();

// --- loads ---
// 7.5 kN down at every node, and the self-weight.
var nodeLoads = at.SelectMany(y => at.Select(x => (ILoad)PointLoad(new Point3(x, y, 0), new Vector3(0, 0, -7.5))));
var loads = LoadPattern(nodeLoads.Append(GravityLoad()));

// --- model ---
var model = AssembleModel(beams, supports, new[] { loads });

// --- analysis ---
// No design group: each element takes the first RHS that holds it, smallest area first, its
// buckling lengths worked out from the model.
var sized = SectionOptimiser(model, maxUtilisation: 1.0, iterations: 40);

// --- results ---
// The optimiser checks strength, not deflection.
var displacements = NodalDisplacements(sized.AlpacaModel);
Console.WriteLine($"{sized.Mass.Last() / 1000:F2} t after {sized.History.Count} rounds");
Console.WriteLine($"Largest displacement: {displacements.Displacement.Max(d => d.Length) * 1000:F0} mm");

// --- web page ---
ModelView(sized.AlpacaModel, colourBy: ColourBy.Section).Save("beam-grid.html");
