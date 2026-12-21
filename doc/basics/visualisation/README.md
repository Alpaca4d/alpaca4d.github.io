# 🕶️ Visualisation

The visualisation components draw the model and its results directly in the Rhino viewport.
Before an analysis they are how you catch a modelling mistake; afterwards they are how you
read the answer.

## Components in this tab

| Component | Nickname | Draws |
| --- | --- | --- |
| [Model View](model-view.md) | `ModelView` | The model — elements, supports, loads, IDs, local axes, end releases — and any result on it: displacements, beam force diagrams, beam stresses, shell forces and stresses, solid stresses, reactions. |
| [Principal Stress Lines](principal-stress-lines.md) | `Principal Stress Lines` | Streamlines following the principal directions: over shells, or through solids. |
| [Shell Section](shell-section.md) | `Shell Section` | A section drawn across shells: the diagram of the forces along it, and their totals. |
| [Legend](legend.md) | `Legend` | A fixed on-screen colour scale. |
| [Colours](colours.md) | `Colours` | 18 ready-made gradients to feed Model View and Legend. |

## A working habit

1. **Model View** first, every time, before running anything. Turn on supports and loads and
   check they are where you drew them.
2. Run the analysis.
3. Model View again, with *Displacement* ticked under **Results** with **Deformed shape** ticked — a displaced shape
   that looks wrong usually is wrong, and spots a missing restraint faster than any number will.
4. Then switch it to the quantity you actually need, with a [Colours](colours.md) gradient and
   a [Legend](legend.md).

## Colours and ranges

[Model View](model-view.md) has two inputs for this:

- **Colours** — a list of colours forming the gradient. Leave it empty for the default
  (*Turbo*), or feed it from [Colours](colours.md).
- **Range** — a domain fixing the values the gradient spans. Leave it empty and each
  view scales to its own min and max, which means **two views of the same model are not
  comparable**. Set it explicitly whenever you compare load cases or steps.
