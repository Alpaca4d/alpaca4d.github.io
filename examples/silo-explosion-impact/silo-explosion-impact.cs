// Silo: a Dust Explosion and a Tractor's Impact: a feed silo of glass fibre on four steel legs, full of
// feed, and two sudden loads it can meet, each followed step by step in a transient analysis - a dust
// explosion inside it, and a tractor reversing into one of its legs.
// https://alpaca4d.github.io/examples/silo-explosion-impact/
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
// From Shared/Dynamics/Silo.cs: 2.2 m across, a 2.4 m cylinder over a 60° hopper, 32 faces round,
// faces about 0.3 m tall; filled to 75% with feed of 650 kg/m³; the tractor hits a leg 1.25 m up.
var silo = Silo.Of(radius: 1.1, cylinder: 2.4, hopperAngle: 60, outletHeight: 1.0, aroundAsked: 32, size: 0.3,
                   filled: 75, density: 650, impactHeight: 1.25);
// The explosion's pulse: up in 50 ms, gone at 150 ms. The tractor's: 5 t at 4 km/h against a contact of
// 300 kN/m, a half sine of its peak force.
var (blastTimes, blastValues) = Silo.Explosion(rise: 50, duration: 150);
var (force, _, knockTimes, knockValues) = Silo.Impact(mass: 5, speed: 4, stiffness: 300);

// --- sections and elements ---
// An 8 mm wall of glass fibre as ASD Shells, its vertices in single precision as Rhino keeps a mesh's;
// legs, brackets, rings and ties of S355.
var glass = ElasticIsotropic("Glass fibre", e: 12e6, g: 12e6 / 2.6, nu: 0.3, rho: 1850);
var wall = ASDShell(RhinoMesh.Of(silo.Vertices, silo.Faces), PlateFiberSection(thickness: 0.008, material: glass));
var steel = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var tube = SteelSectionLibrary("114.3x5", steel);
var flatBar = RectangleCS("Ring 100 x 10", width: 0.1, height: 0.01, material: steel);
var tie = SteelSectionLibrary("60.3x4", steel);
var elements = new List<IElement>(wall);
elements.AddRange(silo.Legs.Concat(silo.Brackets).Select(line => ForceBeamColumn(line, tube)));
elements.AddRange(silo.Rings.Select(line => ForceBeamColumn(line, flatBar)));
elements.AddRange(silo.Ties.Select(line => ForceBeamColumn(line, tie)));

// --- supports ---
// The legs' feet bolted down to the slab, built in.
var feet = silo.Feet.Select(p => Support(p)).ToList();

// --- masses ---
// The feed: a Mass Point at every node of each ring it reaches.
var feed = silo.MassPoints.Zip(silo.Masses, (p, m) => (object)MassPoint(p, m)).ToList();

// --- loads ---
// The dust explosion: 20 kPa on every face, outwards along its normal. The tractor: its peak force on the
// leg on +x, along -x. Each through its pulse.
var explosion = LoadPattern(wall.Select((shell, k) => MeshLoad(shell, silo.Normals[k] * 20)),
                            timeSeries: PathTimeSeries(blastTimes, blastValues), name: "Dust explosion");
var impact = LoadPattern(new[] { PointLoad(silo.Impact, new Vector3(-force, 0, 0)) },
                         timeSeries: PathTimeSeries(knockTimes, knockValues), name: "Tractor impact");

// --- analysis ---
// Newmark, Rayleigh damping of 2% at 2.4 Hz and 100 Hz; the displacements and reactions recorded.
double w1 = 2 * Math.PI * 2.4, w2 = 2 * Math.PI * 100, zeta = 0.02;
var damping = Damping(2 * zeta * w1 * w2 / (w1 + w2), betaKComm: 2 * zeta / (w1 + w2));
var recorder = MPCORecorder(nodeResults: new[] { "displacement", "reactionForce", "reactionMoment" }, elementResults: new string[0]);

// --- model and analysis ---
// The explosion is over in a tenth of a second: followed for 0.4 s, a millisecond a step.
var blastModel = AssembleModel(elements, feet, new List<object>(feed) { explosion }, recorders: new[] { recorder });
var blasted = RunAnalysis(blastModel, AnalysisSettings(damping: damping, algorithm: AlgorithmType.Linear, integrator: Newmark(),
                                                       analysisType: AnalysisType.Transient, analysisSteps: AnalysisStep(400, dt: 0.001)));

// The silo swings for seconds after the tractor: followed for 4 s, 5 ms a step.
var impactModel = AssembleModel(elements, feet, new List<object>(feed) { impact }, recorders: new[] { recorder });
var hit = RunAnalysis(impactModel, AnalysisSettings(damping: damping, algorithm: AlgorithmType.Linear, integrator: Newmark(),
                                                    analysisType: AnalysisType.Transient, analysisSteps: AnalysisStep(800, dt: 0.005)));

// --- results ---
// The explosion at step 50, as the pressure peaks, and the impact where the silo sways furthest.
var blastMoved = NodalDisplacements(blasted, step: 50).Displacement.Max(d => d.Length);
int furthest = Steps(hit).OrderByDescending(s => NodalDisplacements(hit, s).Displacement.Max(d => d.Length)).First();
var swayed = NodalDisplacements(hit, furthest).Displacement.Max(d => d.Length);
Console.WriteLine($"Dust explosion: {blastMoved * 1000:F2} mm at step 50. Tractor's impact: {swayed * 1000:F1} mm at step {furthest}.");

// --- web page ---
// The pages' sliders play each event.
ModelView(blasted, step: 50, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 600)
    .Save("silo-explosion-impact.html");
ModelView(hit, step: furthest, results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 20)
    .Save("silo-explosion-impact-tractor.html");
