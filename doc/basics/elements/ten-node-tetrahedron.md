# Ten Node Tetrahedron

The **ten node tetrahedron** is the quadratic 3D solid element: the four corners of a
tetrahedron plus a node at the middle of each of its six edges. Its strain varies linearly
through it, so it can bend, where the linear four node tetrahedron, with one constant strain,
locks up. It is the element to use for volumes that only mesh into tetrahedra.

It is made from a 4-vertex mesh per tetrahedron. The six edge nodes are added for you at the edge
midpoints.

It replaces the Four Node Tetrahedron component.

{% hint style="warning" %}
**It needs an OpenSees newer than 3.8.0.** In OpenSees 3.8.0 and earlier the element
integrates over a sixth of its volume, so it comes out **six times too soft** (and six times too
light), and reading its stresses corrupts memory. The fixes are in OpenSees pull request
#1833, merged into the master branch on 16 October 2026. Use an OpenSees built from master
since then, or a release after 3.8.0. On an older one, Run Analysis stops with a message
saying so; it does not hand back wrong numbers.
{% endhint %}

## 🔧 Grasshopper component

`TenNodeTetrahedron (Alpaca4d)` — **Alpaca4d ▸ 02_Element**

<figure><img src="../../.gitbook/assets/components/tennodetetrahedron.png" alt="Ten Node Tetrahedron component" width="378"><figcaption></figcaption></figure>

Constructs one quadratic tetrahedral element from one 4-vertex mesh.

### Inputs

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| Mesh | `Mesh` | Mesh | — | Tetrahedral mesh with **4 vertices**, its corners, in `m`. The corners are put in OpenSees order and checked for a positive Jacobian; the edge nodes are added at the midpoints. |
| Material | `Material` | Material | — | An [nD material](../materials/ND.md). |
| Colour | `Colour` | Colour | Alpaca4d brick colour | Display colour in the Rhino viewport. |
| ElementId | `ElementId` | Text | *(empty)* | A name to find the element's results by. Several elements can share one. Optional free text: one name over twenty meshes labels all twenty, and asking for it returns all twenty. Give a list to name them apart. |

### Outputs

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| Element | `Element` | Element | Tetrahedral element, to be connected to [Assemble](../assemble.md). |
| Points | `Points` | Point (list) | The element's ten nodes: the four corners, then the middles of edges 1-2, 2-3, 3-1, 1-4, 2-4 and 3-4. |

### Supports and point loads go on nodes

A [Support](support.md) holds the one node at its point. A face supported only at its mesh
vertices is held at its corners and **free at the edge nodes between them**, and bulges there.
Support the edge nodes too: take the points from **Points**, keep the ones on the supported
face, and remove duplicates. [Assemble](../assemble.md) warns when it finds an edge node
between two supported corners with no support of its own.

## 📈 When to use it

**Use it when**

- The volume cannot be meshed into hexahedra, which is most geometry not drawn with bricking
  in mind.
- The solid bends: a cantilever 10 × 1 × 1 cut into 60 tetrahedra deflects 0.4018 against
  beam theory's 0.4024 with ten node elements, and 0.098 with four node ones, a quarter of it.

**Do not use it when**

- A hexahedral mesh is available and coarse is good enough → [SSP Brick](brick.md) is cheaper.
- The body is thin → use [Shell](shell.md).

