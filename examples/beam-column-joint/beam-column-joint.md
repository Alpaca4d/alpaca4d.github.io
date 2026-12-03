---
order: 18
summary: "Where a beam-column joint needs its material, found by SIMP, BESO and Multi-Material side by side."
tags: ["Topology"]
---

# 🏗️ Beam-Column Joint

<figure><img src="beam-column-joint.png" alt="Three joints side by side, found by SIMP, BESO and Multi-Material between a column and four beams, Multi-Material's in steel and concrete"><figcaption></figcaption></figure>

[beam-column-joint](beam-column-joint.gh)

Where an interior beam-column joint needs its material, found three ways side by side, by the three methods of
[Topology Optimisation](../../docs/basics/optimisation/topology-optimisation.md): SIMP,
[BESO](../../docs/basics/optimisation/topology-optimisation.md#beso) and
[Multi-Material](../../docs/basics/optimisation/topology-optimisation.md#multi-material). A column and four
beams meet at a cube of steel bricks, 1 m a side:

- the column, 0.4 m square, held at its foot below the cube and bringing 1 500 kN down at its
  head above it;
- four beams, 0.2 m wide and 0.4 m deep, from 0.4 to 0.8 m up, each bringing its shear and a
  hogging moment: 150 kN and 150 kNm from $$+x$$, 150 kN and 80 kNm from $$-x$$, 100 kN and 100 kNm
  from $$+y$$ and from $$-y$$.

The moments along $$x$$ do not balance, so the joint has to take 70 kNm into the column, and it works
in three dimensions. Each member is a stub of bricks 0.2 m long, kept solid whatever the
optimisation finds. A beam's hogging moment reaches its end as a couple: the top half of the end
pulled out and the bottom half pushed in, each by $$2M/d$$.

::: info
Without a license, Topology Optimisation runs on models of up to 500 elements. At 2 bricks per
10 cm this one has 9 024, so it needs one; at 1, 1 128 bricks, it still does.
:::

## The model

| Group | What it does |
| --- | --- |
| 1 - How fine | **Bricks per 10 cm**, 1 to 3, the same every way, so that every member's edges fall on the grid: 1 000, 8 000 or 27 000 bricks in the cube. |
| 2 - Steel, and concrete for Multi-Material | Steel, $$E = 210\ \text{GPa}$$, for every brick, and concrete C30/37, $$E = 33\ \text{GPa}$$, for Multi-Material to choose. |
| 3 - The node | The cube, 1 m a side: its plan meshed once with **Mesh Plane**, copied up level by level and made into bricks by [Mesh Series to Brick](../../docs/basics/utility/mesh-series-to-brick.md), as [SSP Bricks](../../docs/basics/elements/brick.md) named **Node**. |
| 4 - The members | The column above and below and the four beams, each a box of bricks, all through one chain of components, each in a branch of its own. The bricks are named **Member**. |
| 5 - Supports | The column's foot, meshed with **Mesh Plane** to find its nodes, held by a [Support](../../docs/basics/elements/support.md). |
| 6 - Loads | The column's head, and each beam end's shear, top half and bottom half, each meshed with **Mesh Plane** to find its nodes, its force divided among them as [Point Loads](../../docs/basics/loads/point-load.md). |
| 7 - Assemble Model | [Assemble](../../docs/basics/assemble.md). [Model View](../../docs/basics/visualisation/model-view.md) is disabled: enable it to see the supports and loads. |
| 8 - Three ways | Three Topology Optimisation components on the same model, one on each method. **Keep** names the members. SIMP and BESO keep 20% of the cube (**VolumeFraction**); Multi-Material up to 6% in steel and 14% in concrete. Each has its **Run**, **Iterations** and **Step**, and a panel of its compliance. |
| 9 - The three designs side by side | SIMP's design moved 4 m to the left and BESO's 2 m; Multi-Material draws its own, in its materials' colours, where the model is. Each is named with a **Text Tag 3D**. |
| 10 - Each design analysed | For each method, [Run Analysis](../../docs/basics/analysis/run-analysis.md) on its **AlpacaModel** and a [Model View](../../docs/basics/visualisation/model-view.md) in Von Mises stress, with a Legend; locked to start with. |

## Running it

1. Set **Run SIMP**, **Run BESO** and **Run Multi-Material** to `true`, together or one after the
   other. Each run goes on its own thread and its design draws in its place in group 9. Run together
   at 2 bricks per 10 cm on an Apple M2 Pro, BESO ends in under a minute, SIMP in a minute and a
   half and Multi-Material in about three minutes.
2. Drag a **Step** slider back to watch that run again.
3. Once a run has stopped, enable its **Run Analysis** and **Legend** in group 10 to see its design
   in Von Mises stress, where the model is. Lock them again before enabling another's.

::: warning
**BESO at 1 brick per 10 cm.** At the coarsest fineness BESO cuts a member through, in
two steps, after iteration 108, and never mends it: it says so in a warning, and **Converged**
stays `false`. Use 2 bricks per 10 cm, the default, or 3.
:::

<figure><img src="beam-column-joint-2.png" alt="Multi-Material's joint in Von Mises stress"><figcaption></figcaption></figure>

## What it shows

All three find the joint a structural engineer would draw: ties across the top of the joint, from
each beam's top - in tension under the hogging moments - to the one opposite; struts under them, from
each beam's bottom into the column; and the column carried through the middle. The unbalanced
moment along $$x$$ shows: each method puts a fifth to a third more material on the $$+x$$ side, where
the beam brings 150 kNm, than on the $$-x$$ side, where it brings 80; along $$y$$, where the beams balance, the
joint comes out exactly symmetric.

| | Iterations | Compliance |
| --- | --- | --- |
| SIMP | 160 | 0.358 |
| BESO | 94 | 0.280 |
| Multi-Material, 6% steel and 14% concrete | 265 | 0.675 |

Multi-Material puts the concrete into the column's core and the struts, and the steel into
the ties across the top. It chooses only by stiffness - it knows nothing of concrete cracking - but
the ties are where a thin member does most, and the core where there is room for a thick one.
