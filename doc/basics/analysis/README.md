# 📉 Analysis

An analysis in Alpaca4d is assembled the same way OpenSees assembles one: from a handful of
objects, each answering one question. [Analysis Settings](analysis-settings.md) collects
them, and [Run Analysis](run-analysis.md) launches OpenSees.

```
Damping ─────────┐
Test ────────────┼──► Analysis Settings ──┐
Integrator ──────┤                        ├──► Run Analysis ──► AlpacaModel (with results)
Analysis Step ───┘                        │
                        AlpacaModel ──────┘
```

[Natural Vibration](natural-vibration.md) and [Linear Buckling](linear-buckling.md) are the
exceptions: they need no settings at all, because they are eigenvalue problems, with nothing to
converge.

## Components in this tab

The tab holds four groups, left to right: the analyses that put the loads on step by step, the
eigenvalue analyses, what is worked out from the modes, and the settings of Run Analysis.

| Group | Component | Nickname | Answers |
| --- | --- | --- | --- |
| Step by step | [Run Analysis](run-analysis.md) | `Run Analysis` | Runs it, static or transient, with the settings below. |
| Modes | [Linear Buckling](linear-buckling.md) | `Linear Buckling` | The load factors the model buckles at, and its buckled shapes. |
| | [Pushover](pushover.md) | `Pushover` | Pushes the model sideways until it gives way: the capacity curve. |
| From the modes | [Natural Vibration](natural-vibration.md) | `Natural Vibration` | Modes, periods and frequencies. |
| | [Footfall Analysis](footfall.md) | `Footfall` | How much a floor or a stair shakes under a person walking, after SCI P354. |
| Settings | [Analysis Settings](analysis-settings.md) | `Analysis Settings` | The whole recipe — handler, numberer, system, algorithm, type. |
| | [Analysis Step](analysis-step.md) | `Analysis Step` | How many steps, and how long each one is. |
| | [Integrator](integrator.md) | `Integrator` | How the step advances: `LoadControl`, `Newmark`, `CentralDifference`. |
| | [Test](test.md) | `Test` | When an iteration has converged. |
| Damping | [Damping](damping.md) | `Damping` | Rayleigh damping coefficients. |

### [Analysis Settings](analysis-settings.md)

Collects everything OpenSees needs in order to solve — constraint handler, numberer, system of
equations, convergence test, solution algorithm, integrator and stepping — into the one object
[Run Analysis](run-analysis.md) takes.

Every input has a default, so an unconnected component already describes a valid linear static
analysis. For a dynamic one set **AnalysisType** to `Transient`, and give it a `Newmark` or
`CentralDifference` [Integrator](integrator.md), an [Analysis Step](analysis-step.md) with
**Dt**, and a [Damping](damping.md).

### [Integrator](integrator.md)

How the analysis advances from one step to the next.

`LoadControl` scales the loads by a load factor and is the static integrator; `Newmark` and
`CentralDifference` step forward in time and are the transient ones.

### [Test](test.md)

When an iteration inside a step has converged, and how many iterations to allow before the step
is declared failed.

`NormDispIncr` measures how much the model still moves, `NormUnbalance` how far it is from
equilibrium, and `EnergyIncr` the product of the two. The `Relative` units compare against the
first iteration instead of an absolute tolerance, and `FixedNumIter` simply iterates a set
number of times.

### [Analysis Step](analysis-step.md)

How many increments the analysis solves, and how long each one lasts.

**NumIncr** is also how many steps the recorder writes, so it sets how many steps the
[Results](../results/README.md) components can read back. A transient analysis needs **Dt** as
well; **DtMin**, **DtMax** and **Jd** let OpenSees shrink the step when a step will not
converge.

### [Damping](damping.md)

Rayleigh damping for every element and node of the model, as a combination of the mass and
stiffness matrices:

```
D = alphaM*M + betaKcurr*Kcurrent + betaKinit*Kinit + betaKcomm*KlastCommit
```

For a damping ratio at a known circular frequency `omega`, taken from a
[Natural Vibration](natural-vibration.md) analysis, stiffness-proportional damping is
`betaKcomm = 2*ratio/omega` — so 5% at `omega` gives `0.1/omega`. Only a transient analysis
uses damping.

### [Run Analysis](run-analysis.md)

Writes the assembled model out as an OpenSees script, solves it, and returns the model with its
results attached.

