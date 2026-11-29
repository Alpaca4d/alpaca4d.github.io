# 🎛️ Sections

A **section** pairs a geometry with a [material](../materials/README.md) and hands the
resulting stiffness properties to an element.

Beam sections are **uniaxial**: they take a [Uniaxial](../materials/Uniaxial.md) material and
reduce to an area, two second moments, a torsion constant and two shear factors. Shell
sections are **multi-dimensional**: they take an [nD](../materials/ND.md) material and a
thickness, or a stack of them.

## Components in this tab

| Component | Nickname | For | Defined by |
| --- | --- | --- | --- |
| [Rectangular](rectangular.md) | `RectangleCS` | Beams | Width, Height |
| [Circular](circular.md) | `CircleCS` | Beams | Diameter, Thickness (0 = solid) |
| [Rectangular Hollow](rectangular-hollow.md) | `RectangleHollowCS` | Beams | Width, Height, Web, two flange thicknesses |
| [I Section](h-section.md) | `I Section` | Beams | Height, two flange widths and thicknesses, Web |
| [Double L-Angle](double-angle.md) | `2L` | Beams | Height, Width, Thickness, Gap |
| [Generic Section](parametric-cross-section.md) | `Generic Section` | Beams | A, Izz, Iyy, J, AlphaY, AlphaZ entered directly |
| [Steel Section Library](library.md) | `Section Library` | Beams | A catalogue name — IPE200, HEA300, and 600 more |
| [Reinforced Concrete Section](concrete-section.md) | `Concrete Section` | Beams | A rectangle, circle or T, its bars and stirrups as callouts — `3Ø16`, `Ø8/200` — and its class |
| [Plate Fiber Section](plate-fiber.md) | `PFS` | Shells | Thickness |
| [Layered Shell Section](layered-shell.md) | `Layered Shell` | Shells | A material and a thickness for each layer |

## Choosing a section

| You know | Use |
| --- | --- |
| A catalogue steel profile by name | **Steel Section Library** |
| A reinforced concrete beam or column, to check to Eurocode 2 | **Concrete Section** — example: [Concrete Frame](https://alpaca4d.github.io/examples/concrete-frame/) |
| The dimensions of a parametric profile | the matching parametric component |
| Only the stiffness properties — a homogenised deck, a section computed elsewhere | **Generic Section** |
| A shell thickness | **Plate Fiber Section** |
| A shell of several materials through its thickness, or one that yields | **Layered Shell Section** |

{% hint style="info" %}
All parametric beam sections reduce to the same OpenSees command — `section Elastic` — with
`A`, `Izz`, `Iyy`, `J`, `AlphaY` and `AlphaZ` computed from the dimensions. They differ in
how you describe the geometry and in what [Model View](../visualisation/model-view.md) draws
when extruded preview is on.

For a genuinely non-linear section, build a fibre section instead:
[Fiber Section](../moment-curvature/fiber-section.md).
{% endhint %}

## Local axes

`Izz` is bending about the local *z* axis; `Iyy` is bending about the local *y* axis. The
orientation of those axes on a beam comes from the **ZAxis** input of the
[ForceBeamColumn](../elements/force-beam-column.md) component, not from the section.

A section's depth — the height of a rectangle, an I or a hollow section — is laid along local
*y*, so `Izz` is the strong axis and gravity on a floor beam shows up as `Vy` and `Mz`. Left
without a **ZAxis**, a beam gets local *y* pointing up, so its sections stand the right way up;
a vertical member gets local *y* along global X.
