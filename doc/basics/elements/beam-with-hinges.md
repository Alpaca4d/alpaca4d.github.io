# Beam With Hinges

A **beam with hinges** is a frame element whose inelastic behaviour is confined to two hinge
zones at the ends. The interior stays linear elastic, and `HingeRadau` integration puts the
end integration points inside the hinge lengths.

Alpaca4d builds the hinge by taking the element's own section and scaling the stiffness of
each **released** degree of freedom by $$10^{-6}$$ — so a release is a very soft hinge section, not
a true free end.

## 🔧 Grasshopper component

`ForceBeamColumn (Alpaca4d)` — **Alpaca4d ▸ 02_Element**

<figure><img src="../../.gitbook/assets/components/forcebeamcolumn.png" alt="ForceBeamColumn component" width="393"><figcaption></figcaption></figure>

<figure><img src="../../.gitbook/assets/components/forcebeamcolumn-open.png" alt="ForceBeamColumn component with every menu open" width="393"><figcaption><p>With every menu open</p></figcaption></figure>

There is no separate component. Right-click the **ForceBeamColumn** component and set the
**Element Type** menu to **WithHinges**.

### Inputs — WithHinges

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| Line | `Line` | Curve | — | Centreline of the element, in `m`. |
| Section | `Section` | Section | — | Interior cross-section. Also the section the hinges are derived from. |
| GeometricTransformation | `GeomTransf` | Text | Linear | **Linear**, **PDelta** or **Corotational**, typed or from a Value List, which fills itself with the three. Built on the line and `ZAxis`. See [ForceBeamColumn](force-beam-column.md) for which to pick. A transformation made in code is taken as it is. |
| ZAxis | `ZAxis` | Vector | horizontal | Local *z* axis of the element. If left empty it is horizontal, so local *y* — the depth of an I-section, the height of a rectangle — points as near straight up as the beam allows, and gravity bends a floor beam about its strong axis (`Vy`, `Mz`). A vertical member gets local *y* along global X. |
| ReleaseI | `ReleaseI` | Release | fully fixed | Release condition at the **I** end, from [Hinge Release](hinge-release.md). |
| LpI | `LpI` | Number | `0.05` | Hinge length at the **I** end, **as a fraction of the element length $$L$$**. |
| ReleaseJ | `ReleaseJ` | Release | fully fixed | Release condition at the **J** end. |
| LpJ | `LpJ` | Number | `0.05` | Hinge length at the **J** end, as a fraction of $$L$$. |
| Colour | `Colour` | Colour | Alpaca4d hinged-beam colour | Display colour in the Rhino viewport. |
| ElementId | `ElementId` | Text | *(empty)* | A name to find the element's results by. Several elements can share one. Optional free text: one name over twenty curves labels all twenty, and asking for it returns all twenty. Give a list to name them apart. |
| AreaFactor | `×A` | Number | `1` | In the **Modifiers** menu. Factor on the section's area, so its axial stiffness EA, in the analysis. Its mass stays. |
| ShearYFactor | `×Avy` | Number | `1` | In the **Modifiers** menu. Factor on the shear area along local *y*. Changes nothing on a section with no shear areas. |
| ShearZFactor | `×Avz` | Number | `1` | In the **Modifiers** menu. Factor on the shear area along local *z*. Changes nothing on a section with no shear areas. |
| IyyFactor | `×Iyy` | Number | `1` | In the **Modifiers** menu. Factor on $$I_{yy}$$: 0.35 for a cracked concrete beam, 0.7 for a column (ACI 318). |
| IzzFactor | `×Izz` | Number | `1` | In the **Modifiers** menu. Factor on $$I_{zz}$$: 0.35 for a cracked concrete beam, 0.7 for a column (ACI 318). |
| JFactor | `×J` | Number | `1` | In the **Modifiers** menu. Factor on $$J$$, the torsion constant. |
| MassFactor | `×Mass` | Number | `1` | In the **Modifiers** menu. Factor on the beam's mass and self-weight; its stiffness stays. |
| Offset | `Offset` | Vector | *(none)* | In the **Offsets** menu. Moves the beam's start off its node [m], in OffsetAxes; its end too when EndOffset is empty. |
| EndOffset | `EndOffset` | Vector | Offset | In the **Offsets** menu. Moves the beam's end off its node [m], in OffsetAxes. Along local *x*, Offset and EndOffset make rigid zones. |
| OffsetAxes | `Axes` | Text | Global | In the **Offsets** menu. **Global**, or **Local**: Offset and EndOffset in the beam's own axes, *x* along it, *y* its depth, *z* across. Typed, or from a Value List, which fills itself. |
| InsertionPoint | `Insertion` | Text | Centroid | In the **Offsets** menu. The point of the section on the line between the nodes: **Top** for a beam hung under a slab, **Bottom** for a purlin on a rafter; **Left**, **Right** and the four corners too. Typed, or from a Value List. |

