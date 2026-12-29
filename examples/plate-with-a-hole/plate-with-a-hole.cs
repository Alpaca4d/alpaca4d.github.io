// Plate with a Hole: an S355 plate 400 x 200 mm and 10 mm thick, with a hole 60 mm across in its middle,
// pulled along its length past first yield in twenty steps, as ASD Shells of J2Plasticity steel.
// https://alpaca4d.github.io/examples/plate-with-a-hole/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Geometry;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// The mesh gmsh wrote, finer round the hole (Shared/Plasticity).
var gmsh = Plasticity.Read("PlasticityPlateHole.txt");
var nodes = gmsh.Nodes;

// --- sections and elements ---
// S355 that yields, perfectly plastic, in ten layers through the plate's 10 mm.
var steel = J2Plasticity("S355", e: 210e6, nu: 0.3, fy: 355000, h: 0, rho: 7850);
var section = LayeredShellSection(new[] { steel }, Enumerable.Repeat(0.01 / 10, 10), sectionName: "Plate 10 mm");
var shells = ASDShell(gmsh.ConstructMesh(), section, localXAxis: new Vector3(1, 0, 0));

// --- supports ---
// In the plate's plane: the left edge held along X, its middle node along Y too, every node in Z.
var supports = nodes.Where(p => p.X < 1e-6 && Math.Abs(p.Y - 0.1) > 1e-6).Select(p => Support(p, ty: false, rx: false, ry: false, rz: false))
    .Concat(nodes.Where(p => p.X < 1e-6 && Math.Abs(p.Y - 0.1) < 1e-6).Select(p => Support(p, rx: false, ry: false, rz: false)))
    .Concat(nodes.Where(p => p.X > 1e-6).Select(p => Support(p, tx: false, ty: false, rx: false, ry: false, rz: false)))
    .ToList();

// --- loads ---
// 500 kN pulling the right edge, each node its share of the edge; a Linear Time Series grows it with the steps.
var (edge, shares) = Plasticity.EdgeShares(nodes, x: 0.4);
var pull = LoadPattern(edge.Zip(shares, (p, share) => PointLoad(p, new Vector3(share, 0, 0) * 500)).ToList(), LinearTimeSeries());

// --- model ---
var model = AssembleModel(shells, supports, new[] { pull }, tolerance: 0.0005);

// --- analysis ---
// Twenty steps of 5% of the load, Newton iterating until the displacement increment is under 1e-8 m.
var settings = AnalysisSettings(
    test: Test(TestType.NormDispIncr, tolerance: 1e-8, iteration: 50),
    algorithm: AlgorithmType.Newton,
    integrator: LoadControl(0.05),
    analysisSteps: AnalysisStep(20));
var solved = RunAnalysis(model, settings);

// --- results ---
// The load-displacement curve: at each step the pull, how far the middle of the pulled edge has moved,
// and the largest Von Mises stress in the plate.
var positions = NodalDisplacements(solved).Position;
int end = positions.IndexOf(positions.MinBy(p => p.DistanceTo(new Point3(0.4, 0.1, 0))));
var curve = Steps(solved).Select(s => (
    Load: 500 * 0.05 * (s + 1),
    Moved: NodalDisplacements(solved, step: s).Displacement[end].X,
    VonMises: ShellStresses(solved, step: s).VonMises.SelectMany(shell => shell.SelectMany(layer => layer)).Max()))
    .ToList();

var firstYield = curve.First(point => point.VonMises >= 0.999 * 355000);
Console.WriteLine($"The steel first yields by {firstYield.Load:F0} kN; at {curve[^1].Load:F0} kN the pulled end has moved {curve[^1].Moved * 1000:F2} mm");

// --- web page ---
// Von Mises at the last step, 30 times the deformation: orange where the steel yields.
ModelView(solved, step: 19, colours: Plasticity.StressColours, range: new[] { (0.0, 355.0) },
          results: new[] { "Shell stresses: VonMises" }, deformed: true, deformScale: 30, extruded: false)
    .Save("plate-with-a-hole.html");
