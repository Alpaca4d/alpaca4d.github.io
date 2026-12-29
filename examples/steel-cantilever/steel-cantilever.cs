// Steel Cantilever: a 4 m HEA 200 of S355, built in, under its own weight and 15 kN at its tip,
// checked to EN 1993-1-1. https://alpaca4d.github.io/examples/steel-cantilever/
// Units: kN, m and s.

using System;

using Alpaca4d;
using Alpaca4d.Generic;
using Alpaca4d.Geometry;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- parameters ---
const double length = 4.0;    // m
const double load = 15.0;     // kN, down at the tip

// --- nodes ---
var root = new Point3(0, 0, 0);
var tip = new Point3(length, 0, 0);

// --- sections and elements ---
// A grade from the Material Library tells Utilisation the beam is steel, and its fy.
var s355 = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var hea200 = SteelSectionLibrary("HEA200", s355);
var beam = ForceBeamColumn(new Line3(root, tip), hea200);

// --- supports and loads ---
var builtIn = Support(root);
var loads = LoadPattern(new ILoad[] { PointLoad(tip, new Vector3(0, 0, -load)), GravityLoad() });

// --- model and analysis ---
var model = AssembleModel(new[] { beam }, new[] { builtIn }, new[] { loads });
var solved = RunAnalysis(model, AnalysisSettings());

// --- results ---
// The buckling lengths of a cantilever: twice its length. Left out, Utilisation works them out.
var lengths = new[] { 2 * length };
var check = UtilisationSteel(solved, lengthY: lengths, report: true, lengthZ: lengths, lengthLT: lengths);

Console.WriteLine(check.Report[0]);

// --- web page ---
ModelView(solved).Save("steel-cantilever.html");
