// Response Spectrum from Sticks: thirty steel tubes, 1 m to 10 m tall, each built in at the ground with a
// 4 t mass on top, shaken along x by the first 12 s of El Centro 1940. The most each top moves, against
// the stick's period, is the earthquake's response spectrum.
// https://alpaca4d.github.io/examples/response-spectrum/
// Units: kN, m and s.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Generic;
using Alpaca4d.Geometry;
using Alpaca4d.Loads;
using static Alpaca4d.Components;

if (args.Length > 0) AlpacaSettings.OpenSeesPath = args[0];

// --- materials and sections ---
// A CHS 219.1x8 of S355.
var steel = (IUniaxialMaterial)MaterialLibraryElastic("S355");
var tube = SteelSectionLibrary("219.1x8", steel);

// --- ground motion ---
// The ground motion: El Centro along x (Shared/ElCentro.cs), the same for every stick.
var (times, accelerations, recordSteps) = ElCentro.First(12.0, 1.0);
var series = PathTimeSeries(times, accelerations);

// --- recorder ---
// Record the displacements alone.
var recorder = MPCORecorder(nodeResults: new[] { "displacement" }, elementResults: new string[0]);

// --- sticks ---
// Each stick a model of its own, so that each is damped at exactly 5% at its own frequency.
var periods = new double[30];
var peaks = new double[30];
var peakSteps = new int[30];
Model tallest = null;
for (int i = 0; i < 30; i++)
{
    // --- geometry ---
    // 1.2 m apart; their heights to the power 1.5 spread evenly, so that their periods are.
    double height = Math.Pow(1.0 + (Math.Pow(10.0, 1.5) - 1.0) * i / 29, 2.0 / 3.0);
    var foot = new Point3(i * 1.2, 0, 0);
    var top = new Point3(i * 1.2, 0, height);

    // --- model ---
    var stick = ForceBeamColumn(new Line3(foot, top), tube);
    var mass = MassPoint(top, new Vector3(4000, 4000, 4000));
    var quake = UniformExcitation(Direction.X, series, name: "El Centro along X");
    var model = AssembleModel(new[] { stick }, new[] { Support(foot) }, new object[] { mass, quake }, recorders: new[] { recorder });

    // --- analysis ---
    // Its period. LAPACK's dense solver: a stick has one free node, too few for ARPACK.
    var modes = NaturalVibration(model, solver: EigenSolver.FullGenLapack);
    periods[i] = modes.Periods[0];

    // Newmark, 0.005 s steps (a quarter of the record's), Rayleigh damping of 5% at the stick's frequency.
    double w = 2 * Math.PI * modes.Frequencies[0], zeta = 0.05;
    var settings = AnalysisSettings(
        damping: Damping(zeta * w, betaKComm: zeta / w),
        system: SystemType.BandGen,
        algorithm: AlgorithmType.Linear,
        integrator: Newmark(),
        analysisType: AnalysisType.Transient,
        analysisSteps: AnalysisStep(4 * recordSteps, dt: 0.005));
    var solved = RunAnalysis(model, settings);

    // --- results ---
    // The most its top, node 2, moves along x, and when.
    foreach (int step in Steps(solved))
    {
        double ux = Math.Abs(NodalDisplacements(solved, step, nodeTag: new[] { 2 }).Displacement[0].X);
        if (ux > peaks[i]) (peaks[i], peakSteps[i]) = (ux, step);
    }
    tallest = solved;
}

// --- results ---
// The spectrum: Sd, the peak, and the pseudo-acceleration PSa = (2π / T)² Sd, in g.
var psa = periods.Zip(peaks, (T, sd) => Math.Pow(2 * Math.PI / T, 2) * sd / 9.81).ToList();
int highest = psa.IndexOf(psa.Max());
Console.WriteLine($"The spectrum peaks at {psa[highest]:F2} g, at a period of {periods[highest]:F2} s");

// --- web page ---
// The tallest stick, where it reaches furthest. The page's slider plays the earthquake.
ModelView(tallest, step: peakSteps[29], results: new[] { "Displacement: Magnitude" }, deformed: true, deformScale: 3)
    .Save("response-spectrum.html");
