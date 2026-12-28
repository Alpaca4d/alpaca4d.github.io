# Shell

**Shell elements** carry both in-plane (membrane) and out-of-plane (bending, shear) actions,
and are the right choice for anything thin relative to its other two dimensions — slabs,
walls, plates, folded plates, roofs, tanks.

Alpaca4d uses the ASDShell family from ASDEA:

- `ASDShellQ4` — 4-node quadrilateral.
- `ASDShellT3` — 3-node triangle.

## 🔧 Grasshopper component

`ASD Shell (Alpaca4d)` — **Alpaca4d ▸ 02_Element**

<figure><img src="../../.gitbook/assets/components/asd-shell.png" alt="ASDQ4/ASDT3 component" width="453"><figcaption></figcaption></figure>

<figure><img src="../../.gitbook/assets/components/asd-shell-open.png" alt="ASDQ4/ASDT3 component with every menu open" width="453"><figcaption><p>With every menu open</p></figcaption></figure>

One component covers both element types. The mesh is exploded into single faces, and each
face becomes one element: 4 vertices → `ASDShellQ4`, 3 vertices → `ASDShellT3`.

### Inputs

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| Mesh | `Mesh` | Mesh | — | Surface mesh, in `m`. Quads and triangles may be mixed. |
| Section | `Section` | Section | — | Shell section — a [Plate Fiber Section](../sections/plate-fiber.md), which carries the thickness and an [nD material](../materials/ND.md), or a [Layered Shell Section](../sections/layered-shell.md), a stack of them. |
| Colour | `Colour` | Colour | Alpaca4d shell colour | Display colour in the Rhino viewport. |
| Local X Axis | `LocalX` | Vector | element default | Direction the element's local *x* axis is aligned to. Sets the axes that [Shell Forces](../results/shell-forces.md) are reported in. It is flattened onto each face, so it only has to point roughly the right way, but not along the shell's normal: within 1° of the normal of any face is an error that names those faces. Leave empty to let OpenSees pick per face: node 1 to 2 on a triangle, and on a quad the line joining the midpoints of sides 2-3 and 4-1, which is the first edge only on a parallelogram. Turn **Local Axes** on in [Model View](../visualisation/model-view.md) to see what each face ended up with. Needs an OpenSees build that supports `-local` on the ASD shells: older ones, 3.5.1 among them, ignore it without saying so, and each face keeps its default. |
| Is Corotational | `IsCorotational` | Boolean | `false` | Use the corotational formulation, for large displacements and rotations. It makes the analysis slower: leave it off for small displacements. |
| ElementId | `ElementId` | Text | *(empty)* | A name to find the element's results by. Several elements can share one. Optional free text, which [Mesh Load](../loads/shell-load.md) can also load them by. Every face of the mesh takes it, so a whole slab is one group and asking for the name returns all of it. To name parts apart, give them as separate meshes with a list of names, one per mesh. |
| MembraneFactor | `×Membrane` | Number | `1` | In the **Modifiers** menu. Factor on the stiffness in the shell's plane. Only for a Plate Fiber Section of an Elastic Isotropic material. Above 0. |
| BendingFactor | `×Bending` | Number | `1` | In the **Modifiers** menu. Factor on bending and transverse shear: 0.25 for a cracked slab, 0.35 for a cracked wall, 0.7 for an uncracked one (ACI 318). [Shell Stresses](../results/shell-stresses.md) then has none for these shells. Above 0. |
| MassFactor | `×Mass` | Number | `1` | In the **Modifiers** menu. Factor on the shells' mass and self-weight; their stiffness stays. 0 makes them weightless. 0 or more. |
| Offset | `Offset` | Number | `0` | In the **Offsets** menu. Moves the shells along their local *z*, each face's normal, beyond InsertionPoint [m]. On a Plate Fiber or Layered Shell section. |
| InsertionPoint | `Insertion` | Text | Middle | In the **Offsets** menu. **Middle**, **Top** or **Bottom**: the face of the shells on their nodes. **Bottom** for a slab laid on its beams, **Top** for one hung. Typed, or from a Value List, which fills itself. |

{% hint style="info" %}
Set **Local X Axis** on any model where you intend to read `pxx`, `myy` and the rest. Without
it each face orients itself independently, and the per-face results are no longer comparable
across the mesh.
{% endhint %}

{% hint style="warning" %}
**The Local X Axis cannot stand square to the shell.** It is flattened onto each face, and along a
face's normal nothing is left to flatten: OpenSees stops at Run Analysis with only *Analysis
Failed* to show for it, and a vector a hair off the normal gives an axis that turns with every tilt
of the face. So ASD Shell turns away a Local X within 1° of the normal of any face and lists the
faces, counting from 0. On a horizontal slab give a horizontal vector, not Z. On a curved shell,
pick one that no face stands square to: a cylinder's own axis, or a horizontal vector on a dome
that stops short of vertical. A shell whose faces turn to face every way has no such vector, so
split it and give each part its own.
{% endhint %}

### Modifiers

