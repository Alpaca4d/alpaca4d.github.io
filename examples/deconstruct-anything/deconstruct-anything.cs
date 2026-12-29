// Deconstruct Anything: a cantilever, an IPE 300 of S355 4 m long, built in, 10 kN down at its tip, opened
// up piece by piece. Deconstruct (Alpaca4d) gives each member of an object an output; a program reads
// the members as they stand. https://alpaca4d.github.io/examples/deconstruct-anything/
// Units: kN, m and s.

using System;
using System.Linq;
using System.Reflection;

using Alpaca4d;
using Alpaca4d.Generic;
using Alpaca4d.Geometry;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- nodes ---
var root = new Point3(0, 0, 0);
var tip = new Point3(4, 0, 0);

// --- materials, sections and elements ---
var material = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var beam = ForceBeamColumn(new Line3(root, tip), SteelSectionLibrary("IPE300", material));

// --- supports and loads ---
var builtIn = Support(root);
var load = PointLoad(tip, new Vector3(0, 0, -10));

// --- model ---
var model = AssembleModel(new[] { beam }, new[] { builtIn }, new[] { LoadPattern(new ILoad[] { load }) });

// --- results ---
// The beam's section, then the section's material, then every node of the model, as the canvas opens them.
var section = beam.Section;           // .Area, .Izz, .Iyy, .J, .Material
var steel = section.Material;         // .MatName, .E, .G, .Nu, .Rho, .Grade
var nodes = model.Nodes;              // each .Pos, .Id, .Ndf
Console.WriteLine($"A = {section.Area * 1e4:F1} cm², E = {steel.E / 1e6:F0} GPa, {nodes.Count} nodes");

// --- members ---
// What Deconstruct shows of a model, an output each: its members marked [Deconstruct], in their order.
var shown = typeof(Model).GetProperties()
    .Where(member => member.IsDefined(typeof(DeconstructAttribute), true))
    .OrderBy(member => member.GetCustomAttribute<DeconstructAttribute>(true).Order)
    .Select(member => member.Name);
Console.WriteLine($"Deconstruct shows a model's {string.Join(", ", shown)}");

// --- web page ---
ModelView(model).Save("deconstruct-anything.html");
