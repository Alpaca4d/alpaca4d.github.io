# Natural Vibration

Solves the eigenvalue problem and returns the **modes, periods and frequencies** of the
structure. It is the first analysis worth running on any new model: the first period tells
you immediately whether the stiffness and the mass are roughly right.

## 🔧 Grasshopper component

`Natural Vibration Analysis (Alpaca4d)` — **Alpaca4d ▸ 07_Analysis**

<figure><img src="../../.gitbook/assets/components/natural-vibration-analysis.png" alt="Natural Vibration component" width="528"><figcaption></figcaption></figure>

<figure><img src="../../.gitbook/assets/components/natural-vibration-analysis-open.png" alt="Natural Vibration component with every menu open" width="528"><figcaption><p>With every menu open</p></figcaption></figure>

No [Analysis Settings](analysis-settings.md) are needed — an eigenvalue problem has nothing
to converge.

### Inputs

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| AlpacaModel | `AlpacaModel` | Model | — | The assembled model, from [Assemble](../assemble.md), or an analysed one, from [Run Analysis](run-analysis.md), Section Optimiser or [Linear Buckling](linear-buckling.md), solved as it was assembled and unloaded: what the analysis found does not change the modes. See [After an analysis](#after-an-analysis). |
| Vibration Modes | `Vibration Modes` | Integer | `1` | How many modes to extract. |
| Solver | `Solver` | Text | `-genBandArpack` | Eigen solver: `-genBandArpack` or `-fullGenLapack`. Attach a **Value List** for the options. |

### Outputs

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| AlpacaModel | `AlpacaModel` | Model | The model with mode shapes attached, each scaled so that its largest translation is 1. Feed it to [Model View](../visualisation/model-view.md) or [Nodal Displacements](../results/nodal-displacements.md) — the **Step** input then selects the mode, 0 the first. |
| Eigenvalues | `Eigenvalues` | Number (list) | $$\lambda_n = \omega_n^2$$, one per mode. |
| Period | `Period` | Number (list) | $$T_n$$, in `s`. |
| Frequencies | `Frequencies` | Number (list) | $$f_n = \sqrt{\lambda_n}/2\pi$$, in `Hz`. |
| log | `log` | Text | The OpenSees console output. |

{% hint style="info" %}
**A mode has no size of its own.** OpenSees scales each mode to a modal mass of one,
$$\varphi^\mathsf{T} M \varphi = 1$$, so the heavier the model, the smaller the mode: a building of a few thousand tonnes
moved a few centimetres and needed a deformation scale in the hundreds. Alpaca4d reads each mode
with its largest translation 1, as [Linear Buckling](linear-buckling.md) does its buckling modes,
and [Model View](../visualisation/model-view.md) draws it at **Deformation scale** 1 with its
largest movement 8 % of the model's diagonal, whatever the model's size or mass. The slider
runs from −2 to 2 there, so **Animate** swings the mode through its rest and out the other side.
{% endhint %}

### After an analysis

An analysed model can be connected too. Its modes are those of the model it was analysed from:
the analysis it went through keeps that model, and Natural Vibration solves it instead of the
analysed one, whose script ends in `wipe`.

- **From Section Optimiser**, they are the modes of its last design. There is no need to put beams
  on its **Section** output and assemble them again.
- **From Linear Buckling**, the beams are whole again, as they were assembled, whatever
  **Divisions** split them into.
- **From Run Analysis**, they are the modes of the model unloaded. The displacements and forces
  the analysis found do not change them: there is no stiffening or softening under load.

### Modal Report

The modal properties OpenSees writes after the eigenvalue run — masses, centre of mass,
participation factors and participation mass ratios — are outputs too, in the **Modal Report**
menu under the component. The menu starts folded; click it to show them. A wire from one of
them keeps working with the menu folded.

Each output is one section of the report, as lines of text: plug it into a Panel to read it.

| Name | Description |
| --- | --- |
| EigenValueAnalysis | Eigenvalue, frequency, period per mode. |
| TotalMassOfStructure | Total mass, all six directions. |
| TotalFreeMass | Mass on unrestrained DOFs — the mass that can actually participate. |
| CenterOfMass | Coordinates of the centre of mass. |
| ModalParticipationFactors | Participation factor per mode and direction. |
| ModalParticipationMasses | Participating mass per mode and direction. |
| ModalParticipationMasses_Cumulative | Running total down the modes. |
| ModalParticipationMassesRatio(%) | Participating mass as a percentage of the total. |
| ModalParticipationMassesRatio(%)_Cumulative | Running total of the percentages. Most codes ask for **90 %** of the mass in each direction: read it here, and raise **Vibration Modes** until you get there. |

**TotalMassOfStructure** is also the quickest check of the model's mass against a hand
calculation — it catches a missing density or a mis-scaled [Mass Point](../loads/mass-point.md).
**CenterOfMass** places a [Rigid Diaphragm](../constraints/diaphragm.md) master node, or
estimates a torsional eccentricity.

{% hint style="info" %}
**Definitions made before the Modal Report menu** open with the previous Natural Vibration
component, which still works but has no report outputs. Grasshopper's **Solution ▸ Upgrade
Components** swaps it for the current one and keeps every wire — the inputs are the same, and
each output's wires follow it by name, so the log, which used to be the first output and is now
after **Frequencies**, keeps its wires too. A Modal Analysis Report wired to it keeps working;
its outputs are the menu's, under the same names.
{% endhint %}

### The solvers

| Solver | Use |
| --- | --- |
| `-genBandArpack` | The default. Iterative, and the right choice when you want a few modes out of a large model. |
| `-fullGenLapack` | Direct, forms the full matrices. Extracts **all** modes, but only viable on small models. |

OpenSees's third, `-symmBandLapack`, solves only the standard eigenvalue problem — the stiffness
without the mass — so it cannot give natural frequencies, and the component stops with an error if
it is typed in.

`-genBandArpack` does its solves with a linear system solver, which the component picks the way
[Analysis Settings](analysis-settings.md) does with `Auto`. It uses `Mumps`, on every core, when the
OpenSees in use has it (see [Setup](../../setup.md#solving-on-several-cores)), and `BandSPD` when it
does not. Left to itself, OpenSees would fall back on `ProfileSPD`, which is much slower on a large
model. For 10 modes on an Apple M2 Pro:

| Model | DOF | OpenSees' default, `ProfileSPD` | `Mumps` |
| --- | ---: | ---: | ---: |
| Frame 15 × 15 × 15 bays | 23 040 | 7.8 s | 0.47 s |
| Shell 120 × 120 | 84 966 | 38 s | 1.4 s |
| Brick block 24 × 24 × 24 | 45 000 | 205 s | 2.1 s |

The eigenvalues are the same with every one of them.

`-genBandArpack` can give up on a model with many modes at nearly the same frequency, such as the
two dozen identical treads of a stair. It says *"Maximum number of iteration reached"* and hands
back 0 for every mode it did not converge on. The component then warns that some modes came back at
0 Hz. Ask for fewer modes, or use `-fullGenLapack` on a model of a few thousand degrees of freedom.

{% hint style="warning" %}
**Save the Grasshopper file first.** This component writes its deck, `recorder_eigen` and
`ModalReport` files into the `AlpacaResults` folder beside it, named as
[Run Analysis](run-analysis.md#where-the-files-go) names its own, and throws *"Have you saved the
Grasshopper script?"* if there is nowhere to put them.
{% endhint %}

## 📈 When to use it

**Use it when**

- You have just built a model and want to sanity-check it. A first period far from
  expectation means the mass or the stiffness is wrong, and finding out now is cheap.
- You need frequencies to calibrate [Damping](damping.md).
- You need modal masses and participation factors for a response-spectrum check → open the
  [Modal Report](#modal-report) menu.
- You want to know how much a floor or a stair shakes under people walking → feed the solved model
  to [Footfall Analysis](footfall.md).

**Do not use it when** you want displacements or forces under load → those need
[Run Analysis](run-analysis.md).

{% hint style="info" %}
A model with no mass has no modes. Mass comes from the material density through the section,
from [Mass Point](../loads/mass-point.md), and from [Mass from Loads](../loads/mass-from-loads.md),
which makes the weight of loads into mass. A [Gravity Load](../loads/gravity.md) does
**not** create mass — it creates force — and neither does any other load on its own.
{% endhint %}

The [Steel Tower](https://alpaca4d.github.io/examples/steel-tower/) example gives a lattice tower's first six modes beside
its analysis under wind, and draws the first. The [Natural Vibration](https://alpaca4d.github.io/examples/natural-vibration/)
example finds a concrete tank's first hundred modes and draws them all at once, a Series of steps into
Model View, each mode on its own copy of the tank on a grid; and
[Response Spectrum from Sticks](https://alpaca4d.github.io/examples/response-spectrum/) takes the period of each of thirty
models, one a branch, to damp each at its own frequency.

## 🔗 Relation to OpenSees

```tcl
recorder mpco recorder_eigen.mpco ...
if {[catch {system Mumps -matrixType 1 -numThreads 0}]} {
    puts stderr "Alpaca4d: this OpenSees has no Mumps solver, so BandSPD solves, on one core"
    system BandSPD
}
set lambdaN [eigen -genBandArpack $numModes]
puts "$lambdaN"
modalProperties -file "ModalReport.txt" -unorm
record
wipe
```

The eigenvalues are parsed back from the console output; the modal properties are read from
`ModalReport.txt` into the [Modal Report](#modal-report) outputs.
