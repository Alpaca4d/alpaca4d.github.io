// Diagrid Tower in an Earthquake: after the Guangzhou International Finance Center, 103 storeys of steel
// diagonals round a concrete core, shaken along x by all 31 s of El Centro 1940.
// https://alpaca4d.github.io/examples/diagrid-tower-earthquake/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Collections.Generic;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using Alpaca4d.Loads;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// From Shared/Earthquakes: a rounded triangle in plan, bulging half way up, the diagonals
// crossing every 12 storeys, and each floor's mass, 700 kg/m² of its area, shared between its nodes.
var tower = Structures.Diagrid(radius: 32, bulge: 0.12, around: 12, storeys: 103, storeyHeight: 4.27, nodeStoreys: 12, core: 12,
                               floorMass: 700);

// --- materials and sections ---
// Steel tubes for the diagonals, thicker to stand for concrete-filled ones, HEM1000 ring beams and 1 m
// concrete core walls.
var steel = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var diagonal = CircleCS("Tube 1800 x 180, filled", 1.8, 0.18, steel);
var ringBeam = SteelSectionLibrary("HEM1000", steel);
var wall = PlateFiberSection("1000 mm", 1.0, ElasticIsotropic("Concrete", 30e6, 30e6 / 2.4, 0.2, 2500));

// --- elements ---
var elements = new List<IElement>();
elements.AddRange(tower.Diagonals.Select(line => ForceBeamColumn(line, diagonal)));
elements.AddRange(tower.Rings.Select(line => ForceBeamColumn(line, ringBeam)));
elements.AddRange(tower.Walls.SelectMany(mesh => ASDShell(mesh, wall)));

// --- constraints and supports ---
// Built in at the ground; every floor a rigid diaphragm, moved by one of its nodes.
var supports = tower.Feet.Select(p => Support(p)).ToList();
var floors = tower.Floors.Zip(tower.Masters, (floor, master) => RigidDiaphragm(floor, retainedPoint: master)).ToList();

// --- masses and loads ---
// The floors' masses, and the ground motion: El Centro along x (Shared/ElCentro.cs).
var masses = tower.MassPoints.Zip(tower.Masses, (point, mass) => MassPoint(point, mass));
var (times, accelerations, steps) = ElCentro.First(duration: 31.0, scale: 1.0);
var quake = UniformExcitation(Direction.X, PathTimeSeries(times, accelerations), name: "El Centro along X");

// --- model ---
// Record the displacements alone.
var recorder = MPCORecorder(nodeResults: new[] { "displacement" }, elementResults: new string[0]);
var model = AssembleModel(elements, supports, masses.Cast<object>().Append(quake), floors, new[] { recorder });

// --- analysis ---
// Newmark, 0.02 s steps, Rayleigh damping of 2% at 0.11 Hz and 2 Hz.
double w1 = 2 * Math.PI * 0.11, w2 = 2 * Math.PI * 2.0, zeta = 0.02;
var settings = AnalysisSettings(
    damping: Damping(2 * zeta * w1 * w2 / (w1 + w2), betaKComm: 2 * zeta / (w1 + w2)),
    algorithm: AlgorithmType.Linear,
    integrator: Newmark(),
    analysisType: AnalysisType.Transient,
    analysisSteps: AnalysisStep(steps, dt: ElCentro.Dt));
var solved = RunAnalysis(model, settings);

// --- results ---
// The tower at step 150, 3.02 s in. The page's slider plays the earthquake.
var displacements = NodalDisplacements(solved, step: 150);
Console.WriteLine($"Largest displacement at 3.02 s: {displacements.Displacement.Max(d => d.Length) * 1000:F0} mm");

// --- web page ---
ModelView(solved, step: 150, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 40)
    .Save("diagrid-tower-earthquake.html");
