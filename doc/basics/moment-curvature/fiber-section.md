# Fiber Section

Collects fibre points, layers and patches into one section.

## 🔧 Grasshopper component

`Fiber Section (Alpaca4d)` — **Alpaca4d ▸ MomentCurvature_βeta**, nickname `FiberSection`

<figure><img src="../../.gitbook/assets/components/fiber-section.png" alt="FiberSection component" width="468"><figcaption></figcaption></figure>

### Inputs

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| PointFiber | `PointFiber` | PointFiber (list) | *(empty)* | Single fibres, typically bars — from [Fiber Point](fiber-point.md). |
| Layer | `Layer` | Layer (list) | *(empty)* | Rows of fibres — from [Layer Fiber](layer.md). |
| Patch | `Patch` | Patch (list) | *(empty)* | Filled areas — from [Patch](patch.md). |
| GJ | `GJ` | Number | `1e8` | Torsional stiffness, in `kN·m²`. **Elastic and uncoupled** from the bending response. |

### Outputs

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| FiberSection | `FiberSection` | FiberSection | For [Moment Curvature](moment-curvature.md) and [Interaction Domain](interaction-domain.md), and the **Section** of a [ForceBeamColumn](../elements/force-beam-column.md): a beam that yields where its fibres do, for a [Pushover Analysis](../analysis/pushover.md). |

### Local axes

The component draws the section's local axes at the **area centroid of its fibres**, steel
included: the point OpenSees takes the section's moments about, and the **Centroid** of
[Interaction Domain](interaction-domain.md).

| Arrow | Axis | World direction | Moment about it |
| --- | --- | --- | --- |
| **Green**, labelled `y, My` | local *y* | world **X** | $$M_y$$ |
| **Blue**, labelled `z, Mz` | local *z* | world **Y** | $$M_z$$ |
| **Red** ⊙, labelled `x` | the beam's axis, $$x = y \times z$$ | world **Z**, out of the drawing | — |

That is the order OpenSees writes a fibre in. Draw the section in the world XY plane and the
mapping takes care of itself; the arrows are there to confirm it.

**$$M_y$$ is the moment about *y*, $$M_z$$ the moment about *z***, by the right-hand rule with *x* coming
out of the drawing, towards you in the Top view. The double arrowheads are a moment vector's.
So:

| Positive | Stretches | Squeezes |
| --- | --- | --- |
| $$M_y$$ | the fibres on the **+z** side | the −z side |
| $$M_z$$ | the fibres on the **−y** side | the +y side |

This is the convention of [Moment Curvature](moment-curvature.md), whose Direction 0 bends the
section about *y* and 90 about *z*, of [Interaction Domain](interaction-domain.md) and
[Domain Check](domain-check.md), and of the [views](domain-views.md), which draw $$M_y$$ along X
and $$M_z$$ along Y, as the arrows here lie.

The preview also shows every fibre the section contains, so a patch whose mesh is too coarse
or a layer pointing the wrong way is visible before anything is run.

## On a beam

Connect the section to the **Section** input of a
[ForceBeamColumn](../elements/force-beam-column.md), and the beam integrates its fibres' materials
along its length: it cracks, yields and softens where they do. That is the beam a
[Pushover Analysis](../analysis/pushover.md) pushes: see the
[Irregular Building Pushover](https://alpaca4d.github.io/examples/irregular-building-pushover/) example.

- **The axes are the beam's.** The section's *y* and *z*, the green and the blue arrows, are the
  beam's local *y* and *z*. A vertical column gets local *y* along world X, so a column section
  drawn in the Top view sits on the column the way it is drawn. A horizontal beam gets local *y*
  as near straight up as it allows: draw its depth along world X, or give the beam a **ZAxis**.
  [Model View](../visualisation/model-view.md) draws the section's outline where the fibres are,
  so a section on its side shows.
- **The beam's axis runs through the area centroid**, where the arrows are drawn. A section drawn
  anywhere in Rhino makes a beam on its centroid, and its moments are the ones Interaction Domain
  and [Domain Check](domain-check.md) take.
- **Its weight.** The fibre materials have no density of their own here: concrete weighs
  2 500 kg/m³, Steel01 and ReinforcingSteel 7 850 kg/m³, for the mass and for
  [Gravity Load](../loads/gravity.md).
- **What else reads a beam's section** — the stiffness an elastic support is scaled to, the
  colour by material — reads the fibres at their initial stiffness, counted in the material with
  the most area: the bars of a concrete section count $$E_s/E_c$$ times their area.
  [Beam Stresses](../results/beam-stresses.md) knows no shape for it and gives $$N/A$$ only.
- **Not on WithHinges or Truss.** Both refuse a fibre section: WithHinges makes elastic hinge
  sections from the one it is given, and a truss takes one material over its area.
- **Give steel some hardening.** A force-based beam inverts its sections' stiffness, and a
  section whose fibres have all yielded with `b = 0` has none. Keep [Steel01](steel01.md)'s `b`
  at `0.001` to `0.01`.

## 📈 When to use it

**Use it when**

- You want a section whose non-linear behaviour comes out of its materials: for
  [Moment Curvature](moment-curvature.md) and [Interaction Domain](interaction-domain.md), or on
  a beam for a [Pushover Analysis](../analysis/pushover.md).

**Do not use it when**

- The beam stays elastic → an [elastic section](../sections/README.md) is quicker to solve and
  gives Beam Stresses its shape.
- The section is a reinforced concrete rectangle, circle or T →
  [Fiber Section from Concrete](fiber-section-from-concrete.md) makes it from a
  [Reinforced Concrete Section](../sections/concrete-section.md), its laws and all.

{% hint style="info" %}
**GJ is a fixed elastic number.** A fibre section integrates axial and bending response from
its fibres but has no torsional stiffness of its own, so it has to be given one. The default
`1e8 kN·m²` is deliberately large: under pure bending torsion never engages. On a beam of a
frame that twists, give the section's own $$G J$$.
{% endhint %}

## 🔗 Relation to OpenSees

```tcl
section Fiber $secTag -GJ $GJ {
    fiber $y1 $z1 $A1 $mat1
    fiber $y2 $z2 $A2 $mat2
    ...
}
```

Patches and layers are expanded into individual `fiber` lines. On a beam each fibre's *y* and *z*
are written from the area centroid. Use [Serialize](../utility/serialize.md) to see the result.