The **Modifiers** menu, folded under the component, holds factors on the section for these
shells' analysis: plain number inputs, each `1` until changed, so a slider or a list wires into
each. They are how a code's cracked stiffness goes in: 0.25 on the bending of a concrete slab.
They change the analysis only; the section stays as it is.

A Membrane or Bending factor needs a [Plate Fiber Section](../sections/plate-fiber.md) of an
[Elastic Isotropic](../materials/ND.md) material: the shells are then analysed on an elastic
section of the same thickness, whose membrane and bending stiffness are the section's times the
factors. It has no fibres, so [Shell Stresses](../results/shell-stresses.md) has no stresses
through the thickness for these shells, and says so; [Shell Forces](../results/shell-forces.md)
gives their forces and moments as usual. A Layered Shell Section, or another material, takes no
stiffness factor. MassFactor alone keeps the section's fibres, and its stresses with them.

To soften part of a slab, give that part as a mesh of its own with its factors: a second ASD
Shell, or a list of meshes with a list of factors.

### Offsets

The **Offsets** menu, folded under Modifiers, moves the shells off their nodes along their local *z*,
the normal of each face. They are analysed where they lie, joined to their nodes rigidly, as a plate
is through its thickness.

- **InsertionPoint** puts a face of the shells on their nodes. A slab laid on steel beams has its
  **Bottom** there, and the beams their **Top** (see [ForceBeamColumn](force-beam-column.md#offsets)):
  the two share the nodes and bend together as a T.
- **Offset** moves them further along local *z*: with **Bottom** and half a rib's depth, a slab lies
  on a rib whose axis is on the nodes.

Give the mesh its faces' normals the way the slab's top faces: **Top** and **Bottom** follow them.
It works on a [Plate Fiber Section](../sections/plate-fiber.md) and a
[Layered Shell Section](../sections/layered-shell.md), with the Modifiers too.
[Shell Forces](../results/shell-forces.md) gives the moments about the shells' middle, so they read
as without an offset, and [Shell Stresses](../results/shell-stresses.md) the stresses at their own
top, middle and bottom. [Model View](../visualisation/model-view.md) draws them where they lie, the
loads on them too, and on the deformed shape turns them with their nodes. The [FEM-Design export](../utility/alpaca4d-to-femdesign.md) leaves the offset
out, with a warning.

### Outputs

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| Element | `Element` | Element (list) | The shell elements, one per mesh face, to be connected to [Assemble](../assemble.md). They are on the branch their mesh came from, as beams are on their line's, so shells and beams wire into Assemble together without flattening. |

## 📈 When to use it

**Use it when**

- You are modelling slabs, walls, plates, shells or other thin surfaces.
- Membrane and bending actions both matter — floor diaphragms, shear walls, tanks.
- A solid model would be unnecessarily heavy but a beam model is too coarse.

**Do not use it when**

- The body is genuinely volumetric → use [Brick](brick.md) or
  [Ten Node Tetrahedron](ten-node-tetrahedron.md).
- The behaviour is member-like → use [ForceBeamColumn](force-beam-column.md).

## 🔗 Relation to OpenSees

```tcl
element ASDShellQ4 $eleTag $n1 $n2 $n3 $n4 $secTag <-corotational> <-local $x $y $z>
element ASDShellT3 $eleTag $n1 $n2 $n3      $secTag <-corotational> <-local $x $y $z>
```

- Node tags come from the mesh face vertices, matched to model nodes by the
  [Assemble](../assemble.md) tolerance.
- `$secTag` is the **Section** input.
- `-corotational` is emitted when **Is Corotational** is `true`.
- `-local` is emitted only when **Local X Axis** is supplied.
- With a MembraneFactor or BendingFactor, `$secTag` is an elastic section written in place of the
  Plate Fiber Section, once for all the shells that share it and their factors:

  ```tcl
  section ElasticMembranePlateSection $secTag $E' $nu $h $rho' $Ep_mod
  ```

  where $$E' = E \cdot$$ MembraneFactor, $$\rho' = \rho \cdot$$ MassFactor and `$Ep_mod` is
  BendingFactor / MembraneFactor. `Ep_mod` scales bending and transverse shear against the
  membrane, so they are the section's times BendingFactor. The shear correction is 5/6, as on the
  Plate Fiber Section, so at factors of 1 the two give the same stiffness.
- OpenSees has no offset for a shell, so a shell with one is written on a layered section: its own
  layers moved by $$e$$ along local *z*, the stack centred on the nodes, and layers of a material of
  no stiffness and no mass filling the rest:

  ```tcl
  nDMaterial ElasticIsotropic $voidTag 0 0 0
  section LayeredShell $secTag $n $voidTag $t0 $matTag $t1 $voidTag $t2 ...
  ```

  A Plate Fiber Section becomes five layers at its five integration points, each as thick as its
  weight, of a copy of its material whose transverse shear is 5/6 of its own: the same stiffness as
  the Plate Fiber Section, to the digit. A Layered Shell Section keeps its layers, and the factors'
  elastic section becomes two layers of the same membrane and bending stiffness.