**Examples:** [Spot the Cow](#spot-the-cow) and [The Rebellious Slave](#the-rebellious-slave), at
the end of this page, bring tetrahedral meshes from a mesher into Grasshopper; the [Femur](#femur)
makes its own with [Mesh Solid](../utility/mesh-solid.md). They stand under their own weight, a
point force and in vibration.

## 📊 Results

[Brick Stresses](../results/brick-stresses.md) gives one value per element: the mean of its four
integration points, which is the stress at its centre. [Model View](../visualisation/model-view.md)
draws how the stress varies across each element, from the four points read back to its nodes.

Its own weight ([Gravity Load](../loads/gravity.md)) is shared among the nodes the way the
element itself shares a body force: −1/20 of the element's weight on each corner and 1/5 on
each edge node. The total is the weight.

## 🔗 Relation to OpenSees

```tcl
element TenNodeTetrahedronStd $eleTag $n1 $n2 $n3 $n4 $n5 $n6 $n7 $n8 $n9 $n10 $matTag $bx $by $bz
```

- `$n1 … $n4` are the corners, `$n5 … $n10` the edge nodes on 1-2, 2-3, 3-1, 1-4, 2-4, 3-4.
  `TenNodeTetrahedronStd` takes them in that standard order; plain `TenNodeTetrahedron` has
  `$n9` and `$n10` the other way round.
- `$matTag` is the **Material** input.
- Body forces are not exposed by the component; use [Gravity Load](../loads/gravity.md) for
  self-weight.

Tetrahedron nodes have **3 DOF**.

## Examples

Three solids in tetrahedra: two meshed outside Grasshopper and brought in, and the femur filled by
[Mesh Solid](../utility/mesh-solid.md) in the definition. Download a definition from the link under
its picture. Each needs an OpenSees newer than 3.8.0, as the warning at the top of this
page explains; with 3.8.0 the analysis stops and says so.

### Spot the Cow

<figure><img src="https://raw.githubusercontent.com/Alpaca4d/alpaca4d.github.io/refs/heads/main/doc/basics/elements/ten-node-tetrahedron/spot-the-cow/spot-the-cow.png" alt="Spot the cow in ten node tetrahedra, coloured by vertical stress: the legs in compression, the top of the neck in tension"><figcaption></figcaption></figure>

[spot-the-cow](https://raw.githubusercontent.com/Alpaca4d/alpaca4d.github.io/main/doc/basics/elements/ten-node-tetrahedron/spot-the-cow/spot-the-cow.gh)

The same in C#: [spot-the-cow-csharp.zip](https://alpaca4d.github.io/examples/spot-the-cow/spot-the-cow-csharp.zip)

A solid concrete cow, 2.4 m long, standing on its four hooves under its own weight, in 5 030 Ten
Node Tetrahedra. It shows how to bring a tetrahedral mesh into Grasshopper, how to hold a solid on
the ground, and how to read the stress inside it. Spot is Keenan Crane's cow, a mesh used
throughout geometry processing.

#### The model

| Group | What it does |
| --- | --- |
| 1 - Spot the cow in tetrahedra | The tetrahedra as a mesher writes them: **Nodes**, the 1 431 corner points, and **Tetrahedra**, four node numbers per tetrahedron, one branch each. **List Item** picks each tetrahedron's corners and **Construct Mesh** makes them into a four vertex mesh. |
| 2 - Concrete, and Ten Node Tetrahedra | An [nD](../materials/ND.md) Elastic Isotropic material, C30/37, with its density, and a Ten Node Tetrahedron for each mesh. |
| 3 - Pinned at every node on the ground | Every element's ten nodes from its **Points** output, in one list; those below 1 mm, once each, held in X, Y and Z by a [Support](support.md). |
| 4 - Its own weight | [Gravity](../loads/gravity.md), in a [Load Pattern](../loads/load-pattern.md). |
| 5 - Assemble Model | [Assemble](../assemble.md), and [Model View](../visualisation/model-view.md) to see the elements and the supports. |
| 6 - Solve, and the vertical stress | [Run Analysis](../analysis/run-analysis.md), and [Model View](../visualisation/model-view.md) on Brick stresses, σ33, over a **Range** of -0.15 to 0.15 MPa, with its [Legend](../visualisation/legend.md). |

#### Tetrahedra from a mesher

[Mesh Solid](../utility/mesh-solid.md) fills a closed Brep or a closed mesh with tetrahedra in the
definition, as the [Femur](#femur) does. Tetrahedra made by another mesher come in as it hands them
out: a list of points, and four point numbers per tetrahedron, counted from 0. Ten Node Tetrahedron takes a four
vertex mesh, puts the corners in the order OpenSees wants, and adds a node in the middle of each
edge. The four mesh faces do not matter: any four that close the mesh will do.

The same two lists come out of any tetrahedral mesher: a TetGen `.node` and `.ele`, the nodes and
the tetrahedra of a gmsh `.msh`. Paste or read yours into **Nodes** and **Tetrahedra**, and the rest
of the definition runs as it is. This cow was meshed with [gmsh](https://gmsh.info), by
`Tools/Examples/Solids/SpotTheCowMesh.py` in the Alpaca4d repository.

#### Holding a solid

As [Supports and point loads go on nodes](#supports-and-point-loads-go-on-nodes) explains, a
support holds only the node at its point. So the hooves are held at every node on the ground, taken
from **Points**, which gives each element's ten nodes, edge nodes included. **Cull Duplicates**
keeps each node once: a node is shared by the elements around it.

A solid node has no rotations, so a support on it holds translations only. The cow stands on
pinned points.

#### What it shows

The cow weighs 47.4 kN: 1.93 m³ of concrete at 2 500 kg/m³. The reactions add up to that.

| Where | Vertical stress |
| --- | --- |
| Legs, 20 cm up | -0.094 MPa |
| Body, 60 cm up | -0.024 MPa |
| Top of the neck, where the head hangs out past the front legs | +0.11 MPa |
| At the pinned nodes under the hooves | down to -1.4 MPa |

The legs check by hand. At 20 cm up their cross-section is 0.52 m² and carries the 45.7 kN of cow
above it: $$-45.7\ \text{kN} / 0.52\ \text{m}^2 = -0.089\ \text{MPa}$$, against -0.094 MPa in the model.

The stress under the hooves is not real. Holding a solid at its nodes makes a point support, and
the stress at a point support grows every time the mesh is refined. That is why **Range** is set to
$$\pm 0.15$$ MPa: fitted to everything drawn, the scale would stretch from -1.4 to +0.3 MPa and leave the
rest of the cow one colour. Clear Range to see all of it.

Tick another result in Model View's **Results** menu: Von Mises, or Displacement, at most 0.02 mm.

Spot by Keenan Crane, from his [3D model repository](https://www.cs.cmu.edu/~kmcrane/Projects/ModelRepository/),
dedicated to the public domain (CC0).

### Femur

<figure><img src="https://raw.githubusercontent.com/Alpaca4d/alpaca4d.github.io/refs/heads/main/doc/basics/elements/ten-node-tetrahedron/femur/femur.png" alt="A femur in tetrahedra Mesh Solid made, finer along its neck, coloured by its displacement under the hip force: the head moves 3.3 mm, the knee end not at all"><figcaption></figcaption></figure>

[femur](https://raw.githubusercontent.com/Alpaca4d/alpaca4d.github.io/main/doc/basics/elements/ten-node-tetrahedron/femur/femur.gh)

The same in C#: [femur-csharp.zip](https://alpaca4d.github.io/examples/femur/femur-csharp.zip)

A thigh bone, held at the knee, with the force of the hip on its head, in about 8 400 Ten Node
Tetrahedra that [Mesh Solid](../utility/mesh-solid.md) makes from its surface. The bone is the
Standardised Femur, the reference geometry for finite element studies of the femur. The example
shows how to fill a closed mesh with tetrahedra, finer where the bone bends most, how to hold one
end of a solid and load the other through a patch of nodes. Mesh Solid runs gmsh, which you
install yourself: see [Setup](../../setup.md#meshing-with-gmsh).

#### The model

| Group | What it does |
| --- | --- |
| 1 - The femur's surface, filled with tetrahedra | The bone's closed surface, 2 234 triangles, kept as **Surface nodes** and **Surface triangles**; **Construct Mesh** makes it a mesh. [Mesh Solid](../utility/mesh-solid.md) remeshes it and fills it with tetrahedra about 8 mm across, and 3 mm along the neck, where a [Mesh Refinement](../utility/mesh-refinement.md) on a **Line** from the middle of the head to the shaft asks. |
| 2 - Bone, and Ten Node Tetrahedra | An [nD](../materials/ND.md) Elastic Isotropic material: cortical bone, $$E = 17\ \text{GPa}$$, $$\nu = 0.3$$. |
| 3 - Held at the knee | Every element's ten nodes from its **Points** output; those in the bottom 2 cm, once each, held in X, Y and Z, as a bone potted in cement for a test. |
| 4 - The hip's force | The highest node is the top of the head. The force is shared equally among the nodes within 15 mm of it: **List Length** counts them and **Division** gives each its share of the 2 kN, as [Point Loads](../loads/point-load.md). |
| 5 - Assemble Model | [Assemble](../assemble.md), with a **Tolerance** of 0.0001 m (0.1 mm). The default, 1 cm, is larger than the tetrahedra and would weld their nodes together. [Model View](../visualisation/model-view.md) shows the supports and the loads. |
| 6 - Solve, and the displacement | [Run Analysis](../analysis/run-analysis.md), and [Model View](../visualisation/model-view.md) on Displacement, drawn 20 times larger, with its [Legend](../visualisation/legend.md). |
| 7 - Its modes | A [Natural Vibration Analysis](../analysis/natural-vibration.md) of the first six modes, and a [Model View](../visualisation/model-view.md) of the one **Step** picks. |

#### The load

When you walk, the hip pushes on the head of the femur with about two and a half times your weight.
For an 80 kg person that is 2 kN. Here it leans 13° from the shaft, pushing the head down and out:
(0.45, 0, -1.95) kN. Spread over the nodes within 15 mm of the top of the head, it does not punch
through a single node.

#### What it shows

The head moves 3.3 mm, mostly sideways. The shaft bends over the knee, as it does under the
eccentric load of the neck. The reactions at the knee balance the 2 kN exactly.

Group 7, a [Natural Vibration Analysis](../analysis/natural-vibration.md) and a second Model
View, shows the bone's modes. Move the **Step** slider to go through them. The first two are at
56 and 60 Hz.

Treat the numbers as an illustration, not as biomechanics. The bone is solid cortical bone all
through: the canal and the softer bone inside the ends are filled in, so this femur is stiffer than
a real one. Change **E** and the load in groups 2 and 4 to try your own.

#### The geometry

The Standardised Femur comes as IGES surfaces that do not close into a solid: its faces stand up
to a millimetre apart, and CAD will not sew them. `Tools/Examples/Solids/FemurMesh.py`, in the Alpaca4d
repository, rebuilds a closed surface from the outer faces with a signed distance and marching
cubes, and fills it with tetrahedra with [gmsh](https://gmsh.info). The definition keeps the outer
faces of those tetrahedra as the bone's surface, and Mesh Solid fills it again.

The [Standardised Femur](https://doi.org/10.15131/shef.data.3839766.v1) by Marco Viceconti,
University of Sheffield, licensed under [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/);
see Viceconti et al., *Journal of Biomechanics* 29 (1996), 1241. Here its outer surface was rebuilt
as a closed solid and meshed with tetrahedra.

### The Rebellious Slave

<figure><img src="https://raw.githubusercontent.com/Alpaca4d/alpaca4d.github.io/refs/heads/main/doc/basics/elements/ten-node-tetrahedron/rebellious-slave/rebellious-slave.png" alt="Michelangelo's Rebellious Slave in ten node tetrahedra, their edges drawn, coloured by its vertical stress under its own weight in iso-surfaces"><figcaption></figcaption></figure>

[rebellious-slave](https://raw.githubusercontent.com/Alpaca4d/alpaca4d.github.io/main/doc/basics/elements/ten-node-tetrahedron/rebellious-slave/rebellious-slave.gh)

The same in C#: [rebellious-slave-csharp.zip](https://alpaca4d.github.io/examples/rebellious-slave/rebellious-slave-csharp.zip)

Michelangelo's Rebellious Slave, 2.13 m of marble on its plinth, in 28 119 Ten Node Tetrahedra:
how its own weight comes down through it, and the ways it sways. Michelangelo carved it about 1513
for the tomb of Pope Julius II; it is in the Louvre. The example runs a static analysis under its own
weight and a [Natural Vibration](../analysis/natural-vibration.md) analysis on the same solid.

<figure><img src="https://raw.githubusercontent.com/Alpaca4d/alpaca4d.github.io/refs/heads/main/doc/basics/elements/ten-node-tetrahedron/rebellious-slave/rebellious-slave-mode-1.gif" alt="The statue swaying in its first mode"><figcaption><p>Its first mode, 49.8 Hz: forward and back, seen from its left.</p></figcaption></figure>

#### The model

| Group | What it does |
| --- | --- |
| 1 - The Rebellious Slave in tetrahedra | The tetrahedra as a mesher writes them: **Nodes**, the 8 406 corner points, and **Tetrahedra**, four node numbers per tetrahedron, one branch each. **List Item** and **Construct Mesh** make each into a four vertex mesh. See [Tetrahedra from a mesher](#tetrahedra-from-a-mesher). |
| 2 - Marble, and Ten Node Tetrahedra | An [nD](../materials/ND.md) Elastic Isotropic material: Carrara marble, $$E$$ 50 GPa, $$\nu$$ 0.25, 2 700 kg/m³. |
| 3 - Held at every node under the plinth | Every element's ten nodes from its **Points** output; those below 1 mm, once each, held in X, Y and Z by a [Support](support.md). |
| 4 - Its own weight | [Gravity Load](../loads/gravity.md) in a [Load Pattern](../loads/load-pattern.md). |
| 5 - Assemble, solve, and the vertical stress | [Assemble](../assemble.md), with **Tolerance** 0.1 mm, and [Run Analysis](../analysis/run-analysis.md); [Model View](../visualisation/model-view.md) draws σ33, the vertical stress, in iso-surfaces over -0.4 to 0 MPa, with the edges of the tetrahedra on the statue's surface. |
| 6 - Its first six modes | [Natural Vibration](../analysis/natural-vibration.md) with **Vibration Modes** set to 6, and a **Mode** slider into the **Step** of a second Model View, which draws the mode deformed. **Frequencies** lists them, in Hz. Show its preview, and hide the stress's, to see it. |

{% hint style="warning" %}
**Assemble's Tolerance is 0.1 mm here.** Nodes closer than Tolerance are welded into one. The 1 cm
default is half an element on this mesh, about 2.5 cm in the legs: it would weld the node in the
middle of an edge to its corners, and OpenSees would warn of a non-positive Jacobian.
{% endhint %}

#### Its weight

875 kg of marble, 0.32 m³. Above the hips its own weight hardly squeezes it. Below, it comes down
through both legs and the rough stone the figure is carved against, into the plinth: a compression of
0.1 to 0.3 MPa in the legs, and 0.35 to 0.4 MPa at the ankles, where they are thinnest. Even there it
is a few hundredths of what marble takes in compression, about 100 MPa.

#### The modes

| Mode | Step | Frequency | Shape |
| --- | --- | --- | --- |
| 1 | 0 | 49.8 Hz | sways forward and back, over the plinth |
| 2 | 1 | 59.3 Hz | sways side to side |

A statue this stiff swings fifty times a second: far above the 1 to 10 Hz an earthquake's ground
motion is strongest in, so it moves with its plinth rather than amplifying the shaking.

<figure><img src="https://raw.githubusercontent.com/Alpaca4d/alpaca4d.github.io/refs/heads/main/doc/basics/elements/ten-node-tetrahedron/rebellious-slave/rebellious-slave-mode-2.gif" alt="The statue swaying in its second mode"><figcaption><p>Its second mode, 59.3 Hz: side to side, seen from in front.</p></figcaption></figure>

#### The geometry

`Tools/Examples/Solids/RebelliousSlaveMesh.py`, in the Alpaca4d repository, downloads the scan, turns it
to face -Y, remeshes its surface to about 3 cm, finer below the knees, keeps the plinth's underside
flat, and fills it with tetrahedra with [gmsh](https://gmsh.info). Nothing is thickened or closed:
the fingers, the band round the chest and the hair are meshed as scanned.

Michelangelo, *Rebellious Slave*, about 1513, Musée du Louvre. 3D scan of the plaster cast KAS86,
[SMK - Statens Museum for Kunst](https://open.smk.dk/artwork/image/KAS86), in the public domain.
