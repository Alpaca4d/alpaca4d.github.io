// Custom Script: an OpenSees Tcl script of your own, a steel portal frame 6 m wide and 4 m tall under
// 20 kN/m on its beam and 30 kN pushing its top sideways, run as it stands, nothing of Alpaca4d's added.
// https://alpaca4d.github.io/examples/custom-script/
// Units: kN, m and s.

using System;
using System.IO;
using System.Linq;

using Alpaca4d;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- script ---
// OpenSees' own Tcl: two HEB 300 columns built in at their feet, an IPE 400 beam across their tops.
const string script = @"wipe
model BasicBuilder -ndm 2 -ndf 3

# A portal frame 6 m wide and 4 m tall, in kN and m.
node 1 0.0 0.0
node 2 6.0 0.0
node 3 0.0 4.0
node 4 6.0 4.0
fix 1 1 1 1
fix 2 1 1 1

# HEB 300 columns: A 149.1 cm2, I 25 170 cm4. IPE 400 beam: A 84.46 cm2, I 23 130 cm4. Steel, E 210 GPa.
geomTransf PDelta 1
geomTransf Linear 2
element elasticBeamColumn 1 1 3 0.01491 2.1e8 2.517e-4 1
element elasticBeamColumn 2 2 4 0.01491 2.1e8 2.517e-4 1
element elasticBeamColumn 3 3 4 0.008446 2.1e8 2.313e-4 2

# 20 kN/m down on the beam, 30 kN along x at its left end.
timeSeries Linear 1
pattern Plain 1 1 {
    eleLoad -ele 3 -type -beamUniform -20.0
    load 3 30.0 0.0 0.0
}

constraints Plain
numberer RCM
system BandGeneral
test NormDispIncr 1.0e-8 10
algorithm Newton
integrator LoadControl 0.1
analysis Static
analyze 10

# What came out: puts prints to the log of Run Analysis.
reactions
puts ""Sway at the top: [format %.2f [expr 1000.0 * [nodeDisp 3 1]]] mm""
puts ""Base shear: [format %.1f [expr -([nodeReaction 1 1] + [nodeReaction 2 1])]] kN""
puts ""Vertical reactions: [format %.1f [nodeReaction 1 2]] and [format %.1f [nodeReaction 2 2]] kN""
puts ""Moments at the feet: [format %.1f [nodeReaction 1 3]] and [format %.1f [nodeReaction 2 3]] kNm""
wipe";

// --- model ---
// Custom Code with no model wired in: an empty model whose Tcl is the script, a line per item.
var model = new Model { Tcl = script.Replace("\r\n", "\n").Split('\n').ToList() };

// --- analysis ---
// Run Analysis with "Do not use settings": the script has its own analysis, so nothing is added to it.
var run = AnalysisRun.Solve(model, settings: null, new RunFiles(Path.Combine(ResultsFolder, "custom-script")));

// --- results ---
// What the script printed with puts is in OpenSees' log.
Console.WriteLine(run.Log ?? run.Failure);
