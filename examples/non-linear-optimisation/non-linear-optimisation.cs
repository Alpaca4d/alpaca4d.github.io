// Non-Linear Optimisation: an objective function of the program's own, minimised or maximised within bounds
// from a start, with constraints and without. The page's eight cases, each with a known answer.
// https://alpaca4d.github.io/examples/non-linear-optimisation/
// Non-Linear Optimisation needs a licence: Alpaca4d reads the licence the plugin was given.

using System;
using System.Linq;

using Alpaca4d;
using Alpaca4d.Optimisation;
using static Alpaca4d.Components;

// --- 1. Rosenbrock, BOBYQA ---
// A local algorithm down the banana valley from (-1.2, 1). Its lowest point is 0 at (1, 1).
var rosenbrock = NonLinearOptimisation(
    v => Math.Pow(1 - v[0], 2) + 100 * Math.Pow(v[1] - v[0] * v[0], 2),
    lower: new[] { -2.0, -2.0 }, upper: new[] { 2.0, 2.0 }, start: new[] { -1.2, 1.0 },
    algorithm: OptimisationAlgorithm.Bobyqa, maxEvaluations: 1000);
Console.WriteLine($"1. Rosenbrock: {rosenbrock.Objective:F4} at ({rosenbrock.Best[0]:F4}, {rosenbrock.Best[1]:F4}); expect 0 at (1, 1)");

// --- 2. Branin, DIRECT-L ---
// A global algorithm over three valleys of the same depth: 0.3979 at (-π, 12.275), (π, 2.275) or (3π, 2.475).
var branin = NonLinearOptimisation(
    v => Math.Pow(v[1] - 5.1 / (4 * Math.PI * Math.PI) * v[0] * v[0] + 5 / Math.PI * v[0] - 6, 2)
         + 10 * (1 - 1 / (8 * Math.PI)) * Math.Cos(v[0]) + 10,
    lower: new[] { -5.0, 0.0 }, upper: new[] { 10.0, 15.0 }, start: new[] { 2.5, 7.5 },
    algorithm: OptimisationAlgorithm.DirectL, maxEvaluations: 500);
Console.WriteLine($"2. Branin: {branin.Objective:F4} at ({branin.Best[0]:F3}, {branin.Best[1]:F3}); expect 0.3979 at one of three points");

// --- 3. A hill, Nelder-Mead, maximised ---
// Its top is 5 at (2, -1).
var hill = NonLinearOptimisation(
    v => 5 - Math.Pow(v[0] - 2, 2) - 2 * Math.Pow(v[1] + 1, 2),
    lower: new[] { -5.0, -5.0 }, upper: new[] { 5.0, 5.0 }, start: new[] { -3.0, 4.0 },
    algorithm: OptimisationAlgorithm.NelderMead, maximise: true, maxEvaluations: 500);
Console.WriteLine($"3. A hill: {hill.Objective:F4} at ({hill.Best[0]:F4}, {hill.Best[1]:F4}); expect 5 at (2, -1)");

// --- 4. NLopt's tutorial, COBYLA, two constraints ---
// The lowest sqrt(y) with y above two cubics. Each constraint is a value that must not be above 0.
// The answer is sqrt(8/27) at (1/3, 8/27).
var tutorial = NonLinearOptimisation(
    v => Math.Sqrt(v[1]),
    lower: new[] { -1.0, 0.001 }, upper: new[] { 2.0, 8.0 }, start: new[] { 1.234, 5.678 },
    constraints: v => new[] { Math.Pow(2 * v[0], 3) - v[1], Math.Pow(1 - v[0], 3) - v[1] },
    algorithm: OptimisationAlgorithm.Cobyla, maxEvaluations: 500);
Console.WriteLine($"4. NLopt's tutorial: {tutorial.Objective:F4} at ({tutorial.Best[0]:F4}, {tutorial.Best[1]:F4}); expect 0.5443 at (0.3333, 0.2963)");

// --- 5. Outside the unit circle, ISRES, one constraint ---
// The lowest x + y with 1 - x² - y² not above 0. On the circle itself that is -1.414; outside it, within
// these bounds, it is -4 in the corner (-2, -2).
var circle = NonLinearOptimisation(
    v => v[0] + v[1],
    lower: new[] { -2.0, -2.0 }, upper: new[] { 2.0, 2.0 }, start: new[] { 1.5, 1.5 },
    constraints: v => new[] { 1 - v[0] * v[0] - v[1] * v[1] },
    algorithm: OptimisationAlgorithm.Isres, maxEvaluations: 3000, seed: 1);
Console.WriteLine($"5. Outside the circle: {circle.Objective:F3} at ({circle.Best[0]:F3}, {circle.Best[1]:F3}); expect -4 at (-2, -2)");

// --- 6. Rastrigin, CRS2-LM ---
// A valley at every whole number, the lowest 0 at (0, 0).
var rastrigin = NonLinearOptimisation(
    v => v.Sum(x => 10 + x * x - 10 * Math.Cos(2 * Math.PI * x)),
    lower: new[] { -5.12, -5.12 }, upper: new[] { 5.12, 5.12 }, start: new[] { 3.3, -2.7 },
    algorithm: OptimisationAlgorithm.Crs2Lm, maxEvaluations: 1500, seed: 1);
Console.WriteLine($"6. Rastrigin: {rastrigin.Objective:F4} at ({rastrigin.Best[0]:F4}, {rastrigin.Best[1]:F4}); expect 0 at (0, 0)");

// --- 7. Twelve variables, Sbplx ---
// On the canvas a gene pool. The sum of (x - 0.3)² over the twelve is 0 with each at 0.3.
var genes = NonLinearOptimisation(
    v => v.Sum(x => Math.Pow(x - 0.3, 2)),
    lower: Enumerable.Repeat(0.0, 12), upper: Enumerable.Repeat(1.0, 12), start: Enumerable.Repeat(0.5, 12),
    algorithm: OptimisationAlgorithm.Sbplx, maxEvaluations: 3000);
Console.WriteLine($"7. Twelve variables: {genes.Objective:F4}, from {genes.Best.Min():F4} to {genes.Best.Max():F4}; expect 0, each at 0.3");

// --- 8. A set-up to refuse ---
// DIRECT-L takes no constraints, and says so. The page's other two set-ups, a slider of whole numbers and an
// objective of twelve values, are the canvas's own: here a variable is any number and an objective gives one.
try
{
    NonLinearOptimisation(v => Math.Pow(v[0] - 3.4, 2),
        lower: new[] { 0.0 }, upper: new[] { 10.0 }, start: new[] { 8.0 },
        constraints: v => new[] { v[0] - 5 },
        algorithm: OptimisationAlgorithm.DirectL, maxEvaluations: 200);
}
catch (AlpacaException refused)
{
    Console.WriteLine($"8. DIRECT-L with a constraint is refused: {refused.Message}");
}
