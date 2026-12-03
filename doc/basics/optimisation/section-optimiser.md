# Section Optimiser

The **Section Optimiser** sizes steel, timber and reinforced concrete beams from lists of sections. It
analyses the model, checks every beam with every section of its list on the forces the beam carried —
steel to EN 1993-1-1, timber to EN 1995-1-1 and a [Concrete Section](../sections/concrete-section.md)
to EN 1992-1-1, each section by its own material, as [Utilisation](../results/utilisation.md)'s types
do — puts each beam on the first section of its list
that keeps it at or below **MaxUtilisation**, and analyses again: the new sections change the
self-weight and, in a statically indeterminate structure, where the forces go. It stops when no
section changes, or after **Iterations** analyses.

## 🔧 Grasshopper component

`Section Optimiser (Alpaca4d)` — **Alpaca4d ▸ 12_Optimisation**

<figure><img src="../../.gitbook/assets/components/section-optimiser.png" alt="Section Optimiser component" width="513"><figcaption></figcaption></figure>

<figure><img src="../../.gitbook/assets/components/section-optimiser-open.png" alt="Section Optimiser component with every menu open" width="513"><figcaption><p>With every menu open</p></figcaption></figure>

A beam's list is its [Design Group](design-group.md)'s, in the order given. A beam in no group is
sized within the family of the section it starts with in
[Steel Section Library](../sections/library.md), smallest area first: an HEA200 among the HEAs, a
CHS among the CHS. A section that is not from the library has no family, and keeps its place.

The **Design** menu holds how the members are made and held, set once and left alone, and the
outputs about each beam's check; the **Analysis** menu, how each analysis is solved. Each analysis
is static, in one step. Press **Escape** to stop after the iteration under way.

