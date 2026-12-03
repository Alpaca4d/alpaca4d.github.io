# Define load combinations from load patterns

Put each load case in a [Load Pattern](../../basics/loads/load-pattern.md) of its own and give it
a name: `G`, `Q`, `W`. Then write each combination your code asks for from those names, such as
`1.35 G + 1.5 Q + 0.9 W`. Run Analysis solves every combination and hands on one model that holds
them all.

<figure><img src="combine-loads.png" alt="The Grasshopper definition: three Load Patterns named G, Q and W from panels, into Assemble; Load Combination with three panels of five lines each, Name, Type and Combination; Run Analysis; Model View drawing ULS 2"><figcaption><p>Three named patterns. Five combinations, a line each in three panels. One Run Analysis.</p></figcaption></figure>

## You need

- A model ready to assemble: its elements and its supports.
- Its loads: a [Gravity Load](../../basics/loads/gravity.md) for the self-weight, and
  [Point](../../basics/loads/point-load.md), [Linear](../../basics/loads/beam-load.md) or
  [Mesh Loads](../../basics/loads/shell-load.md) for the rest.
- The combinations your code of practice asks for, with their factors. Alpaca4d does not write
  them for you.

## Steps

### The load patterns

1. Wire the loads of each load case into a Load Pattern of its own. The self-weight's Gravity Load
   and the other permanent loads go in one, the imposed loads in a second, the wind in a third. A
   load that can act without the others needs a pattern of its own.
2. Type a name into each pattern's **Name**: `G`, `Q`, `W`. The combinations call the patterns by
   these names, so keep them short. Leave **Factor** at `1`: the factors go in the combinations.
3. Wire the patterns into **LoadPatterns** of [Assemble](../../basics/assemble.md).

### The combinations

4. Write each combination as factors times pattern names, joined by `+`. To EN 1990's
   equation (6.10), for an office: $$\psi_0$$ is 0.7 for the imposed load and 0.6 for the wind,
   and $$\psi_2$$ is 0.3 for the imposed load.

   | Name | Type | Combination | Where the factors come from |
   | --- | --- | --- | --- |
   | `ULS 1` | `ULS` | `1.35 G + 1.5 Q + 0.9 W` | The imposed load leads. The wind is at 1.5 × 0.6. |
   | `ULS 2` | `ULS` | `1.35 G + 1.05 Q + 1.5 W` | The wind leads. The imposed load is at 1.5 × 0.7. |
   | `ULS 3` | `ULS` | `G + 1.5 W` | The wind leads. The permanent load helps, so it is at 1.0. |
   | `SLS 1` | `SLS characteristic` | `G + Q + 0.6 W` | Deflection, every load at its full size |
   | `SLS 2` | `SLS quasi-permanent` | `G + 0.3 Q` | Long-term deflection |

5. Place a [Load Combination](../../basics/loads/load-combination.md) and wire Assemble's model
   into its **AlpacaModel**.
6. Type the table's first three columns into three Panels, a line per combination, and wire them
   into **Name**, **Type** and **Combination**. Each line must be an item of its own: in each
   panel's right-click menu, **Multiline Data** must be off.

### The analysis

7. Wire Load Combination's model into [Run Analysis](../../basics/analysis/run-analysis.md), with
   [Analysis Settings](../../basics/analysis/analysis-settings.md) on `Static`, its default. Each
   combination is solved, and the model handed on holds all five.
8. To see one combination, type its name into the **Combination** input of
   [Model View](../../basics/visualisation/model-view.md), such as `ULS 2`.

## Check

- Load Combination stops with an error when a name in a combination matches no pattern. The error
  lists the names the model has.
- [Reaction Forces](../../basics/results/reaction-forces.md) on the analysed model gives a branch
  for each combination, in the order you wrote them: `{0}` for ULS 1 up to `{4}` for SLS 2. Add up
  each branch's reactions. Under ULS 1, the vertical ones should come to 1.35 times the vertical
  loads of G plus 1.5 times those of Q, and the horizontal ones to 0.9 times the wind.
- Or wire the analysed model into a [Report](../../basics/report/report.md) and click
  **Templates ▸ For the models given**. It lists the patterns with their loads added up, then the
  combinations, then the sum of the reactions under each.

<figure><img src="combine-loads-report.png" alt="The report's tables of load patterns, load combinations and the results of each combination"><figcaption><p>A report's check of a frame with two patterns: G + Q is 352 kN, and so are the reactions under SLS 1.</p></figcaption></figure>

## Good to know

- **What a combination does not name does not act**, self-weight included. Put the Gravity Load in
  `G`, and name `G` in every combination.
- **The pattern's own Factor stays.** A pattern with Factor 1.1, in a combination at 1.5, acts at
  1.65.
- **A minus needs spaces around it**: `G - 1.5 W`. A minus with no space after it is part of the
  name, as in a pattern named `W-X`. For the wind from the other side, make a pattern of its own,
  `W-X`, or use `- 1.5 W` when the load is the same one reversed.
- **One component per type, if you prefer.** A second Load Combination wired after the first adds
  its combinations to the model's. One can hold the ULS combinations (Type left empty means ULS)
  and the next the SLS ones.
- **With no Load Combination**, every pattern acts at once, each at its own Factor. Once there are
  combinations, only the combinations act.
- **Each combination is solved in a run of its own**, not added up from the patterns' results. So
  it is right for a nonlinear model too.
- **Other analyses**: Natural Vibration ignores the combinations. Its mass is the model's own
  weight, its Mass Points and what [Mass from Loads](../../basics/loads/mass-from-loads.md) adds.
  Linear Buckling and Pushover need the name of one combination in their **Combination** input.
- **Checks**: [Utilisation](../../basics/results/utilisation.md) checks every combination by
  default. Type the ULS names into its **Combination** to check only those. The Report's steel
  check takes the ULS combinations, and the accidental and seismic ones.
- **Timber**: set each pattern's **Duration**. Utilisation takes $$k_{mod}$$ from the shortest
  duration among the patterns of each combination.

## See also

- [Load Pattern](../../basics/loads/load-pattern.md): a load case, its name and its factor
- [Load Combination](../../basics/loads/load-combination.md): the inputs, and how a combination is
  written
- [Concrete Frame](https://alpaca4d.github.io/examples/concrete-frame/) and
  [Wave Roof Hall](https://alpaca4d.github.io/examples/wave-roof-hall/): examples with combinations
  to EN 1990, checked over the ULS ones
- [Check steel members to EN 1993-1-1](../design-checks/steel-check.md): Utilisation over the
  combinations
