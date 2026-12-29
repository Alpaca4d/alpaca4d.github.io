// Column Domain: a 400 x 600 reinforced concrete column's N-My-Mz resistance domain at the ultimate
// limit state, and three combinations of design forces checked against it.
// https://alpaca4d.github.io/examples/column-domain/
// Interaction Domain needs a licence: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Geometry;
using Alpaca4d.Sections;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// The outline meshed 16 x 24 (Shared/Sections): a Patch makes a fibre of each face. y runs along X, z along Y.
var outline = Fibres.Rectangle(-0.2, -0.3, 0.2, 0.3, u: 16, v: 24);

// --- materials ---
// Design values. Concrete01 crushing at its peak, 0.85 x 30 / 1.5 = 17 MPa, is Eurocode 2's
// parabola-rectangle; Steel01 with no hardening, at 500 / 1.15 MPa, is elastic-perfectly plastic.
var concrete = Concrete01("C30/37 design", fco: -17000, fcu: -17000, epsilonCo: -0.002, epsilonCu: -0.0035);
var steel = Steel01("B500 design", fy: 500000 / 1.15, e0: 200e6, b: 0.0);

// --- sections ---
// Six bars, 50 mm in to their centres: φ25 at the corners, φ20 at mid-height.
var corners = new[] { new Point3(-0.15, -0.25, 0), new Point3(0.15, -0.25, 0),
                      new Point3(-0.15, 0.25, 0), new Point3(0.15, 0.25, 0) }
    .Select(p => FiberPoint(p, areaFiber: Fibres.Area(25), material: steel));
var sides = new[] { new Point3(-0.15, 0, 0), new Point3(0.15, 0, 0) }
    .Select(p => FiberPoint(p, areaFiber: Fibres.Area(20), material: steel));

var section = FiberSection(pointFiber: corners.Concat(sides), patch: new[] { Patch(outline, concrete) });

// --- analysis ---
// With its defaults: εud 1 % for the bars, the concrete's own 3.5 ‰.
var domain = InteractionDomain(section);

// --- results ---
// Three combinations [kN, kN m], each one's moments scaled at its own N until they reach the boundary.
var check = DomainCheck(domain.Domain, n: new[] { -2000.0, -1000, -3000 }, my: new[] { 250.0, 400, 100 },
                        mz: new[] { 80.0, 150, 60 }, method: DomainCheckMethod.ConstantAxial);

Console.WriteLine($"Nc {domain.Nc:F0} kN, Nt {domain.Nt:F0} kN");
Console.WriteLine($"Safety factors: {string.Join("; ", check.SF.Select(sf => $"{sf:F2}"))}");

// --- diagrams ---
// The domain as the canvas draws it, the combinations on each: a mesh in space, a cut along My, and the
// My-Mz contour at each combination's N. Each gives points and lines to draw wherever a program likes.
var solid = Domain3D(domain.Domain, size: 4.0, checks: check.Checks);
var cut = NMDiagram(domain.Domain, angle: 0, size: 4.0, checks: check.Checks);
var contours = MyMzDiagram(domain.Domain, n: new[] { -2000.0, -1000, -3000 }, size: 4.0, checks: check.Checks);

Console.WriteLine($"Domain 3D: {solid.Mesh.Faces.Count} faces; N-M Diagram: {cut.N.Count} points; My-Mz Diagram: {contours.My.Count} contours");

// --- web page ---
// The N-My, N-Mz and My-Mz diagrams with the combinations on them, as a web page.
SectionCharts(new object[] { domain, check }).Save("column-domain.html");
