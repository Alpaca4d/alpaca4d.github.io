---
order: 23.5
summary: "A column on a pile cap on four piles, six Breps that touch: Mesh Solid fills them with tetrahedra as one mesh, and its Face Nodes hold the piles' ends and load the column's top."
csharp: "It needs gmsh installed, and its mesh is not quite the one on the canvas, so its numbers differ a little. It needs an OpenSees newer than 3.8.0."
tags: ["Solids"]
---

# 🏗️ Pile Cap

<figure><img src="pile-cap.png" alt="A square column on a concrete pile cap on four round piles, in tetrahedra, coloured by the stress along X: light blue compression across the cap's top, orange tension along the bottom of its sides"><figcaption></figcaption></figure>

[pile-cap](pile-cap.gh)

A square column 600 mm wide brings 4 000 kN down onto a concrete cap 3 m square and 1 m deep. The cap stands on four piles 600 mm across, 1.8 m apart each way. The model is six closed Breps: the column and the cap are boxes, and the piles are cylinders. They touch where the column stands on the cap and where the cap sits on the piles. [Mesh Solid](../../docs/basics/utility/mesh-solid.md) fills all six with tetrahedra as one mesh, so they share their nodes where they meet and work together. Its **Face Nodes** give the nodes on each face: they hold the piles' ends and carry the load onto the column's top. Use it as a template for any solid made of Breps, such as a footing, a corbel or a bracket.

Mesh Solid runs gmsh, which you install yourself: see [Setup](../../docs/setup.md#meshing-with-gmsh). [Ten Node Tetrahedra](../../docs/basics/elements/ten-node-tetrahedron.md) need an OpenSees newer than 3.8.0.

## The model

| Group | What it does |
| --- | --- |
| 1 - Geometry | The sliders: the piles' spacing and diameter, the cap's depth, the column's width, and how far each pile is from the cap's edge. A Python component makes the six Breps, the column first, then the cap, then the four piles: the order Mesh Solid numbers them in. It says which branch of Face Nodes is the column's top, and which are the piles' ends. It also gives the edges where the column and the piles meet the cap, and the concrete's volume. |
| 2 - Concrete | A [Mesh Refinement](../../docs/basics/utility/mesh-refinement.md) makes the tetrahedra 0.1 m round the column's foot and the piles' tops. [Mesh Solid](../../docs/basics/utility/mesh-solid.md) fills the six Breps with tetrahedra of 0.25 m. Concrete C30/37 is an [nD](../../docs/basics/materials/ND.md) material, $$E = 33\ \text{GPa}$$ and $$\nu = 0.2$$, on [Ten Node Tetrahedra](../../docs/basics/elements/ten-node-tetrahedron.md). |
| 3 - Supports | **Tree Branch** takes the piles' ends from Face Nodes into a [Support](../../docs/basics/elements/support.md), held in X, Y and Z. They include the corners of the tetrahedra on each end and the middles of their edges. |
| 4 - Loads | The concrete's own weight, a [Gravity Load](../../docs/basics/loads/gravity.md), and 4 000 kN on the column's top. **Tree Branch** takes the top's nodes. A second Python component shares the load among them as a uniform pressure, and a [Point Load](../../docs/basics/loads/point-load.md) puts each share on its node. |
| 5 - Analysis | [Assemble](../../docs/basics/assemble.md), with a **Tolerance** of 1 mm, below the smallest tetrahedra, and [Run Analysis](../../docs/basics/analysis/run-analysis.md). |
| 6 - Results | A [Model View](../../docs/basics/visualisation/model-view.md) of the stress along X, $$\sigma_{11}$$, with a [Legend](../../docs/basics/visualisation/legend.md). It runs from −1.5 MPa in light blue to 1.5 MPa in orange, and is pale grey where there is none: its **Range** input sets the ends. Two more have their previews off: the displacement, drawn 300 times, and the supports and loads. |
| 7 - Check | [Reaction Forces](../../docs/basics/results/reaction-forces.md) at the piles' ends, added up, beside the load and the concrete's weight. |

## The mesh

Mesh Solid sends the Breps to gmsh as they are, so the piles are meshed as round faces. Where two Breps touch, gmsh cuts each into the other: the column's foot into the cap's top and the piles' tops into its underside. Both sides of every interface get the same nodes. The six come to 16 420 tetrahedra, about 0.25 m across in the cap and 0.1 m round the column's foot and the piles' tops. **Tetrahedra** has a branch for each solid. Wire a branch into a Ten Node Tetrahedron of its own to give the column a different concrete from the cap.

**Face Nodes** has a branch `{solid;face}` for every face: the column is solid 0, the cap 1, the piles 2 to 5. Rhino numbers each Brep's faces, and the first Python component finds the ones needed here: the face whose middle is highest, the column's top, and the lowest of each pile, its end. That gives 65 nodes on the column's top, and 148 on the four piles' ends.

A ten node tetrahedron does not take a pressure evenly over the nodes of its face. A face with three corners and three edge nodes puts a third of its area on each edge node, and nothing on its corners. The second Python component shares the column's load out that way. Shared evenly among all 65 nodes, the load would push the corners too hard, and the column's top would show a stress that is not there.

## What it shows

The cap carries the column's load out to the piles like a deep beam each way. Its top is in compression across its width, in light blue, and its underside is in tension between the piles, in orange. That is where its bottom reinforcement goes. The stress gathers at the column's foot and at the piles' tops, where the colours run past the range.

<figure><img src="pile-cap-2.png" alt="The pile cap from below: its underside orange, in tension between the four piles"><figcaption><p>From below: the underside in tension between the piles.</p></figcaption></figure>

The four piles carry 4 269.2 kN between them. The column's load is 4 000 kN, and the concrete weighs 271.2 kN, $$11.06\ \text{m}^3 \times 24.5\ \text{kN/m}^3$$: 4 271.2 kN together. The 0.05 % between them comes from the piles, whose tetrahedra cut their round faces a little short: Gravity Load weighs the tetrahedra, not the Breps.

Try piles further apart, and see the tension grow, or a deeper cap. A mesh size of 0.15 m makes the stress smoother, and takes longer to mesh and to solve.
