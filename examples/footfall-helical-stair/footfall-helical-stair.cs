// Footfall on a Helical Stair: a stair of steel plates round an open well - a ribbon climbing 3.6 m as it
// turns 300° between two curved parapets that carry it - and how much it shakes when people walk up and
// down it, after SCI P354. https://alpaca4d.github.io/examples/footfall-helical-stair/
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
// From Shared/Dynamics/Stairs.cs: 20 risers, a well 0.8 m in radius, 1.1 m wide, parapets 1 m tall.
var stair = Stairs.Helical(height: 3.6, risers: 20, turnDegrees: 300, innerRadius: 0.8, width: 1.1, parapet: 1.0);

// --- sections and elements ---
// S355 plates as ASD Shells: a 15 mm ribbon and 12 mm parapets.
var steel = ElasticIsotropic("S355 plate", e: 210e6, g: 210e6 / 2.6, nu: 0.3, rho: 7850);
var ribbon = ASDShell(stair.Ribbon, PlateFiberSection("Ribbon plate", thickness: 0.015, material: steel));
var parapetPlate = PlateFiberSection("Parapet plate", thickness: 0.012, material: steel);
var elements = new List<IElement>(ribbon);
elements.AddRange(ASDShell(stair.InnerParapet, parapetPlate));
elements.AddRange(ASDShell(stair.OuterParapet, parapetPlate));

// --- supports ---
// Built in at both ends, the ribbon and both parapets.
var supports = stair.Supports.Select(p => Support(p)).ToList();

// --- masses and loads ---
// The mass in use (P354), on top of the steel's own: the steps and their finishes in full and a tenth of
// the imposed load, on the ribbon. Mass from Loads makes the weight of the patterns it names mass; Natural
// Vibration does not apply them.
var finishes = LoadPattern(ribbon.Select(shell => MeshLoad(shell, new Vector3(0, 0, -1.0))), name: "Finishes");
var imposed = LoadPattern(ribbon.Select(shell => MeshLoad(shell, new Vector3(0, 0, -4.0))), name: "Imposed");
var mass = new object[] { finishes, imposed, MassFromLoads(new[] { "Finishes" }), MassFromLoads(new[] { "Imposed" }, factor: 0.1) };

// --- model and analysis ---
var model = AssembleModel(elements, supports, mass);
var modes = NaturalVibration(model, vibrationModes: 12);

// --- analysis and results ---
// P354's coefficients for stairs (Table 3.2): paces of 1.2 to 4.5 Hz, a 12 Hz cut-off, 0.5% damping for
// welded steel, and footsteps all the way up. With no Walk points the walker stands on every shell node.
var walked = FootfallAnalysis(modes, footsteps: stair.Steps, activity: FootfallActivity.Stairs, minimumFrequency: 1.2,
                              maximumFrequency: 4.5, frequencySteps: 331, cutOff: 12, damping: 0.005);
Console.WriteLine(walked.Footfall.Report);

// --- web page ---
// The fundamental, up and down, mode 3: steps count the modes from 0.
ModelView(modes, step: 2, results: new[] { "Displacement: Magnitude" }, deformed: true).Save("footfall-helical-stair.html");
