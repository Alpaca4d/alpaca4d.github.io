// Barrel Vault: a concrete shell 16 m across, 5 m high, 24 m long and 120 mm thick, pinned along both long
// edges, under its own weight and the wind blowing across it. https://alpaca4d.github.io/examples/barrel-vault/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// From Shared/Frames: sixteen strips round the arc, each a mesh of 24 quads along the vault, and
// each strip's wind coefficient: 0.6 on the windward quarter, -1 on the middle half, -0.4 on the leeward.
var vault = Structures.Vault(span: 16.0, rise: 5.0, length: 24.0, strips: 16, divisions: 24, windward: 0.6, crown: -1.0, leeward: -0.4);

// --- sections and elements ---
// 120 mm of concrete as ASD Shells, each strip's quads named by an ElementId, Strip_0 onwards.
var concrete = ElasticIsotropic("Concrete", e: 33e6, g: 33e6 / 2.4, nu: 0.2, rho: 2500);
var plate = PlateFiberSection(thickness: 0.12, material: concrete);
var shells = vault.Strip.Zip(vault.Names, (strip, name) => ASDShell(strip, plate, elementId: name)).SelectMany(s => s).ToList();

// --- supports ---
var supports = vault.Feet.Select(p => Support(p, rx: false, ry: false, rz: false)).ToList();

// --- loads ---
// One Mesh Load a strip, given by its ElementId: the coefficient times 0.8 kN/m² of peak velocity
// pressure, along the strip's outward normal; a positive coefficient pushes on the vault.
var wind = vault.Names.Select((name, s) => (ILoad)MeshLoad(name, vault.Normals[s] * (-vault.Coefficients[s] * 0.8)));
var patterns = new[]
{
    LoadPattern(new ILoad[] { GravityLoad() }, name: "Own weight"),
    LoadPattern(wind, name: "Wind"),
};

// --- model and analysis ---
var model = AssembleModel(shells, supports, patterns);
var solved = RunAnalysis(model);

// --- results ---
var displacements = NodalDisplacements(solved);
Console.WriteLine($"Largest displacement: {displacements.Displacement.Max(d => d.Length) * 1000:F2} mm");

// --- web page ---
ModelView(solved, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 200).Save("barrel-vault.html");
