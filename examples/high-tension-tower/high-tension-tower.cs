// High-Tension Tower: a steel lattice pylon 42 m tall carrying four conductors and an earth wire, under its
// own weight and the wires', and the wind on the wires and on the tower; its axial forces.
// https://alpaca4d.github.io/examples/high-tension-tower/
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
// From Pylon.cs: a body tapering from feet 8 m apart to a shaft 2.4 m wide at 22 m, in seven panels;
// two pairs of arms 7 m long, 6 m apart, for the conductors, a shorter pair at the top for the earth wire.
var tower = Pylon.Lattice(height: 42.0, baseWidth: 8.0, waist: 2.4, waistHeight: 22.0, panels: 7, spacing: 6.0, arm: 7.0);

// --- sections and elements ---
// Steel tubes: the legs and the arms' chords as beams, the bracing as Trusses.
var s355 = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var windward = tower.WindwardLegs.Select(line => ForceBeamColumn(line, SteelSectionLibrary("193.7x10", s355))).ToList();
var elements = new List<IElement>();
elements.AddRange(tower.Legs.Select(line => ForceBeamColumn(line, SteelSectionLibrary("193.7x10", s355))));
elements.AddRange(windward);
elements.AddRange(tower.Chords.Select(line => ForceBeamColumn(line, SteelSectionLibrary("114.3x6.3", s355))));
elements.AddRange(tower.Bracing.Select(line => Truss(line, SteelSectionLibrary("76.1x4", s355))));
elements.AddRange(tower.Struts.Select(line => Truss(line, SteelSectionLibrary("60.3x4", s355))));

// --- supports ---
var supports = tower.Feet.Select(p => Support(p, rx: false, ry: false, rz: false)).ToList();

// --- loads ---
// Each conductor hangs 20 kN at the tip of its arm and the wind pushes it 12 kN along +x; the earth wire
// takes half of both. 1 kN/m² of wind on the tower falls on its windward legs, over the width each takes.
var hanging = tower.WirePoints.Select(p => (ILoad)PointLoad(p, new Vector3(0, 0, -20.0)))
    .Concat(tower.EarthPoints.Select(p => (ILoad)PointLoad(p, new Vector3(0, 0, -20.0 * 0.5))));
var blowing = tower.WirePoints.Select(p => (ILoad)PointLoad(p, new Vector3(12.0, 0, 0)))
    .Concat(tower.EarthPoints.Select(p => (ILoad)PointLoad(p, new Vector3(12.0 * 0.5, 0, 0))));
var onTower = windward.Zip(tower.WindWidths, (leg, w) => (ILoad)LinearLoad(leg, new Vector3(1.0 * w, 0, 0)));
var patterns = new[]
{
    LoadPattern(new ILoad[] { GravityLoad() }.Concat(hanging), name: "Permanent"),
    LoadPattern(blowing.Concat(onTower), name: "Wind"),
};

// --- model and analysis ---
var model = AssembleModel(elements, supports, patterns);
var solved = RunAnalysis(model);

// --- results ---
var displacements = NodalDisplacements(solved);
var axial = BeamForces(solved).N.SelectMany(n => n).ToList();   // a list per beam, along it
Console.WriteLine($"Largest displacement: {displacements.Displacement.Max(d => d.Length) * 1000:F1} mm");
Console.WriteLine($"Axial forces: from {axial.Min():F1} kN, pushed, to {axial.Max():F1} kN, pulled");

// --- web page ---
ModelView(solved, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 40).Save("high-tension-tower.html");
