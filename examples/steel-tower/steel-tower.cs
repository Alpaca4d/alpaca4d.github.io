// Steel Tower: a lattice tower 4 m square and 21 m tall with a stair inside, under its own weight, people
// on the stair and wind; and its first six modes. https://alpaca4d.github.io/examples/steel-tower/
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
// From Shared/Frames: four legs, a landing every 3.5 m, crossed faces, a flight a storey.
var tower = Structures.Tower(width: 4.0, levels: 6, storey: 3.5);

// --- sections and elements ---
// Tubes for the legs and the bracing, which is a Truss; IPEs for the landings and the stair.
var s355 = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var windward = tower.WindwardLegs.Select(line => ForceBeamColumn(line, SteelSectionLibrary("168.3x6.3", s355))).ToList();
var strip = tower.Strip.Select(line => ForceBeamColumn(line, SteelSectionLibrary("IPE180", s355))).ToList();
var stringers = tower.Stringers.Select(line => ForceBeamColumn(line, SteelSectionLibrary("IPE160", s355))).ToList();
var elements = new List<IElement>();
elements.AddRange(tower.Legs.Select(line => ForceBeamColumn(line, SteelSectionLibrary("168.3x6.3", s355))));
elements.AddRange(windward);
elements.AddRange(tower.Bracing.Select(line => Truss(line, SteelSectionLibrary("76.1x4", s355))));
elements.AddRange(tower.Landings.Select(line => ForceBeamColumn(line, SteelSectionLibrary("IPE180", s355))));
elements.AddRange(strip);
elements.AddRange(stringers);

// --- supports ---
// Each leg and the first flight pinned at the ground.
var supports = tower.Feet.Select(p => Support(p, rx: false, ry: false, rz: false)).ToList();

// --- loads ---
// 1 kN/m² of wind along +x on half the tower's width, on each windward leg; 4 kN/m² of people on half
// the stair's metre, on each stringer and each beam of the landings' strip.
var wind = windward.Select(leg => (ILoad)LinearLoad(leg, new Vector3(1.0 * 4.0 * 0.5, 0, 0)));
var people = strip.Concat(stringers).Select(beam => (ILoad)LinearLoad(beam, new Vector3(0, 0, -4.0 * 0.5)));
var patterns = new[]
{
    LoadPattern(new ILoad[] { GravityLoad() }, name: "Own weight"),
    LoadPattern(people, name: "Stair"),
    LoadPattern(wind, name: "Wind"),
};

// --- model and analysis ---
var model = AssembleModel(elements, supports, patterns);
var solved = RunAnalysis(model);
var modal = NaturalVibration(model, vibrationModes: 6);

// --- results ---
var displacements = NodalDisplacements(solved);
Console.WriteLine($"Largest displacement: {displacements.Displacement.Max(d => d.Length) * 1000:F1} mm");
Console.WriteLine($"First mode: {modal.Frequencies[0]:F2} Hz, {modal.Periods[0]:F3} s");

// --- web page ---
ModelView(solved, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 120).Save("steel-tower.html");
ModelView(modal, step: 0, results: new[] { "Displacement: Magnitude" }, deformed: true).Save("steel-tower-modes.html");
