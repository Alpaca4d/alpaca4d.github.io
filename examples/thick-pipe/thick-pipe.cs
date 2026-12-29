// Thick Pipe under Pressure: an S355 pipe, bore 200 mm and outside 400 mm, pressed from inside past first
// yield in twenty steps: a quarter of a slice 20 mm long, in plane strain, as Ten Node Tetrahedra of
// J2Plasticity steel. https://alpaca4d.github.io/examples/thick-pipe/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Geometry;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// The tetrahedra gmsh wrote, finer at the bore (Shared/Plasticity).
var gmsh = Plasticity.Read("PlasticityPipe.txt");

// --- sections and elements ---
// S355 that yields, perfectly plastic. Ten Node Tetrahedra need an OpenSees newer than 3.8.0.
var steel = J2Plasticity("S355", e: 210e6, nu: 0.3, fy: 355000, h: 0, rho: 7850);
var tetrahedra = gmsh.TetrahedronMeshes().Select(mesh => TenNodeTetrahedron(mesh, steel)).ToList();

// --- nodes ---
// Every element's ten nodes, once each: their corners and the middles of their edges.
var nodes = Plasticity.OnceEach(tetrahedra.SelectMany(t => t.Mesh.Vertices));

// --- supports ---
// Plane strain: every node held along the pipe; the two cut faces are planes of symmetry.
var supports = nodes.Where(p => p.X < 1e-6).Select(p => Support(p, ty: false, rx: false, ry: false, rz: false))
    .Concat(nodes.Where(p => p.Y < 1e-6 && p.X > 1e-6).Select(p => Support(p, tx: false, rx: false, ry: false, rz: false)))
    .Concat(nodes.Where(p => p.X > 1e-6 && p.Y > 1e-6).Select(p => Support(p, tx: false, ty: false, rx: false, ry: false, rz: false)))
    .ToList();

// --- loads ---
// 280 MPa on the bore, as forces on its nodes (Shared/Plasticity); a Linear Time Series grows it with the steps.
var (bore, perKnm2) = Plasticity.BoreForces(gmsh, a: 0.1);
var pressure = LoadPattern(bore.Zip(perKnm2, (p, f) => PointLoad(p, new Vector3(f.X, f.Y, 0) * 280000)).ToList(), LinearTimeSeries());

// --- model ---
var model = AssembleModel(tetrahedra, supports, new[] { pressure }, tolerance: 0.0005);

// --- analysis ---
// Twenty steps of 5% of the load, Newton iterating until the displacement increment is under 1e-8 m.
var settings = AnalysisSettings(
    test: Test(TestType.NormDispIncr, tolerance: 1e-8, iteration: 50),
    algorithm: AlgorithmType.Newton,
    integrator: LoadControl(0.05),
    analysisSteps: AnalysisStep(20));
var solved = RunAnalysis(model, settings);

// --- results ---
// The pressure-widening curve: at each step the pressure [MPa], how far the bore has moved out, and the
// largest Von Mises stress in the pipe.
var positions = NodalDisplacements(solved).Position;
int atBore = positions.IndexOf(positions.MinBy(p => p.DistanceTo(new Point3(0.1, 0, 0.01))));
var curve = Steps(solved).Select(s => (
    Pressure: 280 * 0.05 * (s + 1),
    Out: NodalDisplacements(solved, step: s).Displacement[atBore].X,
    VonMises: BrickStresses(solved, step: s).VonMises.Max()))
    .ToList();

var firstYield = curve.First(point => point.VonMises >= 0.999 * 355000);
Console.WriteLine($"The steel first yields by {firstYield.Pressure:F0} MPa; at {curve[^1].Pressure:F0} MPa the bore has moved out {curve[^1].Out * 1000:F3} mm");

// --- web page ---
// Von Mises at the last step, 60 times the deformation: orange where the steel yields.
ModelView(solved, step: 19, colours: Plasticity.StressColours, range: new[] { (0.0, 355.0) },
          results: new[] { "Brick stresses: VonMises" }, deformed: true, deformScale: 60, extruded: false)
    .Save("thick-pipe.html");
