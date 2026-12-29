// A Reciprocal Vault of Plywood, Pushed: ninety-odd birch plywood planks, 127 x 18 mm and about a metre
// long, laid over a barrel vault 4 m across and 2 m high in a pinwheel pattern, one bolt at each crossing,
// pressed down by a pushover until it gives way. https://alpaca4d.github.io/examples/reciprocal-vault-pushover/
// More than 50 elements: Alpaca4d reads the licence the plugin was given.
// Units: kN, m and s.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Elements;
using Alpaca4d.Generic;
using Alpaca4d.Loads;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- geometry ---
// From Shared/Dynamics/ReciprocalVault.cs: 4.8 m long, cells of 0.8 m, the planks fanned 0.18 m
// round each node, every crossing one plank deep; the push, the planks' weight shared out node by node, down.
var vault = ReciprocalVault.Of(length: 4.8, span: 4, rise: 2, cell: 0.8, fan: 0.18, thicknessMm: 18, widthMm: 127,
                               density: 680, direction: Direction.Z);

// --- materials and sections ---
// Plywood, roughly, as Steel01: 9 000 MPa, yielding at 25 MPa either way, hardening b = 0.01 (with b = 0 a
// force-based beam has nothing to invert). 6 x 8 fibres over the plank's width and thickness
// (Shared/Dynamics/FibreGrid.cs), and the GJ of a flat plank, G b t³ / 3 (1 - 0.63 t / b), G 600 MPa.
var plywood = Steel01("Birch plywood", fy: 25000, e0: 9.0e6, b: 0.01);
double gj = 600000.0 * 0.127 * Math.Pow(0.018, 3) / 3 * (1 - 0.63 * 18 / 127);
var plank = FiberSection(patch: new[] { Patch(FibreGrid.Of(0.127, 0.018, 6, 8), plywood) }, gj: gj);

// --- elements ---
// A ForceBeamColumn a piece of plank, Corotational, its local z out of the plank's face.
var planks = vault.Planks.Select((line, k) => ForceBeamColumn(line, plank,
    geometricTransformation: new GeomTransf(GeomTransfType.Corotational, line, vault.ZAxes[k]), zAxis: vault.ZAxes[k])).ToList();

// --- bolts ---
// A Spring Link a bolt: stiff along it (1), softer across it (2, 3: EN 1995's K_u for an 8 mm bolt), the
// planks turning against each other stiffly (5, 6), and free to turn about the bolt (4, left out).
var springs = new[]
{
    UniaxialElastic("Along the bolt", e: 1.0e5, eNeg: 1.0e5),
    UniaxialElastic("Across the bolt, y", e: 4000, eNeg: 4000),
    UniaxialElastic("Across the bolt, z", e: 4000, eNeg: 4000),
    UniaxialElastic("Plank on plank, about y", e: 20, eNeg: 20),
    UniaxialElastic("Plank on plank, about z", e: 20, eNeg: 20),
};
var bolts = SpringLink(vault.Bolts, springs, direction: new[] { 1, 2, 3, 5, 6 });

// --- supports ---
// The feet pinned.
var feet = vault.Feet.Select(p => Support(p, rx: false, ry: false, rz: false)).ToList();

// --- loads ---
// Its own weight, ramped up and held: Steel01 weighs 7 850 kg/m³, so the factor makes it plywood's 680.
var weight = LoadPattern(new[] { GravityLoad(680.0 / 7850) }, timeSeries: LinearTimeSeries());
// The push: its weight again, a share at every node.
var push = vault.LoadPoints.Zip(vault.Loads, (p, f) => PointLoad(p, f)).ToList();

// --- model ---
// The bolts are 18 mm long: a tolerance well under that.
var model = AssembleModel(planks.Concat<IElement>(bolts), feet, new[] { weight }, tolerance: 0.002);

// --- analysis ---
// The crown pressed down 600 mm, in 200 steps.
var pushed = PushoverAnalysis(model, vault.Control, Direction.Z, target: -0.6, steps: 200, lateralLoads: push);

// --- results ---
var curve = pushed.Pushover;   // .Displacement, .BaseShear, .LoadFactor, .Step
Console.WriteLine($"It carries its own weight and {curve.LoadFactor.Max():F2} times as much again; {pushed.Hinges.Count} hinges");

// --- web page ---
// The vault at the end of the push, its displacements as large as they are.
ModelView(pushed, step: curve.Step[^1], deformed: true).Save("reciprocal-vault-pushover.html");