Results are recorded to an MPCO file in the `AlpacaResults` folder beside the Grasshopper
document, and read back by
the [Results](../results/README.md) components. An [MPCO Recorder](../mpco-recorder.md)
chooses what the file holds. When a run fails the **AlpacaModel** output
comes out empty — read the **log** output to find out why.

### [Natural Vibration](natural-vibration.md)

Solves the eigenvalue problem of the model and returns its modes, eigenvalues, periods and
frequencies.

It needs no [Analysis Settings](analysis-settings.md) — an eigenvalue problem has nothing to
converge. Connect the **assembled** model, or an analysed one for the modes of the model it was
analysed from — Section Optimiser's last design, say — then feed the solved model to
[Nodal Displacements](../results/nodal-displacements.md) to read a mode shape. The
participating masses are in its [Modal Report](natural-vibration.md#modal-report) menu.

### [Linear Buckling](linear-buckling.md)

Finds the load factors at which the model buckles under its loads, lowest first, and the shapes
it buckles into. The first is the critical load factor $$\alpha_{cr}$$, which EN 1993-1-1 compares with 10
to decide whether a frame needs a second-order analysis.

Like Natural Vibration it needs no [Analysis Settings](analysis-settings.md). Connect the
**assembled** model, or an analysed one, as for Natural Vibration, and feed the buckled model to
[Model View](../visualisation/model-view.md) to see a mode. Split the beams with **Divisions** when a member can buckle on its own, between
its ends.

### [Pushover](pushover.md)

Pushes the model sideways until it gives way: its own loads held, a lateral load pattern scaled
until a control point has moved **Target**. Out comes the capacity curve, base shear against that
displacement, and a model with every step recorded. It needs no Analysis Settings. For the beams
to yield, give them a [Fiber Section](../moment-curvature/fiber-section.md). Example:
[Irregular Building Pushover](https://alpaca4d.github.io/examples/irregular-building-pushover/),
[Reciprocal Vault Pushover](https://alpaca4d.github.io/examples/reciprocal-vault-pushover/).

### [Footfall](footfall.md)

How much a floor or a stair shakes when someone walks on it, after SCI P354: a response factor $$R$$ at
every node, the steady-state and transient responses of a walker at that node, worked out from the
modes of [Natural Vibration](natural-vibration.md). Walking on floors uses P354 Table 3.1, stairs
Table 3.2. Examples:
[Footfall on a Double Landing Stair](https://alpaca4d.github.io/examples/footfall-stair/),
[Footfall on a Helical Stair of Shells](https://alpaca4d.github.io/examples/footfall-helical-stair/) and
[Footfall on a Long Straight Stair](https://alpaca4d.github.io/examples/footfall-straight-stair/).

## What Alpaca4d can analyse

| Analysis | How to set it up |
| --- | --- |
| **Linear static** | Analysis Type `Static`, Integrator `LoadControl`, Algorithm `Linear`. |
| **Non-linear static** | Analysis Type `Static`, Integrator `LoadControl`, Algorithm `Newton`, `ModifiedNewton` or `KrylovNewton`, several steps, and a [Linear](../time-history/linear.md) time series to ramp the load. |
| **Pushover** | [Pushover Analysis](pushover.md) — no settings needed; fibre sections on the beams. |
| **Eigenvalue / modal** | [Natural Vibration](natural-vibration.md) — no settings needed. |
| **Linear buckling** | [Linear Buckling](linear-buckling.md) — no settings needed. |
| **Footfall vibration** | [Footfall Analysis](footfall.md) on the modes of [Natural Vibration](natural-vibration.md). |
| **Linear or non-linear transient** | Analysis Type `Transient`, Integrator `Newmark` or `CentralDifference`, plus [Damping](damping.md) and a [Path](../time-history/path.md) time series. Example: [Silo: a Dust Explosion and a Tractor's Impact](https://alpaca4d.github.io/examples/silo-explosion-impact/). |
| **Seismic time history** | As transient, with a [UniformExcitation](../loads/load-pattern.md) pattern. |

## A first static analysis

The smallest set-up that works:

1. **Integrator** → unit `LoadControl`, defaults are fine.
2. **Test** → unit `NormDispIncr`, defaults are fine.
3. **Analysis Step** → `NumIncr = 1` for a linear run.
4. **Analysis Settings** → plug in the Test, the Integrator and the Analysis Step; leave
   Analysis Type at `Static`.
5. **Run Analysis** → the model and the settings.

Then read the [Results](../results/README.md).
