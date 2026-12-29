// Irregular Building Pushover: a small concrete building that is not regular - an L in plan, a tall ground
// storey, a top storey set back over one corner - pushed sideways until its ground storey gives way.
// https://alpaca4d.github.io/examples/irregular-building-pushover/
// Units: kN, m and s.

using System;
using System.Collections.Generic;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using Alpaca4d.Geometry;
using Alpaca4d.Loads;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// From Shared/Dynamics/IrregularBuilding.cs: bays of 6 and 5 m along x, two of 5 m along y; a 4 m
// ground storey under storeys of 3.2 m.
var frame = IrregularBuilding.Of(bayX: 6, secondBayX: 5, bayY: 5, groundStorey: 4, storey: 3.2);

// --- materials and sections ---
// Fibre sections: Concrete01 C25/30 in a grid of fibres (Shared/Dynamics/FibreGrid.cs), φ20 bars of
// ReinforcingSteel B450C, and the GJ of a cracked section.
var concrete = Concrete01("C25/30");
var rebar = ReinforcingSteel("B450C");
double bar = Math.PI * Math.Pow(0.02, 2) / 4;
// A 400 x 400 column with eight bars.
var columnBars = new[] { (-0.15, -0.15), (0.0, -0.15), (0.15, -0.15), (-0.15, 0.0), (0.15, 0.0), (-0.15, 0.15), (0.0, 0.15), (0.15, 0.15) };
var column = FiberSection(columnBars.Select(b => FiberPoint(new Point3(b.Item1, b.Item2, 0), bar, rebar)),
                          patch: new[] { Patch(FibreGrid.Of(0.4, 0.4, 10, 10), concrete) }, gj: 3000);
// A 500 deep x 300 beam, three bars at the top and three at the bottom. A beam's fibre y is its local y,
// which on a horizontal beam points up: the depth is drawn along x.
var beamBars = new[] { (-0.2, -0.1), (-0.2, 0.0), (-0.2, 0.1), (0.2, -0.1), (0.2, 0.0), (0.2, 0.1) };
var beam = FiberSection(beamBars.Select(b => FiberPoint(new Point3(b.Item1, b.Item2, 0), bar, rebar)),
                        patch: new[] { Patch(FibreGrid.Of(0.5, 0.3, 12, 6), concrete) }, gj: 3000);

// --- elements ---
var elements = new List<IElement>(frame.Columns.Select(line => ForceBeamColumn(line, column)));
var beams = frame.Beams.Select(line => ForceBeamColumn(line, beam)).ToList();
elements.AddRange(beams);

// --- supports ---
var supports = frame.Feet.Select(p => Support(p)).ToList();

// --- loads ---
// Its own weight and 20 kN/m on every beam, ramped up and held through the push.
var floors = LoadPattern(beams.Select(b => (ILoad)LinearLoad(b, new Vector3(0, 0, -20))).Prepend(GravityLoad()), timeSeries: LinearTimeSeries());
// The push: a force on every node above the ground, growing with its height.
var push = frame.Floors.Zip(frame.Pushes, (p, f) => PointLoad(p, f)).ToList();

// --- model ---
var model = AssembleModel(elements, supports, new[] { floors });

// --- analysis ---
// The top storey's roof pushed along x to 3% of the building's height, in 200 steps, with P-Delta.
var pushed = PushoverAnalysis(model, frame.Roof, Direction.X, target: 0.03 * (4 + 2 * 3.2), steps: 200, lateralLoads: push);

// --- results ---
var curve = pushed.Pushover;   // .Displacement, .BaseShear, .LoadFactor, .Step
Console.WriteLine($"Peak base shear {curve.BaseShear.Max():F0} kN; {pushed.HingeReport.Count} hinges, the first: {pushed.HingeReport[0]}");

// --- web page ---
// The building at the end of the push, its sway drawn twice as large, with its hinges.
ModelView(pushed, step: curve.Step[^1], results: new[] { "Displacement" }, deformed: true, deformScale: 2).Save("irregular-building-pushover.html");
