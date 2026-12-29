// Footfall Stair: a U-shaped steel stair between two floors 4.2 m apart, and how much it shakes when
// people walk up and down it, after SCI P354. https://alpaca4d.github.io/examples/footfall-stair/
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
// From Shared/Dynamics/Stairs.cs: 1.2 m wide, flights of 10, 4 and 10 risers, 175 mm rise, 275 mm going.
var stair = Stairs.U(width: 1.2, longRisers: 10, middleRisers: 4, riseMm: 175, goingMm: 275);

// --- materials and sections ---
// S355: hollow section stringers, RHS edge beams under the landings, CHS posts; 20 mm plate treads and landings.
var steel = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var stringer = RectangleHollowCS("Stringer, 100 wide, 8 mm thick", width: 0.1, height: 0.14, web: 0.008, topFlange: 0.008,
                                 bottomFlange: 0.008, material: steel);
var edgeBeam = SteelSectionLibrary("200x100x8", steel);
var post = SteelSectionLibrary("139.7x8", steel);
var plate = PlateFiberSection("Tread plate", thickness: 0.02, material: ElasticIsotropic("S355 plate", e: 210e6, g: 210e6 / 2.6, nu: 0.3, rho: 7850));

// --- elements ---
var elements = new List<IElement>();
elements.AddRange(stair.Stringers.Select(line => ForceBeamColumn(line, stringer)));
elements.AddRange(stair.LandingBeams.Select(line => ForceBeamColumn(line, edgeBeam)));
elements.AddRange(stair.Posts.Select(line => ForceBeamColumn(line, post)));
var walkedOn = stair.Treads.Concat(stair.Landings).SelectMany(mesh => ASDShell(mesh, plate)).ToList();
elements.AddRange(walkedOn);

// --- supports ---
// Pinned at the feet of the stringers and posts, and where the top flight meets the floor.
var supports = stair.Feet.Concat(stair.Tops).Select(p => Support(p, rx: false, ry: false, rz: false)).ToList();

// --- masses and loads ---
// The mass in use (P354), on top of the steel's own: the finishes in full and a tenth of the imposed load.
// Mass from Loads makes the weight of the patterns it names mass; Natural Vibration does not apply them.
var finishes = LoadPattern(walkedOn.Select(shell => MeshLoad(shell, new Vector3(0, 0, -0.3))), name: "Finishes");
var imposed = LoadPattern(walkedOn.Select(shell => MeshLoad(shell, new Vector3(0, 0, -4.0))), name: "Imposed");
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
// The fundamental, mode 2: steps count the modes from 0.
ModelView(modes, step: 1, results: new[] { "Displacement: Magnitude" }, deformed: true).Save("footfall-stair.html");
