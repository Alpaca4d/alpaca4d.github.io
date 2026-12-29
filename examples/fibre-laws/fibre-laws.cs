// Fibre Laws: one 300 x 500 reinforced concrete section six times over, each time with another law for
// its concrete or its bars, bent under 1000 kN of compression until it fails, and the domain of each.
// https://alpaca4d.github.io/examples/fibre-laws/
// Moment Curvature needs a licence: Alpaca4d reads the licence the plugin was given.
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
// The outline meshed 12 x 20 (Shared/Sections): a Patch makes a fibre of each face. y runs along X, z along Y.
var outline = Fibres.Rectangle(-0.15, -0.25, 0.15, 0.25, u: 12, v: 20);

// --- materials ---
// C30/37 at its mean strength, 38 MPa: a parabola to 2 ‰, crushing at 3.5 ‰, falling to 80 % of it.
// Concrete02 and Concrete04 also carry 3 MPa of tension.
const double fc = 38000;
var concrete01 = Concrete01("Concrete01", fco: -fc, fcu: -0.8 * fc, epsilonCo: -0.002, epsilonCu: -0.0035);
var concrete02 = Concrete02("Concrete02", fpc: -fc, epsC0: -0.002, fpcu: -0.8 * fc, epsU: -0.0035,
                            lambda: 0.2, ft: 3000, ets: 2e6);
var concrete04 = Concrete04("Concrete04", fc: -fc, epsC: -0.002, epsCu: -0.0035, ec: 2 * fc / 0.002,
                            fct: 3000, et: 0.0001);

// B500 bars: Steel01 and Steel02 hardening at 1 % of E, ElasticPP not at all, and a Hysteretic
// backbone rising to 1.08 fy at 2 % and 1.15 fy at 8 %.
const double fy = 500000, es = 200e6;
var steel01 = Steel01("Steel01", fy: fy, e0: es, b: 0.01);
var steel02 = Steel02("Steel02", fy: fy, e0: es, b: 0.01);
var elasticPP = ElasticPP("ElasticPP", e: es, epsyP: fy / es);
var hysteretic = Hysteretic("Hysteretic", e1p: fy / es, s1p: fy, e2p: 0.02, s2p: 1.08 * fy, e3p: 0.08, s3p: 1.15 * fy);

// --- sections to compare ---
var laws = new (IMaterial Concrete, IMaterial Steel)[]
{
    (concrete01, steel01), (concrete02, steel01), (concrete04, steel01),
    (concrete01, steel02), (concrete01, elasticPP), (concrete01, hysteretic),
};

// The bars at (y, z), their diameters in mm: 3 φ20 along the bottom, 2 φ16 along the top.
var barsAt = new (double Y, double Z, double D)[]
{
    (-0.1, -0.2, 20), (0, -0.2, 20), (0.1, -0.2, 20), (-0.1, 0.2, 16), (0.1, 0.2, 16),
};

// --- analysis ---
var results = new List<object>();
foreach (var (concrete, steel) in laws)
{
    var bars = barsAt.Select(b => FiberPoint(new Point3(b.Y, b.Z, 0), areaFiber: Fibres.Area(b.D), material: steel));
    var section = FiberSection(pointFiber: bars, patch: new[] { Patch(outline, concrete) });

    // Direction 180 puts the three bars in tension; the steel is held to 5 %, here and in the domain.
    var bent = MomentCurvature(section, axial: -1000, direction: 180, numIncr: 200, epsilonUd: 0.05);
    var domain = InteractionDomain(section, epsilonUd: 0.05);

    Console.WriteLine($"{concrete.MatName} + {steel.MatName}: Mu {bent.UltimateMoment:F0} kNm, Nt {domain.Nt:F0} kN");
    results.Add(bent);
    results.Add(domain);
}

// --- web page ---
// Each curve, and the N-My, N-Mz and My-Mz diagrams of each domain, as charts on a web page.
SectionCharts(results).Save("fibre-laws.html");
