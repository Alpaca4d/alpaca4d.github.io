// Footbridge Study: a steel footbridge of two Warren trusses side by side, joined by cross beams at every
// node, and a design study of it over its span, depth, panels and chords, 108 designs, recorded for the
// Alpaca4d Explorer. https://alpaca4d.github.io/examples/footbridge-study/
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

// --- parameters ---
// The inputs the study steps through, the first changing fastest; selected is the design the page shows.
var study = ExplorerInputs(new[]
{
    ExplorerList("Span [m]", new object[] { 20.0, 25.0, 30.0, 35.0 }, selected: 2),
    ExplorerList("Depth [m]", new object[] { 1.5, 2.25, 3.0 }, selected: 1),
    ExplorerList("Panels", new object[] { 6, 8, 10 }, selected: 1),
    ExplorerList("Chord", new[] { "HEA160", "HEA200", "HEA240" }, selected: 1),
});

// --- materials and sections ---
// S355: the chords the Chord input, HEA120 diagonals, IPE180 cross beams.
var steel = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var diagonal = SteelSectionLibrary("HEA120", steel);
var crossBeam = SteelSectionLibrary("IPE180", steel);
var across = new Vector3(0, 2.5, 0);   // the deck's width: the second truss is the first moved across it
var trusses = new[] { new Vector3(0, 0, 0), across };

// --- study ---
// Every design built, solved, measured and recorded.
ExplorerRecordOutputs recorded = null;
Model shown = null;
foreach (var design in study.Designs)
{
    double span = design.Number("Span [m]"), depth = design.Number("Depth [m]");
    int panels = (int)design.Number("Panels");
    var chord = SteelSectionLibrary(design.Text("Chord"), steel);

    // --- geometry ---
    // Bottom nodes every panel, top nodes half a panel in, the diagonals zig-zagging between them.
    double panel = span / panels;
    var bottom = Enumerable.Range(0, panels + 1).Select(i => new Point3((double)i / panels * span, 0, 0)).ToList();
    var top = Enumerable.Range(0, panels).Select(i => new Point3(panel / 2 + i * panel, 0, depth)).ToList();
    var zigzag = bottom.Zip(top, (b, t) => new[] { b, t }).SelectMany(pair => pair).Append(bottom[^1]).ToList();

    // --- elements ---
    var bottomChords = trusses.SelectMany(o => bottom.Zip(bottom.Skip(1), (a, b) => ForceBeamColumn(new Line3(a + o, b + o), chord))).ToList();
    var elements = new List<IElement>(bottomChords);
    elements.AddRange(trusses.SelectMany(o => top.Zip(top.Skip(1), (a, b) => ForceBeamColumn(new Line3(a + o, b + o), chord))));
    elements.AddRange(trusses.SelectMany(o => zigzag.Zip(zigzag.Skip(1), (a, b) => ForceBeamColumn(new Line3(a + o, b + o), diagonal))));
    elements.AddRange(bottom.Concat(top).Select(p => ForceBeamColumn(new Line3(p, p + across), crossBeam)));

    // --- supports ---
    // Pinned at x = 0, sliding along the span at the far end.
    var supports = new[]
    {
        Support(bottom[0], rx: false, ry: false, rz: false),
        Support(bottom[0] + across, rx: false, ry: false, rz: false),
        Support(bottom[^1], tx: false, rx: false, ry: false, rz: false),
        Support(bottom[^1] + across, tx: false, rx: false, ry: false, rz: false),
    };

    // --- loads ---
    // Its own weight, and 6.25 kN/m of deck on each bottom chord.
    var loads = LoadPattern(bottomChords.Select(beam => (ILoad)LinearLoad(beam, new Vector3(0, 0, -6.25))).Prepend(GravityLoad()));

    // --- model and analysis ---
    var model = AssembleModel(elements, supports, new[] { loads });
    var solved = RunAnalysis(model);

    // --- results ---
    // What the design is measured by, a column each in the study's data.csv.
    var results = ExplorerOutputs(new Dictionary<string, object>
    {
        ["Mass [t]"] = model.TotalMass.Value / 1000,
        ["Deflection [mm]"] = NodalDisplacements(solved).Displacement.Max(d => d.Length) * 1000,
        ["Utilisation"] = UtilisationSteel(solved).Max.Max(u => u ?? 0),
        ["Frequency [Hz]"] = NaturalVibration(model).Frequencies[0],
    });
    // A row of data.csv, and the model as a .glb beside it. A design the folder holds already is not written again.
    recorded = ExplorerRecord("footbridge-study", design.Inputs, results, model: new object[] { solved });

    // The design the page shows.
    if (span == 30 && depth == 2.25 && panels == 8 && design.Text("Chord") == "HEA200")
        shown = solved;
}

Console.WriteLine($"{recorded.Designs} designs in {recorded.Folder}: drop the folder on https://alpaca4d.github.io/explorer/");

// --- web page ---
ModelView(shown, results: new[] { "Displacement" }, deformed: true, deformScale: 50).Save("footbridge-study.html");
