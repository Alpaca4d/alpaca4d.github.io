// Footfall on a Straight Stair: 36 steps in three flights and two landings, all in one line, held only at
// its two ends, and how much it shakes when people walk up and down it, after SCI P354.
// https://alpaca4d.github.io/examples/footfall-straight-stair/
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
// From Shared/Dynamics/Stairs.cs: 1.2 m wide, three flights of 12 risers of 175 mm, 275 mm going,
// 1.2 m landings, plate stringers 400 mm deep.
var stair = Stairs.Straight(width: 1.2, risers: 12, flights: 3, riseMm: 175, goingMm: 275, landingLength: 1.2, depthMm: 400);

// --- sections and elements ---
// S355 plates as ASD Shells: 15 mm stringers, 20 mm treads and landings.
var steel = ElasticIsotropic("S355 plate", e: 210e6, g: 210e6 / 2.6, nu: 0.3, rho: 7850);
var stringerPlate = PlateFiberSection("Stringer plate", thickness: 0.015, material: steel);
var treadPlate = PlateFiberSection("Tread plate", thickness: 0.02, material: steel);
var elements = new List<IElement>(stair.Stringers.SelectMany(mesh => ASDShell(mesh, stringerPlate)));
var walkedOn = stair.Treads.Concat(stair.Landings).SelectMany(mesh => ASDShell(mesh, treadPlate)).ToList();
elements.AddRange(walkedOn);

// --- constraints and supports ---
// Pinned along the stringers' end edges, and nowhere between; each tread's corners tied to the stringers.
var supports = stair.Supports.Select(p => Support(p, rx: false, ry: false, rz: false)).ToList();
var links = stair.LinkRetained.Zip(stair.LinkConstrained, (retained, constrained) => (IConstraint)RigidLink(retained, constrained)).ToList();

// --- masses and loads ---
// The mass in use (P354), on top of the steel's own: the finishes in full and a tenth of the imposed load.
// Mass from Loads makes the weight of the patterns it names mass; Natural Vibration does not apply them.
var finishes = LoadPattern(walkedOn.Select(shell => MeshLoad(shell, new Vector3(0, 0, -0.3))), name: "Finishes");
var imposed = LoadPattern(walkedOn.Select(shell => MeshLoad(shell, new Vector3(0, 0, -4.0))), name: "Imposed");
var mass = new object[] { finishes, imposed, MassFromLoads(new[] { "Finishes" }), MassFromLoads(new[] { "Imposed" }, factor: 0.1) };

// --- model and analysis ---
var model = AssembleModel(elements, supports, mass, links);
var modes = NaturalVibration(model, vibrationModes: 15);

// --- analysis and results ---
// P354's coefficients for stairs (Table 3.2): paces of 1.2 to 4.5 Hz, a 12 Hz cut-off, 0.5% damping for
// welded steel, and footsteps all the way up. With no Walk points the walker stands on every shell node.
var walked = FootfallAnalysis(modes, footsteps: stair.Steps, activity: FootfallActivity.Stairs, minimumFrequency: 1.2,
                              maximumFrequency: 4.5, frequencySteps: 331, cutOff: 12, damping: 0.005);
Console.WriteLine(walked.Footfall.Report);

// --- web page ---
// The fundamental, up and down, mode 2: steps count the modes from 0.
ModelView(modes, step: 1, results: new[] { "Displacement: Magnitude" }, deformed: true).Save("footfall-straight-stair.html");
