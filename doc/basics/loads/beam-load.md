# Beam

A uniform **line load** along the length of a beam element.

## 🔧 Grasshopper component

`Linear Load (Alpaca4d)` — **Alpaca4d ▸ 05_Load**, nickname `LinearLoad`

<figure><img src="../../.gitbook/assets/components/linear-load.png" alt="LinearLoad component" width="303"><figcaption></figcaption></figure>

### Inputs

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| Beam\|Id | `Beam\|Id` | Element or text | *all beams* | The beam to load, or text naming the beams by ElementId: `Beam_3`, a wildcard `Beam*`, an element tag `47`, or `regex:^Col`. **If left empty the load is applied to every beam element in the model.** |
| Force | `Force` | Vector | — | Load intensity `qx, qy, qz` in `kN/m`, in **global** axes, or in each beam's own with **Axes** `Local`. |
| Axes | `Axes` | Text | `Global` | `Global` or `Local`: the axes **Force** is in. Local is each beam's own: *x* along it from its start to its end, then its *y* and *z*, as **Local Axes** in [Model View](../visualisation/model-view.md) draws them. Wire a **Value List**: it fills with the two. `0` and `1` work too. |

### Outputs

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| Load | `Load` | Load | Line load, for a [Load Pattern](load-pattern.md). |

With **Axes** `Global`, the vector is resolved into the element's **local** axes before it is
written, so a vertical load on an inclined member is decomposed into its local transverse and
axial parts automatically.

With **Axes** `Local`, the vector is written as given, on every beam it goes on, each in its own
axes: `0, -2, 0` pushes each beam 2 kN/m against its local *y*. One Linear Load then stays square
to every member of an arch, or pushes across both the posts and the rafters of a frame.
On a floor beam with no **Local Z** given, local *y* points up, so a downward load is `0, -q, 0`;
on a column, local *y* is global X.

## 📈 When to use it

**Use it when**

- The action is genuinely distributed along a member: façade weight, finishes not modelled
  as elements, an imposed line load on a beam.
- A slab is not modelled and you are transferring its load onto the supporting beams by hand.

**Do not use it when**

- The load varies along the member. This is a **uniform** load only. Approximate a varying
  load by splitting the beam and giving each piece its own intensity.
- The action is a surface pressure on a shell → [Shell Load](shell-load.md).

{% hint style="info" %}
Leaving **Beam|Id** empty loads *all* beams, which is convenient but easy to forget. If
different members need different intensities, use one component per group. Plug the elements
in, or give the group one ElementId on the beam component and type that name here, so the load
follows the name instead of a wire.

Each item makes one load, so two names that match the same beam (`Beam*` and `Beam_3`) load it
twice. A name that matches no beam loads nothing, and Assemble Model warns about it.
{% endhint %}

The [Truss Roof Hall](https://alpaca4d.github.io/examples/truss-roof-hall/), [Roof Canopy](https://alpaca4d.github.io/examples/roof-canopy/) and the
[Vertical](https://alpaca4d.github.io/examples/vertical-truss-facade/) and [Horizontal Truss Facade](https://alpaca4d.github.io/examples/horizontal-truss-facade/)
examples put a roof's snow and a facade's wind on their members this way: the pressure, in
`kN/m²`, times the width each member carries, one load a member from one Linear Load.

## 🔗 Relation to OpenSees

Inside the enclosing pattern:

```tcl
eleLoad -ele $eleTag -type -beamUniform $Wy $Wz $Wx
```

`Wy`, `Wz` and `Wx` are the **local** components: **Force** itself with **Axes** `Local`, or
obtained from the global vector through the element's geometric transformation with `Global`.
[Model View](../visualisation/model-view.md), [Mass from Loads](mass-from-loads.md), the
[Report](../report/README.md) and the FEM-Design export turn a local load into global axes beam by
beam.
