// Connection Design: the cast steel node of a tree column, in shells, coloured by Von Mises stress. A
// trunk tube 323.9 mm across meets a sphere 500 mm across, and three branches 219.1 mm across leave it
// leaning 35° out, each carrying 250 kN down and 25 kN sideways.
// https://alpaca4d.github.io/examples/connection-design/
// gmsh 4.11 or later joins the solids, as Rhino's Boolean union does on the canvas.
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

using Alpaca4d;
using Alpaca4d.Geometry;
using Alpaca4d.Meshing;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// The tubes' axes from the node's centre: the trunk straight down, 0.8 m long; the branches 0.8 m long,
// leaning 35° off vertical, evenly round.
double lean = 35 * Math.PI / 180;
var tubes = new List<(Vector3 Direction, double Length, double Radius)> { (new Vector3(0, 0, -1), 0.8, 0.3239 / 2) };
foreach (double b in new[] { 0, 2 * Math.PI / 3, 4 * Math.PI / 3 })
    tubes.Add((new Vector3(Math.Sin(lean) * Math.Cos(b), Math.Sin(lean) * Math.Sin(b), Math.Cos(lean)), 0.8, 0.2191 / 2));

// The sphere and a cylinder a tube, each from a quarter of the sphere's diameter out, joined by gmsh's
// OpenCASCADE; the tubes' flat ends deleted, then the volume: the steel's surface, as a BREP file.
var geo = new StringBuilder("SetFactory(\"OpenCASCADE\");\nSphere(1) = {0, 0, 0, 0.25};\n");
for (int i = 0; i < tubes.Count; i++)
{
    var start = tubes[i].Direction * 0.125;
    var along = tubes[i].Direction * (tubes[i].Length - 0.125);
    geo.AppendLine(FormattableString.Invariant(
        $"Cylinder({i + 2}) = {{{start.X}, {start.Y}, {start.Z}, {along.X}, {along.Y}, {along.Z}, {tubes[i].Radius}}};"));
}
geo.AppendLine($"v() = BooleanUnion{{ Volume{{1}}; Delete; }}{{ Volume{{2:{tubes.Count + 1}}}; Delete; }};");
geo.AppendLine("Delete{ Volume{v()}; }");
foreach (var (direction, length, radius) in tubes)
{
    // The faces in a box round the tube's end: its flat end.
    var reach = new Vector3(radius + 0.001, radius + 0.001, radius + 0.001);
    var (low, high) = (direction * length - reach, direction * length + reach);
    geo.AppendLine(FormattableString.Invariant(
        $"cap() = Surface In BoundingBox{{{low.X}, {low.Y}, {low.Z}, {high.X}, {high.Y}, {high.Z}}};"));
    geo.AppendLine("Delete{ Surface{cap()}; }");
}
geo.AppendLine("Mesh.Format = 10;");   // save in the format the file's name says
geo.AppendLine("Save \"node.brep\";");

// --- mesh ---
string gmsh = Gmsh.Find(AlpacaSettings.GmshPath, out string problem) ?? throw new InvalidOperationException(problem);
string folder = Path.Combine(ResultsFolder, "geometry");
Gmsh.Run(gmsh, folder, geo.ToString(), 0);
var surface = ReadCad(Path.Combine(folder, "node.brep"));

// --- sections and elements ---
// The surface meshed in quads about 40 mm across, the welds kept as edges; S355, 25 mm thick, on ASD Shells.
var mesh = MeshSurface(surface, size: new[] { 0.04 }, elements: SurfaceElements.Quads).Mesh;
var steel = ElasticIsotropic("S355", e: 210e6, g: 81e6, nu: 0.3, rho: 7850);
var shells = ASDShell(mesh, PlateFiberSection("Wall", thickness: 0.025, material: steel));

// --- supports and loads ---
// The nodes within 10 mm of each tube's end plane: the trunk's built in; each branch's 250 kN down and 25 kN
// along x shared out evenly over its own.
var ends = tubes.Select(t => mesh.Vertices
    .Where(p => Math.Abs((p - (Point3.Origin + t.Direction * t.Length)) * t.Direction) < 0.01).ToList()).ToList();
var supports = ends[0].Select(p => Support(p)).ToList();
var loads = ends.Skip(1)
    .SelectMany(at => at.Select(p => PointLoad(p, new Vector3(25, 0, -250) * (1.0 / at.Count)))).ToList();

// --- model and analysis ---
var model = AssembleModel(shells, supports, new[] { LoadPattern(loads, name: "Roof") });
var solved = RunAnalysis(model, AnalysisSettings());

// --- results ---
// Von Mises at the shells' top face, at every integration point.
var stresses = ShellStresses(solved);
double peak = stresses.VonMises.SelectMany(shell => shell[stresses.Layer.IndexOf("Top")]).Max();
Console.WriteLine($"{shells.Count} shells; Von Mises at the top face up to {peak / 1000:F0} MPa");

// --- web page ---
ModelView(solved, results: new[] { "Shell stresses: VonMises" }, deformed: true, deformScale: 50)
    .Save("connection-design.html");
