// HEA Section: a HEA 300 of S355 in fibres, two flanges and a web, bent about its strong axis in three
// steel laws, Steel02, Steel01 and a Hysteretic backbone, and about its weak axis in Steel02; and the
// resistance domain of each. https://alpaca4d.github.io/examples/hea-section/
// Moment Curvature needs a licence: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Collections.Generic;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// A HEA 300, the root radii left out, as three meshed rectangles (Shared/Sections): a Patch makes a
// fibre of each face.
var parts = Fibres.IParts(h: 0.290, b: 0.300, tw: 0.0085, tf: 0.014);

// --- materials ---
// S355: Steel02 and Steel01 hardening at 1 % of E, and a Hysteretic backbone rising to 1.08 fy at 2 %
// and 1.15 fy at 8 %.
const double fy = 355000, es = 210e6;
var steel02 = Steel02("Steel02", fy: fy, e0: es, b: 0.01);
var steel01 = Steel01("Steel01", fy: fy, e0: es, b: 0.01);
var hysteretic = Hysteretic("Hysteretic", e1p: fy / es, s1p: fy, e2p: 0.02, s2p: 1.08 * fy, e3p: 0.08, s3p: 1.15 * fy);

// --- sections to compare ---
// Direction 0 bends it about its strong axis, 90 about its weak one.
var rows = new (IMaterial Steel, double Direction)[] { (steel02, 0), (steel01, 0), (hysteretic, 0), (steel02, 90) };

// --- analysis ---
var results = new List<object>();
foreach (var (steel, direction) in rows)
{
    var section = FiberSection(patch: parts.Select(part => Patch(part, steel)));

    // No axial force; a fibre's steel held to 5 %, here and in the domain.
    var bent = MomentCurvature(section, axial: 0, direction: direction, numIncr: 200, epsilonUd: 0.05);
    var domain = InteractionDomain(section, epsilonUd: 0.05);

    Console.WriteLine($"{steel.MatName} at {direction}°: yield {bent.YieldMoment:F0}, ultimate {bent.UltimateMoment:F0} kNm");
    results.Add(bent);
    results.Add(domain);
}

// --- web page ---
// Each curve, and the N-My, N-Mz and My-Mz diagrams of each domain, as charts on a web page.
SectionCharts(results).Save("hea-section.html");
