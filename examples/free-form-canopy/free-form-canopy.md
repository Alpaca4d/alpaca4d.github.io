---
order: 27.5
summary: "A doubly curved concrete canopy with two holes, on six columns: Mesh Surface meshes the NURBS surface in quads, with a node on every column, lines of nodes along two curves and finer quads along the holes."
csharp: "It needs gmsh installed, and its mesh is not quite the one on the canvas, so its numbers differ a little."
tags: ["Shells"]
---

# ⛱️ Free-form Canopy

<figure><img src="free-form-canopy.png" alt="A doubly curved concrete canopy with a round hole and a rounded slot, on six columns, its quad mesh finer along the holes' edges, coloured by deflection"><figcaption></figcaption></figure>

[free-form-canopy](free-form-canopy.gh)

A concrete canopy 6 m by 4 m and 150 mm thick is a doubly curved NURBS surface: it rises 0.8 m in the middle and twists a little. A round hole 1 m across and a rounded slot 1.2 m long are cut through it. It stands on its four corners and on two columns inside them, and carries its own weight and 1 kN/m² of snow. [Mesh Surface](../../docs/basics/utility/mesh-surface.md) meshes it with gmsh on the NURBS surface itself. The two inner columns are its inclusion **Points**, so the mesh has a node exactly on each. Two curves drawn on the surface are its **Curves**: an isocurve near one long edge and a circle. The mesh has a line of nodes along each, where a beam or a wall would stand on the shell. A [Mesh Refinement](../../docs/basics/utility/mesh-refinement.md) makes the quads smaller along the holes' edges. Use it as a template for a free-form roof of your own: its surface, the points and curves the mesh has to follow, and a size for each.

Mesh Surface runs gmsh, which you install yourself: see [Setup](../../docs/setup.md#meshing-with-gmsh).

## The model

| Group | What it does |
| --- | --- |
| 1 - Geometry | The sliders: the canopy's length, width and rise, the round hole and the slot. A Python component builds the surface through a grid of points and cuts the two holes through it from above. It gives two points and two curves on the surface, the holes' edges, the six columns and the surface's area. |
| 2 - Concrete | A [Mesh Refinement](../../docs/basics/utility/mesh-refinement.md) makes the quads 0.05 m along the holes' edges. [Mesh Surface](../../docs/basics/utility/mesh-surface.md) meshes the surface in quads of 0.2 m, with the two points as **Points** and the two curves as **Curves**. A panel lists each element's **Quality**. Concrete is an [nD](../../docs/basics/materials/ND.md) material in a [Plate Fiber Section](../../docs/basics/sections/plate-fiber.md) 150 mm thick, on [ASD Shells](../../docs/basics/elements/shell.md). |
| 3 - Supports | A [Support](../../docs/basics/elements/support.md) at each column, the four corners and the two points. Each holds X, Y and Z and leaves the shell free to turn. |
| 4 - Loads | The canopy's own weight, a [Gravity Load](../../docs/basics/loads/gravity.md), and 1 kN/m² of snow down on every shell, a [Mesh Load](../../docs/basics/loads/shell-load.md), in one [Load Pattern](../../docs/basics/loads/load-pattern.md). |
| 5 - Analysis | [Assemble](../../docs/basics/assemble.md), with a **Tolerance** of 1 mm, and [Run Analysis](../../docs/basics/analysis/run-analysis.md). The default tolerance, 1 cm, is near the smallest elements and would weld their nodes together. |
| 6 - Results | A [Model View](../../docs/basics/visualisation/model-view.md) of the canopy deflected 200 times, coloured in bands by how far it moves, with a [Legend](../../docs/basics/visualisation/legend.md). A second one draws the supports and the loads. |
| 7 - Check | [Reaction Forces](../../docs/basics/results/reaction-forces.md) at the columns, added up, beside the canopy's area times its weight and the snow. |

## The mesh

Mesh Surface meshes the curved surface itself, not a flattened copy of it, so every node lies on the NURBS surface. All 1 771 of its elements are quads. They are 0.2 m across away from the holes and 0.05 m along the holes' edges, and they grow back gradually in between. Each inner column is a node, and so is each corner, where the surface's edges meet. Along the isocurve and round the circle, the quads' edges follow the curve: a beam drawn on either curve shares the shell's nodes.

## What it shows

The canopy deflects most along its long free edges, between the columns, but less than half a millimetre: its double curvature makes it stiff. Over the columns and at the corners it stays put. The six columns carry 110.7 kN between them. That is the load on the canopy: its area without the holes, 23.66 m², times its weight, $$0.15\ \text{m} \times 24.5\ \text{kN/m}^3 = 3.68\ \text{kN/m}^2$$, plus the snow, 1 kN/m².

Try **Triangles** from Mesh Surface's right-click menu, a larger rise, or a smaller mesh size at the holes.
