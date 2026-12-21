# Reinforced Concrete Section

A reinforced concrete beam or column section — a rectangle, a circle or a T — with its bars and
stirrups written as a drawing calls them out: `3Ø16`, `2Ø16+1Ø12`, `Ø8/200`. The analysis sees an
elastic section of gross concrete; [Utilisation](../results/utilisation.md)'s **Concrete** type
checks the reinforcement to EN 1992-1-1, and [Model View](../visualisation/model-view.md) draws it
inside the concrete.

A switcher with a type per shape, picked in the **Shape** drop-down under it.

## 🔧 Grasshopper component

`Reinforced Concrete Section (Alpaca4d)` — **Alpaca4d ▸ 01_Section**

<figure><img src="../../.gitbook/assets/components/reinforced-concrete-section.png" alt="Concrete Section component" width="333"><figcaption></figcaption></figure>

<figure><img src="../../.gitbook/assets/components/reinforced-concrete-section-open.png" alt="Concrete Section component with every menu open" width="333"><figcaption><p>With every menu open</p></figcaption></figure>

### Inputs — Rectangle

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| Width | `Width` | Number | `0.30` | Width, along the local *z* axis, in `m`. |
| Height | `Height` | Number | `0.50` | Height, along the local *y* axis, in `m`: up on a horizontal beam. |
| Top | `Top` | Text | `2Ø16` | Bars along the top face (+*y*), corners included, as `3Ø16` or `2Ø16+1Ø12`. Empty for none. The first group of a callout takes the corners and fills inwards from both ends, so `3Ø16+2Ø12` reads 16, 12, 16, 12, 16. |
| Bottom | `Bottom` | Text | `3Ø16` | Bars along the bottom face (−*y*), corners included. As **Top**. |
| Sides | `Sides` | Text | *(empty)* | In the **Bars** menu. Bars on each side face, between the top and bottom rows, evenly spaced: `1Ø12` is one on each side. |
| Stirrups | `Stirrups` | Text | `Ø8/200` | In the **Bars** menu. Stirrup diameter and spacing in mm. Empty for none. |
| Legs | `Legs` | Integer (list) | `2` | In the **Bars** menu. Stirrup legs crossing each direction of shear: one value for both, or two — legs along the Height (they carry $$V_y$$), then legs along the Width (they carry $$V_z$$). |

### Inputs — Circle

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| Diameter | `Diameter` | Number | `0.40` | Diameter, in `m`. |
| Bars | `Bars` | Text | `6Ø16` | Bars evenly round, the first on +*y*, as `6Ø16`; several sizes take turns round the circle. A column has at least 6 (9.5.2(4)). |
| Stirrups | `Stirrups` | Text | `Ø8/200` | Hoop diameter and spacing, or a spiral's pitch, in mm. |

### Inputs — T

The flange is on top (+*y*). For an inverted T, turn the beam over with its **ZAxis**.

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| Height | `Height` | Number | `0.60` | Overall height, along local *y*, in `m`. |
| Web | `Web` | Number | `0.30` | Web width, along local *z*, in `m`. |
| FlangeWidth | `FlangeWidth` | Number | `1.00` | Flange width, in `m`. |
| FlangeThickness | `FlangeThickness` | Number | `0.15` | Flange thickness, in `m`. |
| Top | `Top` | Text | `2Ø16` | Bars along the top of the web, corners included. |
| Bottom | `Bottom` | Text | `3Ø16` | Bars along the bottom of the web, corners included. |
| Flange | `Flange` | Text | *(empty)* | In the **Bars** menu. More top bars in each overhang of the flange, evenly spaced, the outermost a cover from the tip: tension over a support may spread across the flange (9.2.1.2(2)). |
| Sides | `Sides` | Text | *(empty)* | In the **Bars** menu. Bars on each side of the web, between the top and bottom rows. |
| Stirrups | `Stirrups` | Text | `Ø8/200` | In the **Bars** menu. Stirrups round the web, in mm. |
| Legs | `Legs` | Integer (list) | `2` | In the **Bars** menu. As for a rectangle. |

