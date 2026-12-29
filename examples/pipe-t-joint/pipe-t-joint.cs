// Pipe T-Joint: a brace 150 x 8 mm standing on a chord 300 x 10 mm, 1.8 m long, both S355, as ASD Shells
// through the middle of their walls; the brace pushed down into the chord in twenty steps, until the
// chord's J2Plasticity wall yields round the brace's foot and dents. https://alpaca4d.github.io/examples/pipe-t-joint/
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
// The mesh gmsh wrote, in three parts: the chord, the brace, and the brace's top 60 mm (Shared/Plasticity).
var gmsh = Plasticity.Read("PlasticityTJoint.txt");
var nodes = gmsh.Nodes;

// --- materials and sections ---
// S355 that yields, perfectly plastic, in ten layers through each wall. The brace's top stays elastic
// and 30 mm thick, as the end plate the load comes in through makes it.
var steel = J2Plasticity("S355", e: 210e6, nu: 0.3, fy: 355000, h: 0, rho: 7850);
var chord = LayeredShellSection(new[] { steel }, Enumerable.Repeat(0.01 / 10, 10), sectionName: "Chord 300 x 10");
var brace = LayeredShellSection(new[] { steel }, Enumerable.Repeat(0.008 / 10, 10), sectionName: "Brace 150 x 8");
var braceEnd = PlateFiberSection("Brace end, elastic", 0.03, ElasticIsotropic(e: 210e6, g: 80770000, nu: 0.3));

// --- elements ---
// Each part's Local X along its tube.
var shells = new List<IShell>();
shells.AddRange(ASDShell(gmsh.ConstructMesh(part: 0), chord, localXAxis: new Vector3(1, 0, 0)));
shells.AddRange(ASDShell(gmsh.ConstructMesh(part: 1), brace, localXAxis: new Vector3(0, 0, 1)));
shells.AddRange(ASDShell(gmsh.ConstructMesh(part: 2), braceEnd, localXAxis: new Vector3(0, 0, 1)));

// --- supports ---
// Both ends of the chord, every node of their rings, held in X, Y and Z.
var supports = nodes.Where(p => p.X < 1e-6 || p.X > 1.8 - 1e-6).Select(p => Support(p, rx: false, ry: false, rz: false)).ToList();

// --- loads ---
// 640 kN down the brace, shared among the nodes of its top; a Linear Time Series grows it with the steps.
var top = nodes.Where(p => p.Z > 0.6 - 1e-6).ToList();
var push = LoadPattern(top.Select(p => PointLoad(p, new Vector3(0, 0, 1) * (-640.0 / top.Count))).ToList(), LinearTimeSeries());

// --- model ---
var model = AssembleModel(shells, supports, new[] { push }, tolerance: 0.0005);

// --- analysis ---
// Twenty steps of 5% of the load, Newton iterating until the displacement increment is under 1 µm:
// where the yielding spreads round the brace's foot, it closes in slowly.
var settings = AnalysisSettings(
    test: Test(TestType.NormDispIncr, tolerance: 1e-6, iteration: 50),
    algorithm: AlgorithmType.Newton,
    integrator: LoadControl(0.05),
    analysisSteps: AnalysisStep(20));
var solved = RunAnalysis(model, settings);

// --- results ---
// The load-displacement curve: at each step the push, how far the brace's top has gone down, and the
// largest Von Mises stress in the joint.
var positions = NodalDisplacements(solved).Position;
int end = positions.IndexOf(positions.MinBy(p => p.DistanceTo(new Point3(0.9, 0, 0.6))));
var curve = Steps(solved).Select(s => (
    Load: 640 * 0.05 * (s + 1),
    Down: -NodalDisplacements(solved, step: s).Displacement[end].Z,
    VonMises: ShellStresses(solved, step: s).VonMises.SelectMany(shell => shell.SelectMany(layer => layer)).Max()))
    .ToList();

var firstYield = curve.First(point => point.VonMises >= 0.999 * 355000);
Console.WriteLine($"The steel first yields by {firstYield.Load:F0} kN; at {curve[^1].Load:F0} kN the brace has gone down {curve[^1].Down * 1000:F1} mm");

// --- web page ---
// Von Mises at the last step, 10 times the deformation: orange where the steel yields.
ModelView(solved, step: 19, colours: Plasticity.StressColours, range: new[] { (0.0, 355.0) },
          results: new[] { "Shell stresses: VonMises" }, deformed: true, deformScale: 10, extruded: false)
    .Save("pipe-t-joint.html");
