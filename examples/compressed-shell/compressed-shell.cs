// Compressed Shell: a concrete shell of four legs, 20 m from end to end, form-found to carry its own weight
// in compression, then analysed under it. https://alpaca4d.github.io/examples/compressed-shell/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// From FormFinding.cs, as Kangaroo finds it on the canvas: the form, and the feet it stands on.
var (form, feet) = FormFinding.Shell(span: 20.0, lift: 0.6, edgeStrength: 3.0);

// --- sections and elements ---
// 150 mm of concrete as ASD Shells.
var concrete = ElasticIsotropic("Concrete", e: 30e6, g: 30e6 / 2.4, nu: 0.2, rho: 2500);
var plate = PlateFiberSection(thickness: 0.15, material: concrete);
var shells = ASDShell(form, plate);

// --- supports and loads ---
var supports = feet.Select(p => Support(p)).ToList();
var pattern = LoadPattern(new ILoad[] { GravityLoad() }, name: "Own weight");

// --- model and analysis ---
var model = AssembleModel(shells, supports, new[] { pattern });
var solved = RunAnalysis(model);

// --- results ---
var displacements = NodalDisplacements(solved);
Console.WriteLine($"Largest displacement: {displacements.Displacement.Max(d => d.Length) * 1000:F3} mm");

// --- web page ---
// Coloured in a fixed range, 0 to 0.32 mm.
ModelView(solved, range: new[] { (0.0, 0.32) }, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 2000)
    .Save("compressed-shell.html");
