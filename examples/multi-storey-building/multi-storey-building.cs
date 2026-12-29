// Multi-Storey Building: a reinforced concrete frame of five storeys on a grid of five bays of 6 m by three
// of 5 m, a 200 mm slab on the beams of every floor, under its own weight, finishes, people and wind; and
// its first six modes. https://alpaca4d.github.io/examples/multi-storey-building/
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
// From Building.cs: 3.5 m storeys, the slabs meshed four quads a bay each way, on the beams' cuts.
var building = Structures.Building(baysX: 5, baysY: 3, bayX: 6.0, bayY: 5.0, storeys: 5, storey: 3.5, split: 4);

// --- sections and elements ---
// C30/37 columns 400 x 400 and beams 300 x 500; 200 mm slabs as ASD Shells.
var concrete = (IUniaxialMaterial)MaterialLibraryElastic("C30_37");
var column = RectangleCS("Column 400 x 400", 0.4, 0.4, concrete);
var beam = RectangleCS("Beam 300 x 500", 0.3, 0.5, concrete);
var plate = PlateFiberSection(thickness: 0.2, material: ElasticIsotropic("Concrete", e: 30e6, g: 30e6 / 2.4, nu: 0.2, rho: 2500));
var windward = building.WindwardColumns.Select(line => ForceBeamColumn(line, column)).ToList();
var slabs = building.Slabs.SelectMany(mesh => ASDShell(mesh, plate)).ToList();
var elements = new List<IElement>();
elements.AddRange(building.Columns.Select(line => ForceBeamColumn(line, column)));
elements.AddRange(windward);
elements.AddRange(building.Beams.Select(line => ForceBeamColumn(line, beam)));
elements.AddRange(slabs);

// --- supports ---
var supports = building.Feet.Select(p => Support(p)).ToList();

// --- loads ---
// Not factored, for the deflections: 1.5 kN/m² of finishes and 3 kN/m² of people on every slab quad, as
// Mesh Loads; 0.8 kN/m² of wind on the face at x = 0, on its columns over the width of wall each carries.
var finishes = slabs.Select(shell => (ILoad)MeshLoad(shell, new Vector3(0, 0, -1.5)));
var people = slabs.Select(shell => (ILoad)MeshLoad(shell, new Vector3(0, 0, -3.0)));
var wind = windward.Zip(building.WindWidths, (c, w) => (ILoad)LinearLoad(c, new Vector3(0.8 * w, 0, 0)));
var patterns = new[]
{
    LoadPattern(new ILoad[] { GravityLoad() }.Concat(finishes), name: "Permanent"),
    LoadPattern(people, name: "Imposed"),
    LoadPattern(wind, name: "Wind"),
};

// --- model and analysis ---
var model = AssembleModel(elements, supports, patterns);
var solved = RunAnalysis(model);
// The modes from the members' and slabs' own mass.
var modal = NaturalVibration(model, vibrationModes: 6);

// --- results ---
var displacements = NodalDisplacements(solved);
Console.WriteLine($"Largest displacement: {displacements.Displacement.Max(d => d.Length) * 1000:F2} mm");
Console.WriteLine($"First mode: {modal.Frequencies[0]:F3} Hz, {modal.Periods[0]:F3} s");

// --- web page ---
ModelView(solved, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 200).Save("multi-storey-building.html");
ModelView(modal, step: 0, results: new[] { "Displacement: Magnitude" }, deformed: true).Save("multi-storey-building-modes.html");
