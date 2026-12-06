# Beam Forces

Internal forces along every beam element — the axial force, two shears, torsion and two
bending moments.

## 🔧 Grasshopper component

`Beam Forces (Alpaca4d)` — **Alpaca4d ▸ 08_NumericalOutput**

<figure><img src="../../.gitbook/assets/components/beam-forces.png" alt="Beam Forces component" width="408"><figcaption></figcaption></figure>

### Inputs

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| AlpacaModel | `AlpacaModel` | Model | — | The analysed model. |
| History | `History` | Boolean | `false` | Read every recorded step instead of one. The outputs become trees `{step; element}`. **Step** is ignored. |
| Step | `Step` | Integer | `0` | Analysis step. |
| ElementId | `ElementId` | Text (list) | *(empty)* | Read only some of the beams: an ElementId, a wildcard over them, a tag, or a regular expression. Empty reads them all. |
| Combination | `Combination` | Text (list) | *(empty)* | Which load combinations to read, by name or by place from 0; empty reads every one. Each result then has the combination's place in front of its path: `{combination; element}`, or `{combination; step; element}` with **History**. **Element** stays one flat list. See [Load Combination](../loads/load-combination.md). |

### Outputs

The six forces are **data trees, one branch per beam element**, keyed by its tag. Within a
branch, the values are at the element's integration points, ordered from the I end to the J end.

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| N | `N` | Number (tree) | Axial force, in `kN`. Positive is tension. |
| Vy | `Vy` | Number (tree) | Shear along the local *y* axis, in `kN`. $$V_y = dM_z/dx$$. |
| Vz | `Vz` | Number (tree) | Shear along the local *z* axis, in `kN`. $$V_z = dM_y/dx$$. |
| Mx | `Mx` | Number (tree) | Torsion about the local *x* axis, in `kN·m`. Right-hand rule about *x*. |
| My | `My` | Number (tree) | Bending about the local *y* axis, in `kN·m`. Positive puts the +*z* side in tension. |
| Mz | `Mz` | Number (tree) | Bending about the local *z* axis, in `kN·m`. Positive puts the +*y* side in compression. |
| Element | `Element` | Element (list) | The beams read, in the order of the branches. Deconstruct them for the tag and the geometry. |

{% hint style="info" %}
**Units.** The table gives the units a new component starts in. Right-click it ▸ **Units** to pick
others — forces in N, kN or MN, moments in N·mm, N·m, kN·cm, kN·m or MN·m. The numbers are converted as they come out, each output's tooltip says its unit,
and the choice is saved with the definition. See [Units](../../concepts/units.md#units-of-the-result-components).
{% endhint %}

## 📈 When to use it

**Use it when**

- You need design forces — the numbers that go into a code check.
- You want the maximum moment in a member: take the branch and find its extreme.
- You are exporting to a spreadsheet or a downstream design tool.

**Do not use it when**

- You want to see the diagram → [Model View](../visualisation/model-view.md), with *Beam forces* ticked,
  draws any of the six in the viewport, as many at once as are ticked in its row.

{% hint style="warning" %}
**The resolution is the element discretisation.** Forces are sampled at the integration
points of each element — five per element, Newton–Cotes. A single element spanning a whole
beam gives you five points, and the peak moment will be missed unless it happens to fall on
one of them.

This is the same reason [Gravity Load](../loads/gravity.md) asks you to split beams. Five or
more elements per span is a reasonable default.
{% endhint %}

## 💡 Local axes

`My` and `Mz` are about the element's **local** axes, set by the **ZAxis** input of the
[ForceBeamColumn](../elements/force-beam-column.md) component. Turn on **Local Axes** in
[Model View](../visualisation/model-view.md) if you are unsure which way round they are on a
given member — it is the most common source of a moment that looks like it is about the
wrong axis.

## ➕ Signs

The forces are signed as OpenSees reports them, in the element's local axes: *x* runs from the
I end (the start of the line) to the J end, and *y* and *z* are the ones **Local Axes** draws in
Model View. Left without a **ZAxis**, a beam has *y* pointing up and *z* horizontal.

| Force | Positive when | Stress it causes |
| --- | --- | --- |
| N | the member is in tension | $$\sigma = N/A$$ |
| Mz | the +*y* side is in compression — sagging, on a beam with *y* up | $$\sigma = -M_z y / I_z$$ |
| My | the +*z* side is in tension | $$\sigma = +M_y z / I_y$$ |
| Vy | $$V_y = dM_z/dx$$: a cantilever fixed at I and loaded at J towards −*y* | |
| Vz | $$V_z = dM_y/dx$$: a cantilever fixed at I and loaded at J towards +*z* | |
| Mx | a torque about +*x* is applied at the J end (right-hand rule) | |

The two shears do not follow the same rule. That is OpenSees's convention, not a slip: it
defines each shear as the slope of the moment it goes with, and $$M_z$$ and $$M_y$$ take opposite signs
for the same curvature. [Beam Stresses](beam-stresses.md) and [Utilisation](utilisation.md)
use these signs as they are.

## 💡 Sections without shear

A [Generic Section](../sections/parametric-cross-section.md) with **AlphaY** or **AlphaZ** of 0 is
rigid in shear, and OpenSees records only $$N$$, $$M_z$$, $$M_y$$ and $$M_x$$ along a beam made
of it. $$V_y$$ and $$V_z$$ are then worked out as the slopes of $$M_z$$ and $$M_y$$ along the
beam. That is exact for the loads Alpaca4d puts on beams: under a uniform load the moments are quadratic along the beam.
