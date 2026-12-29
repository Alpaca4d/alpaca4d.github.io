// Roof Canopy: a row of six T-shaped steel frames, HEA 240 columns built in at their feet with IPE 270
// arms reaching 4 m each way, joined by IPE 140 purlins, under its own weight and snow lying deeper on
// the left than on the right. https://alpaca4d.github.io/examples/roof-canopy/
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
// From Shared/Frames: frames 6 m apart, 4.5 m tall, the arms rising 0.4 m to their tips.
var canopy = Structures.Canopy(frames: 6, spacing: 6.0, height: 4.5, cantilever: 4.0, rise: 0.4, purlins: 3);

// --- sections and elements ---
// HEA columns, IPE arms and purlins, and a crossed bay of tubes as Trusses.
var s355 = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var purlins = canopy.Purlins.Select(line => ForceBeamColumn(line, SteelSectionLibrary("IPE140", s355))).ToList();
var elements = new List<IElement>();
elements.AddRange(canopy.Columns.Select(line => ForceBeamColumn(line, SteelSectionLibrary("HEA240", s355))));
elements.AddRange(canopy.Arms.Select(line => ForceBeamColumn(line, SteelSectionLibrary("IPE270", s355))));
elements.AddRange(purlins);
elements.AddRange(canopy.Bracing.Select(line => Truss(line, SteelSectionLibrary("60.3x4", s355))));

// --- supports ---
// Each column built in at its foot.
var supports = canopy.Feet.Select(p => Support(p)).ToList();

// --- loads ---
// On each purlin, the snow on the width of roof it carries on each side: 1.2 kN/m² on the left, 0.4 kN/m²
// on the right.
var left = purlins.Zip(canopy.LeftWidths, (purlin, w) => (ILoad)LinearLoad(purlin, new Vector3(0, 0, -1.2 * w)));
var right = purlins.Zip(canopy.RightWidths, (purlin, w) => (ILoad)LinearLoad(purlin, new Vector3(0, 0, -0.4 * w)));
var patterns = new[]
{
    LoadPattern(new ILoad[] { GravityLoad() }, name: "Own weight"),
    LoadPattern(left.Concat(right), name: "Snow"),
};

// --- model and analysis ---
var model = AssembleModel(elements, supports, patterns);
var solved = RunAnalysis(model);

// --- results ---
// The left arms go down; the frames lean and twist, and the right arms rise.
var displacements = NodalDisplacements(solved);
Console.WriteLine($"Largest displacement: {displacements.Displacement.Max(d => d.Length) * 1000:F1} mm");

// --- web page ---
ModelView(solved, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 30).Save("roof-canopy.html");
