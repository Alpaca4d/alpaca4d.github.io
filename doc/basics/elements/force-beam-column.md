# Force Beam Column

A **force beam column** is a frame element with a force-based (flexibility) formulation.
The section response is integrated along the member, so the element captures the real
distribution of curvature along the span rather than assuming a shape function for it.

## 🔧 Grasshopper component

`ForceBeamColumn (Alpaca4d)` — **Alpaca4d ▸ 02_Element**

<figure><img src="../../.gitbook/assets/components/forcebeamcolumn.png" alt="ForceBeamColumn component" width="393"><figcaption></figcaption></figure>

<figure><img src="../../.gitbook/assets/components/forcebeamcolumn-open.png" alt="ForceBeamColumn component with every menu open" width="393"><figcaption><p>With every menu open</p></figcaption></figure>

A switcher component. The **Element Type** menu selects the unit:

- **ForceBeamColumn** — a plain force-based beam, described here.
- **WithHinges** — the same element with plastic hinge zones at the ends, described in
  [Beam With Hinges](beam-with-hinges.md).
- **Truss** — a bar that carries axial force only: in tension and compression, or in one of the
  two. Its inputs are below.

### Inputs — ForceBeamColumn

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| Line | `Line` | Curve | — | Centreline of the element, in `m`. |
| Section | `Section` | Section | — | Cross-section, from any of the [Sections](../sections/README.md) components, or a [Fiber Section](../moment-curvature/fiber-section.md) for a beam that yields where its fibres do. Carries the material, and with it the mass density. |
| GeometricTransformation | `GeomTransf` | Text | Linear | **Linear**, **PDelta** or **Corotational**, typed or from a Value List, which fills itself with the three. Built on the line and `ZAxis`. **Corotational** follows the beam however far it moves and turns. A transformation made in code is taken as it is. |
| ZAxis | `ZAxis` | Vector | horizontal | Local *z* axis of the element. If left empty it is horizontal, so local *y* — the depth of an I-section, the height of a rectangle — points as near straight up as the beam allows, and gravity bends a floor beam about its strong axis (`Vy`, `Mz`). A vertical member gets local *y* along global X. |
| Colour | `Colour` | Colour | Alpaca4d beam colour | Display colour in the Rhino viewport. |
| ElementId | `ElementId` | Text | *(empty)* | A name to find the element's results by. Several elements can share one. Optional free text: one name over twenty curves labels all twenty, and asking for it returns all twenty. Give a list to name them apart. |
| AreaFactor | `×A` | Number | `1` | In the **Modifiers** menu. Factor on the section's area, so its axial stiffness EA, in the analysis. Its mass stays. Above 0. |
| ShearYFactor | `×Avy` | Number | `1` | In the **Modifiers** menu. Factor on the shear area along local *y*. A section with no shear areas is rigid in shear, and the factor changes nothing: a remark says so. |
| ShearZFactor | `×Avz` | Number | `1` | In the **Modifiers** menu. Factor on the shear area along local *z*. As ShearYFactor. |
| IyyFactor | `×Iyy` | Number | `1` | In the **Modifiers** menu. Factor on $$I_{yy}$$, bending about local *y*: 0.35 for a cracked concrete beam, 0.7 for a column (ACI 318). |
| IzzFactor | `×Izz` | Number | `1` | In the **Modifiers** menu. Factor on $$I_{zz}$$, bending about local *z*, the strong axis of a floor beam: 0.35 for a cracked concrete beam, 0.7 for a column (ACI 318). |
| JFactor | `×J` | Number | `1` | In the **Modifiers** menu. Factor on $$J$$, the torsion constant. A small one, as 0.01, for a member that should carry next to no torsion. |
| MassFactor | `×Mass` | Number | `1` | In the **Modifiers** menu. Factor on the beam's mass and self-weight; its stiffness stays. 0 makes it weightless. 0 or more. |
| Offset | `Offset` | Vector | *(none)* | In the **Offsets** menu. Moves the beam's start off its node [m], in OffsetAxes; its end too when EndOffset is empty. |
| EndOffset | `EndOffset` | Vector | Offset | In the **Offsets** menu. Moves the beam's end off its node [m], in OffsetAxes. Along local *x*, Offset and EndOffset make rigid zones. |
| OffsetAxes | `Axes` | Text | Global | In the **Offsets** menu. **Global**, or **Local**: Offset and EndOffset in the beam's own axes, *x* along it, *y* its depth, *z* across. Typed, or from a Value List, which fills itself. |
| InsertionPoint | `Insertion` | Text | Centroid | In the **Offsets** menu. The point of the section on the line between the nodes: **Top** for a beam hung under a slab, **Bottom** for a purlin on a rafter; **Left**, **Right** and the four corners too. Typed, or from a Value List. |

