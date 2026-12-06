# Mass Point

Adds **mass at a node** without adding a force. It is how you represent something that has
weight in a dynamic analysis but is not modelled as an element: a tank of water, plant on a
roof, a façade, the participating fraction of an imposed load.

## 🔧 Grasshopper component

`Mass Point (Alpaca4d)` — **Alpaca4d ▸ 05_Load**

<figure><img src="../../.gitbook/assets/components/mass-point.png" alt="Mass Point component" width="408"><figcaption></figcaption></figure>

### Inputs

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| Point | `Point` | Point | — | Where the mass sits. Matched to the nearest node within the [Assemble](../assemble.md) tolerance. |
| TransMass | `TransMass` | Vector | — | Translational mass in kg, one component per global axis. |
| RotationalMass | `RotationalMass` | Vector | `0, 0, 0` | Rotational mass (mass moment of inertia) about each global axis. Only written when the node has 6 DOF. |

### Outputs

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| Load | `Load` | Load | Mass load. Connect it **directly** to Assemble's `LoadPatterns` input — it does not need a [Load Pattern](load-pattern.md). |

[Model View](../visualisation/model-view.md#how-the-masses-are-drawn), with **Show Masses** on, draws
each mass as a sphere on its node, with its mass beside it when **Show Values** is on.

{% hint style="info" %}
The input is in **kg**, and is converted to the solver's mass unit when the deck is written —
the same conversion an element's mass density goes through. Added mass and element self-mass
are therefore on the same footing, and you can check that by reading
**TotalMassOfStructure** from the [Modal Report](../analysis/natural-vibration.md#modal-report) menu of Natural Vibration.

Before 0.11 this input carried a stray factor of 9.81, which made every point mass 9.81 times
too heavy and any model relying on it report periods about 3.1 times too long. If you have a
model calibrated against that behaviour, its periods will now drop.
{% endhint %}

## 📈 When to use it

**Use it when**

- You are running [Natural Vibration](../analysis/natural-vibration.md) or a transient
  analysis, and some of the inertia is not in the elements.
- You are lumping a secondary system — equipment, a tank, cladding — onto the primary
  structure.

**Do not use it when**

- You want a static force → use [Point Load](point-load.md). Mass alone produces no static
  action.
- The self-weight of the modelled elements is what you are after → that comes from the
  material density, applied by [Gravity Load](gravity.md).
- The mass is that of loads already in the model — finishes, partitions, a share of the imposed
  load → [Mass from Loads](mass-from-loads.md) spreads it over the nodes the loads land on.

**TransMass** is in kg: a 4 t mass is `4000`. The
[Response Spectrum from Sticks](https://alpaca4d.github.io/examples/response-spectrum/) example puts
one on top of each of thirty cantilevers, each its own model, to make single-degree-of-freedom
oscillators.
The towers of a hundred storeys and more shaken by El Centro - the [Bundled Tube](https://alpaca4d.github.io/examples/bundled-tube-earthquake/), [Braced Tube](https://alpaca4d.github.io/examples/braced-tube-earthquake/), [Buttressed Core](https://alpaca4d.github.io/examples/buttressed-core-earthquake/), [Outriggers and a Damper](https://alpaca4d.github.io/examples/outrigger-tower-earthquake/) and [Diagrid](https://alpaca4d.github.io/examples/diagrid-tower-earthquake/) examples - share each floor's mass, in kg/m² of its area, between the floor's nodes, a Mass Point a node; the Outriggers one also hangs a 660 t damper from a [Link](../elements/spring-link.md).

## 🔗 Relation to OpenSees

```tcl
mass $nodeTag $mx $my $mz $mrx $mry $mrz    ;# 6 DOF node
mass $nodeTag $mx $my $mz                   ;# 3 DOF node
```

The rotational terms are dropped on a 3 DOF node — a node belonging only to bricks or
tetrahedra.

`mass` sets a node's mass rather than adding to it, so Assemble writes one line per node, with
all the Mass Points on that node added up. Before 0.12 each Mass Point had its own line, and of
two on one node only the last counted.