{% hint style="warning" %}
**LpI and LpJ are ratios, not lengths.** `0.05` means 5 % of the chord length $$L$$, whatever
units the model is drawn in. Empty or non-positive values fall back to `0.05`; anything else
is clamped to **\[0.02, 0.10]**.

The clamp is not cosmetic. `HingeRadau` gives the two interior points a weight of
$$0.5 - 2(l_{pI} + l_{pJ})/L$$, so $$l_{pI} + l_{pJ}$$ has to stay below $$L/4$$; capping each end at `0.10`
keeps that weight at 0.30 or above. And below `0.02` the $$10^{-6}$$ softening no longer reads as a
release, because the released flexibility scales with $$l_p/L$$.
{% endhint %}

The factors scale the section before the hinges are made from it, so the interior and both hinge
zones are softened alike and a release stays a release. They work as on a
[ForceBeamColumn](force-beam-column.md#modifiers).

The **Offsets** menu moves the beam off its nodes as on a
[ForceBeamColumn](force-beam-column.md#offsets): its hinges sit at its offset ends.

### Outputs

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| Element | `Element` | Element | Beam element, to be connected to [Assemble](../assemble.md). |

## 📈 When to use it

**Use it when**

- Inelastic deformation is expected at known locations — the ends of beams and columns in a
  moment frame under seismic or pushover loading.
- You need to release specific DOFs at a member end (a pinned connection, a moment release)
  while keeping the rest of the member elastic.
- You want something lighter than a fibre model along the whole member.

**Do not use it when**

- Yielding may develop anywhere along the span → use a plain
  [ForceBeamColumn](force-beam-column.md).
- You need moment or curvature resolved inside the elastic interior.
- The plastic hinge length is uncertain — results are sensitive to it.

## 🔗 Relation to OpenSees

A `forceBeamColumn` with an inline `HingeRadau` specification:

```tcl
element forceBeamColumn $eleTag $iNode $jNode $transfTag \
        HingeRadau $secTagI $lpI $secTagJ $lpJ $secTagC -mass $massDens
```

- `$secTagI` / `$secTagJ` — auto-generated elastic sections for the hinge zones. Released
  DOFs have their stiffness scaled by $$10^{-6}$$.
- `$lpI` / `$lpJ` — the **absolute** hinge lengths, computed as `ratio × L` from the LpI/LpJ
  inputs.
- `$secTagC` — the interior elastic section, i.e. the **Section** input.
- `$massDens` — mass per unit length, from the section area times the material density.
- With offsets, `$transfTag` carries them as `-jntOffset`, as on a
  [ForceBeamColumn](force-beam-column.md#relation-to-opensees).

The mapping from the release booleans to the softened section property is:

| Release input | Section property scaled |
| --- | --- |
| `Tx` | Area |
| `Ty` | AlphaY |
| `Tz` | AlphaZ |
| `Rx` | J |
| `Ry` | Iyy |
| `Rz` | Izz |
