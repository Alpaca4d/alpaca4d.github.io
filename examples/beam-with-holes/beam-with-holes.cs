// Steel Beam with Holes: a simply supported S355 beam 2.4 m long, 300 mm deep and 80 mm thick, with six
// round holes 180 mm across, loaded across its top at midspan past first yield in twenty steps, as Ten
// Node Tetrahedra of J2Plasticity steel. https://alpaca4d.github.io/examples/beam-with-holes/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Geometry;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// The tetrahedra gmsh wrote (Shared/Plasticity).
var gmsh = Plasticity.Read("PerforatedBeam.txt");

// --- sections and elements ---
// S355 that yields, perfectly plastic. Ten Node Tetrahedra need an OpenSees newer than 3.8.0.
var steel = J2Plasticity("S355", e: 210e6, nu: 0.3, fy: 355000, h: 0, rho: 7850);
var tetrahedra = gmsh.TetrahedronMeshes().Select(mesh => TenNodeTetrahedron(mesh, steel)).ToList();

// --- nodes ---
// Every element's ten nodes: their corners and the middles of their edges.
var nodes = tetrahedra.SelectMany(t => t.Mesh.Vertices).ToList();

// --- supports ---
// The end faces hold Y and Z and turn; the node nearest the middle of the underside holds it along X.
var ends = Plasticity.OnceEach(nodes.Where(p => Math.Abs(p.X - 1.2) > 1.1995));
var midspan = nodes.MinBy(p => p.DistanceTo(new Point3(1.2, 0.04, 0)));
var supports = ends.Select(p => Support(p, tx: false, rx: false, ry: false, rz: false))
    .Append(Support(midspan, ty: false, tz: false, rx: false, ry: false, rz: false))
    .ToList();

// --- loads ---
// 740 kN on a strip 100 mm wide across the top at midspan, shared among its nodes; a Linear Time Series
// grows it with the steps.
var strip = Plasticity.OnceEach(nodes.Where(p => Math.Abs(p.X - 1.2) < 0.0501 && p.Z > 0.2999));
var load = LoadPattern(strip.Select(p => PointLoad(p, new Vector3(0, 0, 1) * (-740.0 / strip.Count))).ToList(), LinearTimeSeries());

// --- model ---
var model = AssembleModel(tetrahedra, supports, new[] { load }, tolerance: 0.001);

// --- analysis ---
// Twenty steps of 5% of the load, Newton iterating until the displacement increment is under 1e-8 m.
var settings = AnalysisSettings(
    test: Test(TestType.NormDispIncr, tolerance: 1e-8, iteration: 30),
    algorithm: AlgorithmType.Newton,
    integrator: LoadControl(0.05),
    analysisSteps: AnalysisStep(20));
var solved = RunAnalysis(model, settings);

// --- results ---
// The load-deflection curve: at each step the load, the deflection at the middle of the underside, and
// the largest Von Mises stress in the beam.
var positions = NodalDisplacements(solved).Position;
int middle = positions.IndexOf(positions.MinBy(p => p.DistanceTo(new Point3(1.2, 0.04, 0))));
var curve = Steps(solved).Select(s => (
    Load: 740 * 0.05 * (s + 1),
    Sag: -NodalDisplacements(solved, step: s).Displacement[middle].Z,
    VonMises: BrickStresses(solved, step: s).VonMises.Max()))
    .ToList();

var firstYield = curve.First(point => point.VonMises >= 0.999 * 355000);
Console.WriteLine($"The steel first yields by {firstYield.Load:F0} kN; at {curve[^1].Load:F0} kN the beam sags {curve[^1].Sag * 1000:F1} mm");

// --- web page ---
// Von Mises at the last step, 15 times the deflection: orange where the steel yields.
ModelView(solved, step: 19, colours: Plasticity.StressColours, range: new[] { (0.0, 355.0) },
          results: new[] { "Brick stresses: VonMises" }, deformed: true, deformScale: 15, extruded: false)
    .Save("beam-with-holes.html");
