# 📈 Moment Curvature

A **fibre section** divides a cross-section into many small areas, gives each one a uniaxial
material, and integrates their response. It is how a section's real non-linear behaviour —
concrete crushing, reinforcement yielding, the loss of stiffness after cracking — comes out
of the material laws rather than being assumed.

The **Moment Curvature** component then pushes such a section's curvature under a held axial
force and returns the full curve, to its ultimate state; **Interaction Domain** gives what the
section carries at the ultimate limit state, for every combination of N, My and Mz.

{% hint style="info" %}
This tab is marked **βeta** in Grasshopper (`MomentCurvature_βeta`). A
[Fiber Section](fiber-section.md) is also the **Section** of a
[ForceBeamColumn](../elements/force-beam-column.md): a beam that yields where its fibres do, for
a [Pushover Analysis](../analysis/pushover.md). See [On a beam](fiber-section.md#on-a-beam).
{% endhint %}

## Components in this tab

**Materials** — non-linear uniaxial laws, for fibres.

| Component | Nickname | Models |
| --- | --- | --- |
| [Concrete](concrete.md) | `Concrete` | Concrete01, Concrete02 or Concrete04, from the Law menu. |
| [Steel](steel.md) | `Steel` | Steel01, Steel02 or ReinforcingSteel, from the Law menu. |
| [Other Laws](other-laws.md) | `OtherLaws` | ElasticPP or Hysteretic, from the Law menu. |

**Fibres** — the pieces a section is made of.

| Component | Nickname | Builds |
| --- | --- | --- |
| [Fiber Point](fiber-point.md) | `Fiber Point` | One fibre: a point, an area, a material. |
| [Layer Fiber](layer.md) | `Layer Fiber` | A row of equally spaced fibres along a curve. |
| [Patch](patch.md) | `Patch` | An area filled with fibres, one per mesh face. |
| [Fiber Section](fiber-section.md) | `FiberSection` | Collects points, layers and patches into a section. |
| [Fiber Section from Concrete](fiber-section-from-concrete.md) | `FiberFromConcrete` | Turns a Reinforced Concrete Section into a fibre section, with EN 1992-1-1's laws. |

**Analysis**

| Component | Nickname | Does |
| --- | --- | --- |
| [Moment Curvature](moment-curvature.md) | `MC` | Runs the section analysis, in any direction, to its ultimate state. |
| [Moment Curvature Diagram](moment-curvature-diagram.md) | `M-κ` | Draws the curves, with first yield and the ultimate state. |
| [Fiber Stress Strain](fiber-stress-strain.md) | `FBS` | Splits the per-fibre history into fibres, stresses and strains. |

**Resistance domain** — what the section carries at the ultimate limit state.

| Component | Nickname | Does |
| --- | --- | --- |
| [Interaction Domain](interaction-domain.md) | `Interaction Domain` | The N–My–Mz domain of the section. |
| [Domain Check](domain-check.md) | `Domain Check` | Safety factors of design forces against it. |
| [Domain 3D](domain-views.md#domain-3d) | `Domain 3D` | Draws the domain in three dimensions. |
| [N-M Diagram](domain-views.md#n-m-diagram) | `N-M` | Draws its cut through the N axis at a moment direction. |
| [My-Mz Diagram](domain-views.md#my-mz-diagram) | `My-Mz` | Draws its levels at chosen axial forces. |

## Local axes and units

Fibre geometry is drawn in the **world XY plane** and read as the section's local *yz* plane:

| Drawn in | Is the section's |
| --- | --- |
| World **X** | Local **y** — the green arrow |
| World **Y** | Local **z** — the blue arrow |

This is the order OpenSees writes a fibre in. [Fiber Section](fiber-section.md) draws both
arrows so you can see which is which, at the area centroid of the fibres, which the moments are
taken about.

**My** and **Mz** are the moments about local *y* and *z*, by the right-hand rule with the beam's
axis *x* coming out of the drawing: positive My stretches the +z side, positive Mz the −y side.

Everything is in **metres** and **kN**: coordinates in `m`, fibre areas in `m²`, stresses in
`kN/m²`, curvature in `rad/m`, moments in `kN·m`. Strains are dimensionless.

## A typical definition

```
Concrete01 ──► Patch  ─┐
                       ├──► Fiber Section ──► Moment Curvature ──► M, κ
ReinforcingSteel ──► Layer Fiber ─┘                            └──► Fiber Stress Strain
```

1. Mesh the concrete outline and give it to a [Patch](patch.md) with a
   [Concrete01](concrete01.md) material — the mesh density is the fibre density.
2. Draw the bar positions as a curve and give it to a [Layer Fiber](layer.md) with a
   [ReinforcingSteel](reinforcing-steel.md) material.
3. Collect both in a [Fiber Section](fiber-section.md).
4. Push it with [Moment Curvature](moment-curvature.md).
5. Or sweep its [Interaction Domain](interaction-domain.md), check design forces against it with
   [Domain Check](domain-check.md), and draw it with the [views](domain-views.md).

A reinforced concrete rectangle, circle or T needs none of the first three steps:

```
Reinforced Concrete Section ──► Fiber Section from Concrete ──► Moment Curvature
```

[Fiber Section from Concrete](fiber-section-from-concrete.md) cuts the
[section](../sections/concrete-section.md)'s concrete into fibres, makes each bar one, and gives
them EN 1992-1-1's laws: at design strengths for its domain, at mean ones for its moment-curvature.
