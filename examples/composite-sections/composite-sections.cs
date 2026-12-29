// Composite Sections: fibres of different materials in one section, in full interaction: a HEA 240 under
// a concrete slab, a HEA 200 encased in concrete, and a reinforced concrete beam with a carbon fibre
// laminate along its bottom and its top, beside the same beam without it, each bent until it fails.
// https://alpaca4d.github.io/examples/composite-sections/
// Moment Curvature needs a licence: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Collections.Generic;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Geometry;
using Alpaca4d.Sections;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- materials ---
// C30/37 at its mean strength, 38 MPa, in Concrete02 and Concrete04; S355 sections in Steel02; B500 bars;
// and a carbon fibre laminate, Elastic, 160 GPa, rupturing at 1.7 %.
const double fc = 38000, fy = 500000;
var concrete = Concrete02("Concrete02", fpc: -fc, epsC0: -0.002, fpcu: -0.8 * fc, epsU: -0.0035,
                          lambda: 0.2, ft: 3000, ets: 2e6);
var encasing = Concrete04("Concrete04", fc: -fc, epsC: -0.002, epsCu: -0.0035, ec: 2 * fc / 0.002,
                          fct: 3000, et: 0.0001);
var steel = Steel02("Steel02", fy: 355000, e0: 210e6, b: 0.01);
var rebar = ReinforcingSteel("B500", fy: fy, fu: 1.08 * fy, es: 200e6);
var cfrp = Elastic("CFRP laminate", e: 160e6, ruptureTension: 0.017);

// --- sections ---
// The geometry is in Shared/Sections, y along X and z along Y: a Patch makes a fibre of each face.
// A HEA 240 under a 1200 x 120 slab with 8 φ12 bars in it.
var compositeBeam = FiberSection(
    pointFiber: Enumerable.Range(0, 8)
        .Select(i => FiberPoint(new Point3(-0.55 + i * 1.1 / 7, 0.155, 0), areaFiber: Fibres.Area(12), material: rebar)),
    patch: Fibres.IParts(h: 0.230, b: 0.240, tw: 0.0075, tf: 0.012).Select(part => Patch(part, steel))
        .Append(Patch(Fibres.Rectangle(-0.6, 0.115, 0.6, 0.235, u: 30, v: 6), concrete)));

// A HEA 200 in a 400 x 400 column, concrete between its flanges and all round, 4 φ20 bars in the corners.
var corners = new[] { new Point3(-0.16, -0.16, 0), new Point3(0.16, -0.16, 0),
                      new Point3(-0.16, 0.16, 0), new Point3(0.16, 0.16, 0) };
var encasedColumn = FiberSection(
    pointFiber: corners.Select(p => FiberPoint(p, areaFiber: Fibres.Area(20), material: rebar)),
    patch: Fibres.IParts(h: 0.190, b: 0.200, tw: 0.0065, tf: 0.010).Select(part => Patch(part, steel))
        .Concat(Fibres.Encasing(h: 0.190, b: 0.200, tw: 0.0065, tf: 0.010, side: 0.4)
            .Select(part => Patch(part, encasing))));

// A 300 x 500 beam, 3 φ20 along the bottom and 2 φ16 along the top; then the same with the laminate,
// 3 mm thick, along its bottom and its top.
var barsAt = new (double Y, double Z, double D)[]
{
    (-0.1, -0.2, 20), (0, -0.2, 20), (0.1, -0.2, 20), (-0.1, 0.2, 16), (0.1, 0.2, 16),
};
var beamBars = barsAt
    .Select(b => FiberPoint(new Point3(b.Y, b.Z, 0), areaFiber: Fibres.Area(b.D), material: rebar)).ToList();
var beamPatch = Patch(Fibres.Rectangle(-0.15, -0.25, 0.15, 0.25, u: 12, v: 20), concrete);
var beam = FiberSection(pointFiber: beamBars, patch: new[] { beamPatch });
var laminatedBeam = FiberSection(pointFiber: beamBars, patch: new[]
{
    beamPatch,
    Patch(Fibres.Rectangle(-0.15, -0.253, 0.15, -0.25, u: 12, v: 1), cfrp),
    Patch(Fibres.Rectangle(-0.15, 0.25, 0.15, 0.253, u: 12, v: 1), cfrp),
});

// --- axial force and direction ---
// The column under 1500 kN of compression; the beams with no axial force, Direction 180 putting the slab
// and the beams' tops in compression. Every steel is held to 5 %.
var sections = new (string Name, FiberSection Section, double Axial, double Direction)[]
{
    ("Composite beam", compositeBeam, 0, 180), ("Encased column", encasedColumn, -1500, 0),
    ("RC beam with CFRP", laminatedBeam, 0, 180), ("RC beam", beam, 0, 180),
};

// --- analysis ---
var results = new List<object>();
foreach (var (name, section, axial, direction) in sections)
{
    var bent = MomentCurvature(section, axial: axial, direction: direction, numIncr: 200, epsilonUd: 0.05);
    var domain = InteractionDomain(section, epsilonUd: 0.05);

    Console.WriteLine($"{name}: ultimate {bent.UltimateMoment:F0} kNm, ductility {bent.Ductility:F2}");
    results.Add(bent);
    results.Add(domain);
}

// --- web page ---
// Each curve, and the N-My, N-Mz and My-Mz diagrams of each domain, as charts on a web page.
SectionCharts(results).Save("composite-sections.html");