**Linear** is the small-displacement beam. **PDelta** adds what an axial force does to a member
that leans: a frame swaying under its own weight. **Corotational** follows the member however far
it moves and turns: a girder swinging on a crane hook, a plank that bends right round. It needs a
non-linear analysis: the **Newton** algorithm, and the load in several steps when the movement is
large.

### Inputs — Truss

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| Line | `Line` | Curve | — | One bar per line, in `m`. Its two ends become nodes. It must be straight: anything but a line is an error. |
| Section | `Section` | Section | — | The bar's area and material: any beam section, a tube from Section Library included. Its shape only draws the bar. |
| WorksIn | `WorksIn` | Text | `Both` | `Both`, `Tension` or `Compression`: which way the bar carries load. A tension-only bar goes slack when pushed, a compression-only one lets go when pulled. Connect a **Value List** to pick from them. |
| Prestress | `Prestress` | Number | `0` | The axial force the bar starts with, in `kN`, tension positive. A cable needs it: straight and slack, it has no stiffness across its length. A tension-only bar takes zero or more, a compression-only one zero or less. |
| ZAxis | `ZAxis` | Vector | horizontal | Local *z* axis, squared off the bar. It only turns the section, for drawing and for the steel check; left empty it is horizontal, as on a beam. |
| Colour | `Colour` | Colour | Alpaca4d beam colour | Display colour in the Rhino viewport. |
| ElementId | `ElementId` | Text | *(empty)* | A name to find the element's results by. Several elements can share one. Optional free text: one name over twenty curves labels all twenty, and asking for it returns all twenty. Give a list to name them apart. |
| AreaFactor | `×A` | Number | `1` | In the **Modifiers** menu. Factor on the bar's area, so its axial stiffness EA, in the analysis. Its mass stays. Above 0. |
| MassFactor | `×Mass` | Number | `1` | In the **Modifiers** menu. Factor on the bar's mass and self-weight; its stiffness stays. 0 makes it weightless. 0 or more. |

A truss is always corotational, so it holds for large displacements too. A line load on it goes
to its two end nodes, half each. A tension-only or compression-only bar needs a non-linear
analysis to let go: the **Newton** algorithm, in several steps. In a transient analysis it takes
the [Damping](../analysis/damping.md), as the beams do.

### Modifiers

The **Modifiers** menu, folded under the component, holds factors on the section for this
element's analysis: plain number inputs, each `1` until changed, so a slider or a list wires into
each. They are how a code's cracked stiffness goes in: 0.35 on $$I_{yy}$$ and $$I_{zz}$$ of a
concrete beam, 0.7 of a column. They change the analysis only. The section itself stays as it is:
[Utilisation](../results/utilisation.md) checks the gross section, and
[Section Optimiser](../optimisation/section-optimiser.md) keeps the factors on the beam when it tries
another section. Several beams with one section and the same factors share one scaled section in
the model.

A [Fiber Section](../moment-curvature/fiber-section.md) takes no stiffness factors: its stiffness
comes from its fibres, so soften its materials instead. Its MassFactor works. A WithHinges beam
takes the same factors as a ForceBeamColumn, a Truss its AreaFactor and MassFactor.