### Inputs

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| AlpacaModel | `AlpacaModel` | Model | — | The assembled model, from [Assemble](../assemble.md), or from [Load Combination](../loads/load-combination.md) to size over its ULS combinations — see **Load combinations** below. Its beams start from the sections they have. An analysed model — from [Run Analysis](../analysis/run-analysis.md), another Section Optimiser, Natural Vibration or Linear Buckling — is sized from the model it was analysed from, so a second optimiser goes on from the first one's last design. |
| DesignGroups | `DesignGroups` | DesignGroup (list) | *(empty)* | Which beams to size from which sections: one [Design Group](design-group.md) per list. Left empty, every beam is sized within its family in Steel Section Library. |
| ElementId | `ElementId` | Text (list) | *(empty)* = every beam | Optimise only some of the beams: an ElementId (`MyBeam_3`), a wildcard (`MyBeam*`, `Col_?`), an element tag (`47`) or a regular expression (`regex:^Col`), mixed freely. The beams it leaves out keep their sections, whatever group they are in, but are still analysed and checked. |
| MaxUtilisation | `MaxUtilisation` | Number | `1` | The utilisation each beam taking part should end up at or below: `1` is exactly at the limit, `0.8` keeps a fifth in hand. |
| Iterations | `Iterations` | Integer | `10` | How many analyses at most. Each one sizes the beams on the forces it finds, for the next to check. |
| Fabrication | `Fabrication` | Text | `Rolled` | How the sections are made, which sets the buckling curves: `Rolled` (rolled I-sections, hot-finished hollow sections) or `Welded` (welded I-sections, cold-formed hollow sections). In the **Design** menu. |
| γM0 | `γM0` | Number | `1.0` | Partial factor for the resistance of cross-sections. A National Annex may set another. In the **Design** menu. |
| γM1 | `γM1` | Number | `1.0` | Partial factor for the resistance of members to instability. In the **Design** menu. |
| LengthY | `LengthY` | Number (list) | worked out from the model | Buckling length about local *y*, the minor axis of an I, in `m`. Empty: worked out from the model, once, as [Utilisation](../results/utilisation.md#buckling-lengths-from-the-model) does. One value for every beam, or one per beam, in the order of the model's beams. It stays with the beam whatever its section. In the **Design** menu. |
| LengthZ | `LengthZ` | Number (list) | worked out from the model | Buckling length about local *z*, the major axis of an I, in `m`. Empty: worked out from the model. One value, or one per beam. In the **Design** menu. |
| LengthLT | `LengthLT` | Number (list) | worked out from the model | Distance between lateral restraints, for lateral-torsional buckling, in `m`, as in Utilisation. Empty: worked out from the model. In the **Design** menu. |
| Load | `Load` | Text (list) | `ShearCentre` | Where the load along each beam acts on its section, for lateral-torsional buckling: `ShearCentre`, `Destabilising` (or `Top`) or `Stabilising` (or `Bottom`). One value, or one per beam. In the **Design** menu. |
| Sway | `Sway` | Boolean (list) | `false` | The beam belongs to a frame that buckles by swaying: $$C_m = 0.9$$ about both axes (Table B.3). One value, or one per beam. In the **Design** menu. |
| System | `System` | Text | `Auto` | How the system of equations is solved, as in [Analysis Settings](../analysis/analysis-settings.md): Mumps on every core when the OpenSees has it, BandSPD when not. Reach for `UmfPack` if a model refuses to solve: it assumes nothing about the matrix. Connect a Value List for the options: `BandGen`, `BandSPD`, `ProfileSPD`, `SuperLU`, `UmfPack`, `SparseSYM`, `SparseSPD`, `SparseGeneral`, `FullGeneral`, `Mumps`, `Auto`. In the **Analysis** menu. |
| Algorithm | `Algorithm` | Text | `Newton` | How each analysis is iterated to equilibrium. `Linear` does one solve with no iteration: a little faster on an elastic model, and only right on one. Connect a Value List for the options: `Linear`, `Newton`, `NewtonLineSearch`, `ModifiedNewton`, `KrylovNewton`, `SecantNewton`, `BFGS`, `Broyden`. In the **Analysis** menu. |
| ServiceClass | `ServiceClass` | Integer (list) | `1` | Timber: the service class, 1, 2 or 3 (EN 1995-1-1 2.3.1.3), which sets $$k_{mod}$$ with the duration of the loads — the shortest **Duration** among the model's [Load Patterns](../loads/load-pattern.md). One value, or one per beam. In the **Design** menu. |
| γM | `γM` | Number | *(empty)* | Timber: the partial factor for the material. Empty takes Table 2.3's — 1.3 for solid timber, 1.25 for glulam. In the **Design** menu. |
| γc | `γc` | Number | `1.5` | Concrete: the partial factor for concrete in persistent and transient combinations (EN 1992-1-1 Table 2.1N); an accidental one takes 1.2. In the **Design** menu. |
| γs | `γs` | Number | `1.15` | Concrete: the partial factor for the reinforcement; an accidental combination takes 1.0. In the **Design** menu. |
| αcc | `αcc` | Number | `1.0` | Concrete: $$\alpha_{cc}$$ of $$f_{cd} = \alpha_{cc} f_{ck}/\gamma_c$$ (3.1.6), 1.0 as recommended; some National Annexes take 0.85. In the **Design** menu. |
| φef | `φef` | Number | `0` | Concrete: the effective creep ratio of columns (5.8.4), for their slenderness limit and curvature. In the **Design** menu. |

### Outputs

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| AlpacaModel | `AlpacaModel` | Model | The last design, analysed: for Utilisation, Beam Forces or [Model View](../visualisation/model-view.md), or for Natural Vibration or Linear Buckling. With combinations, it holds the last design's results under each ULS one, as Run Analysis's model does. Empty when the first analysis failed. |
| Section | `Section` | Section (list) | Each beam's section in the last design, in the order of **Element**. |
| Utilisation | `Utilisation` | Number (list) | Each beam's utilisation in the last design, as Utilisation's **Max**. Empty where it could not be checked. Torsional and torsional-flexural buckling (6.3.1.4) are not checked yet. |
| Element | `Element` | Element (list) | The beams, in the order of the other outputs. |
| Mass | `Mass` | Number (list) | The model's mass in each iteration, in `kg`, the last being the last design's. |
| Converged | `Converged` | Boolean | `true` when the last iteration changed nothing: every beam taking part has the first section of its list that works for it. |
| Governing | `Governing` | Text (list) | Which check gives each beam's utilisation, or why there is none. In the **Design** menu. |
| Group | `Group` | Text (list) | Each beam's design group, by name, or its family (`HEA family`) for a beam in no group; empty for a beam that takes no part. In the **Design** menu. |
| History | `History` | Generic (list) | One item per iteration: mass, largest utilisation, beams above MaxUtilisation, sections changed, and how long the analysis and the checks took. In the **Design** menu. |
| log | `log` | Text | What OpenSees printed in the last iteration. In the **Design** menu. |

## 📈 When to use it

**Use it when**

- You want the lightest sections of a steel or timber frame, truss or beam grid that pass
  EN 1993-1-1 or EN 1995-1-1 under its loads, and the forces depend on the sections themselves.
- You want the bars a reinforced concrete beam or column needs, piece by piece: a ladder of Concrete
  Sections — see **Concrete** below.
- You want to try timber against steel: one list can hold both, in the order to try them, and each
  section is checked by its own material.
- A member drawn as several beams must end up with one section: give it a Design Group of its own.

**Do not use it when**

- The members are neither steel, timber nor Concrete Sections, or timber sections that are not solid
  rectangles or circles: nothing else can be checked, and so sized.
- You want to size the concrete itself, its width and depth: the optimiser tries bars, the concrete
  of a group staying one size. Try a few sizes side by side with
  [Explorer Inputs](explorer-inputs.md).
- You want to compare a few designs side by side: [Explorer Inputs](explorer-inputs.md) steps
  through them and records each.

The [Two-Span Beam](https://alpaca4d.github.io/examples/two-span-beam/) example sizes a curved beam
over two spans from a list of HEAs, element by element and as one section. The
[Wave Roof Hall](https://alpaca4d.github.io/examples/wave-roof-hall/) sizes glulam arches and purlins
and their steel frame together, over six ULS combinations.

## 💡 Concrete

A concrete group is a ladder: [Concrete Sections](../sections/concrete-section.md) of one size and
class, the bars growing down the list — `2Ø16`, `3Ø16`, `3Ø20`, `4Ø20` at the bottom of a beam, say —
in the order you would pay for them. Give the group **Uniform** off and each piece of a member takes
the first rung that passes it, as the bars of a real beam follow its moment: more in the span, less
near the supports. The checks are Utilisation's **Concrete** type: the section under $$N$$, $$M_y$$ and
$$M_z$$, the member as a column, shear with the stirrups given, the members and buckling lengths
worked out from the model as there, or given in **LengthY** and **LengthZ**.

The analysis sees each Concrete Section as gross concrete, so the rungs of a ladder are equally stiff:
the forces stay as they are, and the second iteration only confirms the first. Each section's
domain is drawn only where its checks need it — for a beam, the levels around $$N = 0$$, a few hundredths
of a second — and kept; every check after that takes microseconds. A pool of 25 sections costs the
first iteration about two seconds.

## 💡 Load combinations

Give it the model [Load Combination](../loads/load-combination.md) hands on, and it sizes over the
model's ultimate combinations — ULS, accidental and seismic: in every iteration each one is solved
on its own, as Run Analysis solves them, and every beam is checked under each, the worst governing.
Each combination's own patterns set its check: for timber, the $$k_{mod}$$ of the shortest duration among
them, and $$\gamma_M$$ 1.0 in an accidental one. The serviceability combinations play no part, and a model
with only those is an error. Without combinations, every load pattern acts at once, at its own
factor.

{% hint style="info" %}
A beam can move back up its list as well as down it. When a design comes round again, the
iterations after it only let beams move on down their lists, so the run ends.
{% endhint %}
