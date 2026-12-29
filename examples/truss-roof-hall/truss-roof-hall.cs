// Truss Roof Hall: a steel hall 24 m across and 30 m long, six Pratt trusses on HEA 300 columns joined
// by IPE 180 purlins, under its own weight, roof finishes and snow, factored for the ultimate limit state.
// https://alpaca4d.github.io/examples/truss-roof-hall/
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
// From Shared/Frames: trusses 2.4 m deep in eight panels, on columns 6 m tall, 6 m apart.
var hall = Structures.Hall(span: 24.0, bays: 5, spacing: 6.0, eaves: 6.0, depth: 2.4, panels: 8);

// --- sections and elements ---
// Steel sections from the library. The webs and the bracing are Trusses, which carry axial force alone.
var s355 = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var purlins = hall.Purlins.Select(line => ForceBeamColumn(line, SteelSectionLibrary("IPE180", s355))).ToList();
var elements = new List<IElement>();
elements.AddRange(hall.Columns.Select(line => ForceBeamColumn(line, SteelSectionLibrary("HEA300", s355))));
elements.AddRange(hall.Chords.Select(line => ForceBeamColumn(line, SteelSectionLibrary("HEA160", s355))));
elements.AddRange(hall.Webs.Select(line => Truss(line, SteelSectionLibrary("88.9x5", s355))));
elements.AddRange(purlins);
elements.AddRange(hall.Bracing.Select(line => Truss(line, SteelSectionLibrary("60.3x4", s355))));
elements.AddRange(hall.Struts.Select(line => ForceBeamColumn(line, SteelSectionLibrary("114.3x5", s355))));

// --- supports ---
// Each column pinned at its foot.
var supports = hall.Feet.Select(p => Support(p, rx: false, ry: false, rz: false)).ToList();

// --- loads ---
// On each purlin, the pressure times the width of roof it carries: 0.5 kN/m² of finishes, 1 kN/m² of
// snow. The factors of the ultimate limit state, snow leading, go on the load patterns.
var finishes = purlins.Zip(hall.PurlinWidths, (purlin, w) => (ILoad)LinearLoad(purlin, new Vector3(0, 0, -0.5 * w)));
var snow = purlins.Zip(hall.PurlinWidths, (purlin, w) => (ILoad)LinearLoad(purlin, new Vector3(0, 0, -1.0 * w)));
var permanent = LoadPattern(new ILoad[] { GravityLoad() }.Concat(finishes), factor: 1.35, name: "Permanent x1.35");
var snowed = LoadPattern(snow, factor: 1.5, name: "Snow x1.5");

// --- model and analysis ---
var model = AssembleModel(elements, supports, new[] { permanent, snowed });
var solved = RunAnalysis(model);

// --- results ---
var displacements = NodalDisplacements(solved);
var reactions = ReactionForces(solved);
Console.WriteLine($"Largest displacement: {displacements.Displacement.Max(d => d.Length) * 1000:F1} mm");
Console.WriteLine($"The feet carry {reactions.ReactionForce.Sum(r => r.Z):F0} kN");

// --- web page ---
ModelView(solved, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 60).Save("truss-roof-hall.html");
