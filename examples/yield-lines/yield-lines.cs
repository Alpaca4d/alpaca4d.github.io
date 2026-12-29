// Steel Plate with Yield Lines: a square S355 plate 1 x 1 m and 25 mm thick, simply supported on its four
// edges, pressed past first yield in twenty steps, as ASD Shells of J2Plasticity steel: it yields at the
// corners, then the middle, then along the diagonals. https://alpaca4d.github.io/examples/yield-lines/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Geometry;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// The mesh, 40 x 40 squares (Shared/Plasticity).
var gmsh = Plasticity.Read("PlasticityYieldLines.txt");
var nodes = gmsh.Nodes;

// --- sections and elements ---
// S355 that yields, perfectly plastic, in ten layers of 2.5 mm.
var steel = J2Plasticity("S355", e: 210e6, nu: 0.3, fy: 355000, h: 0, rho: 7850);
var section = LayeredShellSection(new[] { steel }, Enumerable.Repeat(0.025 / 10, 10), sectionName: "Plate 25 mm");
var shells = ASDShell(gmsh.ConstructMesh(), section, localXAxis: new Vector3(1, 0, 0));

// --- supports ---
// Every node on an edge held up and down, but for two corners: one held along X and Y too, the next
// along Y, so that the plate cannot slide or turn in its plane.
var edges = nodes.Where(p => p.X < 1e-6 || p.X > 1 - 1e-6 || p.Y < 1e-6 || p.Y > 1 - 1e-6).ToList();
var supports = edges.Where(p => p.Y > 1e-6 || (p.X > 1e-6 && p.X < 1 - 1e-6)).Select(p => Support(p, tx: false, ty: false, rx: false, ry: false, rz: false))
    .Concat(edges.Where(p => p.X < 1e-6 && p.Y < 1e-6).Select(p => Support(p, rx: false, ry: false, rz: false)))
    .Concat(edges.Where(p => p.X > 1 - 1e-6 && p.Y < 1e-6).Select(p => Support(p, tx: false, rx: false, ry: false, rz: false)))
    .ToList();

// --- loads ---
// 1 300 kN/m² down on every shell; a Linear Time Series grows it with the steps.
var pressure = LoadPattern(shells.Select(shell => MeshLoad(shell, new Vector3(0, 0, -1) * 1300)).ToList(), LinearTimeSeries());

// --- model ---
var model = AssembleModel(shells, supports, new[] { pressure }, tolerance: 0.0005);

// --- analysis ---
// Twenty steps of 5% of the load, Newton iterating until the displacement increment is under 1e-8 m.
var settings = AnalysisSettings(
    test: Test(TestType.NormDispIncr, tolerance: 1e-8, iteration: 50),
    algorithm: AlgorithmType.Newton,
    integrator: LoadControl(0.05),
    analysisSteps: AnalysisStep(20));
var solved = RunAnalysis(model, settings);

// --- results ---
// The load-deflection curve: at each step the pressure, the deflection at the middle, and the largest
// Von Mises stress in the plate.
var positions = NodalDisplacements(solved).Position;
int middle = positions.IndexOf(positions.MinBy(p => p.DistanceTo(new Point3(0.5, 0.5, 0))));
var curve = Steps(solved).Select(s => (
    Load: 1300 * 0.05 * (s + 1),
    Sag: -NodalDisplacements(solved, step: s).Displacement[middle].Z,
    VonMises: ShellStresses(solved, step: s).VonMises.SelectMany(shell => shell.SelectMany(layer => layer)).Max()))
    .ToList();

var firstYield = curve.First(point => point.VonMises >= 0.999 * 355000);
Console.WriteLine($"The steel first yields by {firstYield.Load:F0} kN/m²; at {curve[^1].Load:F0} kN/m² the middle sags {curve[^1].Sag * 1000:F1} mm");

// --- web page ---
// Von Mises at the last step, 4 times the deflection: orange where the steel yields.
ModelView(solved, step: 19, colours: Plasticity.StressColours, range: new[] { (0.0, 355.0) },
          results: new[] { "Shell stresses: VonMises" }, deformed: true, deformScale: 4, extruded: false)
    .Save("yield-lines.html");