### Offsets

The **Offsets** menu, folded under Modifiers, moves the beam off the line between its nodes. The beam
is analysed where it lies, joined to its nodes by rigid arms: a steel beam hung under a slab, a
purlin standing on a rafter, a column's face where a beam meets it.

- **InsertionPoint** puts a point of the section on the line between the nodes. A beam hung under a
  slab whose shells lie on the same nodes has its **Top** there, so the two bend together as a T. It
  follows the section: [Section Optimiser](../optimisation/section-optimiser.md) trying a deeper
  section hangs it lower. It needs a section with an outline; a Generic Section has none, so give
  its offsets as vectors.
- **Offset** and **EndOffset** move the start and the end further, in **Global** axes or in the
  beam's **Local** ones. Along local *x* they make rigid end zones: a beam that meets two columns 400
  mm wide takes `Offset` (0.2, 0, 0) and `EndOffset` (-0.2, 0, 0), Local, and bends over the clear
  span between their faces.

Loads along the beam and its self-weight act between its offset ends, and its forces are reported
there. [Node Forces](../results/node-forces.md) carries an end's force across its arm to the node.
[Model View](../visualisation/model-view.md) draws the beam where it lies, with a dark arm from each
node to it; on the deformed shape each arm turns with its node, as OpenSees moves it. A **Corotational** beam takes no offsets: OpenSees would drop them. A WithHinges beam
takes the same offsets; a Truss none. The [FEM-Design export](../utility/alpaca4d-to-femdesign.md)
leaves them out, with a warning.

### Outputs

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| Element | `Element` | Element | Beam element, to be connected to [Assemble](../assemble.md). |

## 📈 When to use it

**Use it when**

- You are modelling any line-like member: beams, columns, braces, truss bars.
- You want the spread of yielding along the member length to be captured.
- You need realistic curvature and rotation demands for pushover or seismic work: give it a
  [Fiber Section](../moment-curvature/fiber-section.md) (see [On a beam](../moment-curvature/fiber-section.md#on-a-beam))
  and push it with [Pushover Analysis](../analysis/pushover.md). WithHinges and Truss do not take
  one.

**Do not use it when**

- Inelasticity is confined to the member ends and you would rather control the hinge length
  explicitly → switch the unit to **WithHinges**.
- The member is really a surface or a solid → use [Shell](shell.md) or [Brick](brick.md).

## 🔗 Relation to OpenSees

The component writes a `geomTransf` - `Linear`, `PDelta` or `Corotational`, as GeomTransf says - and
a `forceBeamColumn`:

```tcl
geomTransf Linear $transfTag $zx $zy $zz
element forceBeamColumn $eleTag $iNode $jNode $transfTag NewtonCotes $secTag 5 -mass $massDens
```

- The integration is **Newton–Cotes with 5 points**, created automatically.
- `$secTag` comes from the **Section** input.
- `$massDens` is mass per unit length, from the section area times the material density, times
  MassFactor.
- With stiffness factors, `$secTag` is an elastic section of the section's values times the
  factors, written once for all the beams that share them:

  ```tcl
  section Elastic $secTag $E $A' $Izz' $Iyy' $G $J' $alphaY' $alphaZ'
  ```

  where $$A' = A \cdot$$ AreaFactor, $$I_{zz}' = I_{zz} \cdot$$ IzzFactor, and so on, and the shear
  shape factors are scaled so that the shear areas are the section's times ShearYFactor and
  ShearZFactor. A truss writes its area times AreaFactor.
- With offsets, the transformation carries them, in global axes, from each node to its end of the
  beam:

  ```tcl
  geomTransf Linear $transfTag $zx $zy $zz -jntOffset $dXi $dYi $dZi $dXj $dYj $dZj
  ```
- Transformation and integration tags are numbered automatically per element.