### Design menu (all types)

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| Concrete | `Concrete` | Text or material | `C30/37` | Strength class of EN 1992-1-1 Table 3.1, C12/15 to C90/105, C28/35 or C32/40, or a concrete from [Material Library Elastic](../materials/MaterialDatabase.md). A class gives the analysis $$E_{cm}$$ of Table 3.1; a material gives its own $$E$$, $$G$$ and density, and its name the class. |
| Steel | `Steel` | Text or material | `B500B` | Reinforcement grade: B, then $$f_{yk}$$ in N/mm², then ductility class A, B or C (Annex C), as `B500B` or `B450C`; or a **Reinforcement** material from Material Library Elastic. |
| Cover | `Cover` | Number | `30` | Nominal cover $$c_{nom}$$ to the stirrup, in mm. A corner bar's centre is $$c_{nom} + \varnothing_\text{stirrup} + \varnothing/2$$ from each face. |
| SectionName | `SecName` | Text | *(empty)* | Label for the section. Shown by Model View when section names are on. |
| Colour | `Colour` | Colour | *(empty)* | The colour the section is drawn in when Model View colours by section. Display only. |

### Outputs

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| Section | `Section` | Section | Beam section, for a [ForceBeamColumn](../elements/force-beam-column.md): elastic in the analysis, reinforced in the check. A Panel shows it as a drawing calls it out: `300×500 C30/37 B500B · top 2Ø16 · bottom 3Ø16 · Ø8/200, 2 legs · cover 30`. |
| As | `As` | Number | In the **Design** menu. Area of the longitudinal bars, in `cm²`. |
| ρ | `ρ` | Number | In the **Design** menu. $$A_s/A_c$$, in `%`. |
| Asw | `Asw` | Number (list) | In the **Design** menu. Stirrup area per metre, in `cm²/m`: for $$V_y$$, then for $$V_z$$. |
| Drawing | `Drawing` | Curve (list) | In the **Design** menu. The outline, the stirrup and every bar in the section's own plane: X along local *z*, Y along local *y*. |

{% hint style="warning" %}
**It warns when the bars do not fit.** Bars closer than $$\max(\varnothing, 20\ \text{mm})$$ get a warning
(8.2(2); the aggregate's $$d_g + 5\ \text{mm}$$ is yours to check), and so does a cover under the
stirrup's diameter, or a cover to the bars under theirs (4.4.1.2(3)). A callout that does not read,
or a grade it does not know, is an error that says what to write.
{% endhint %}

Callouts take what people type for Ø: `3x16`, `3φ16`, `3 Ø 16`, `3d16`, and `Ø8@200` or `8/200`
for stirrups. Diameters, spacing and cover are in mm; the section's sizes, like every other
section's, in m.

## 🧱 Reinforcement along a member

A section has one layout. For more steel over the supports than in the span, make one Concrete
Section for each layout and give each to its own pieces of the beam, with
[ForceBeamColumn](../elements/force-beam-column.md). The check finds the members by itself — beams
in line, kinked by less than 10°, are one member, as for the buckling lengths — and uses them for
its column check: the buckling length, the end moments, where along the member each piece lies.

## 📈 When to use it

**Use it when**

- The beams and columns are reinforced concrete, and you want a first check of them to Eurocode 2.
- You want the reinforcement to read like a drawing, and to change it from a slider and a text.
- You want the bars each piece needs: give the [Section Optimiser](../optimisation/section-optimiser.md)
  a ladder of Concrete Sections of one size, the bars growing down the list.

**Do not use it when**

- The section should crack and yield in the analysis — Pushover, Moment Curvature, Interaction
  Domain → turn it into a fibre section with
  [Fiber Section from Concrete](../moment-curvature/fiber-section-from-concrete.md).
- The member is a slab or a wall → a [shell section](README.md).

## Example

[Concrete Frame](https://alpaca4d.github.io/examples/concrete-frame/): two storeys of reinforced
concrete, each main beam in pieces with sections of their own, checked over three ULS combinations.

## 🔗 Relation to OpenSees

```tcl
section Elastic $secTag $Ecm $A $Izz $Iyy $G $J $alphaY $alphaZ
```

Gross concrete, the bars left out of the stiffness. `Ecm` is the class's, from Table 3.1 (C30/37:
33 GPa), and `G = Ecm / 2.4` ($$\nu = 0.2$$, 3.1.3(4)); the own weight is 2 500 kg/m³. A T's `A`, `Izz`
and `Iyy` are about its centroid, and its outline and bars are drawn about it too. OpenSees never
sees the bars or the stirrups.
