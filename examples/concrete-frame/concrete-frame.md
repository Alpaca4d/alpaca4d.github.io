---
order: 2.16
summary: "Two storeys of reinforced concrete, each main beam in pieces with bars of their own, checked to EN 1992-1-1: sections, slender columns, shear and the stirrups needed."
tags: ["Beams & frames", "Design checks"]
---

# 🧱 Concrete Frame

<figure><img src="concrete-frame.png" alt="The top storey of a reinforced concrete frame close up, its beams and columns see-through and coloured by section, their bars and stirrups drawn in orange inside"><figcaption></figcaption></figure>

[concrete-frame](concrete-frame.gh)

A reinforced concrete frame of two storeys: two frames of two 6 m bays, 5 m apart, 300 × 300 columns
built in at the ground, 300 × 500 main beams along the frames and 300 × 400 tie beams across. Each main
beam is three pieces a bay — a support piece at each end, a quarter of the span long, and the span
piece between — and each piece has a [Concrete Section](../../docs/basics/sections/concrete-section.md)
of its own: three bars of 20 on top over the columns, three of 20 at the bottom in the span. 42
elements, under the free limit. Every dimension is a slider.

The sections are elastic in the analysis — gross concrete, $$E_{cm}$$ of C30/37 — and their bars and
stirrups are what [Utilisation](../../docs/basics/results/utilisation.md)'s **Concrete** type checks,
to EN 1992-1-1, over three ULS combinations. [Model View](../../docs/basics/visualisation/model-view.md)
draws the reinforcement inside the concrete, which it makes see-through.

## The model

| Group | What it does |
| --- | --- |
| 1 - Geometry | The sliders, and a Python component that draws the frame from them: the columns, the main beams in support and span pieces, the tie beams, the points it stands on, and the widths its loads are worked out from. Bays, span, how far apart the frames are, storeys, storey height, and how much of each span a support piece takes. |
| 2 - Members | Four [Concrete Section](../../docs/basics/sections/concrete-section.md)s — the columns, 300 × 300 with 3Ø16 on each face and Ø8/150; the support pieces, 300 × 500 with 3Ø20 on top and 2Ø16 below; the span pieces, 2Ø12 on top and 3Ø20 below; the tie beams, 300 × 400 with 2Ø16 top and bottom — each on its own [ForceBeamColumn](../../docs/basics/elements/force-beam-column.md)s, coloured by section. |
| 3 - Supports | Built in at the ground, a [Support](../../docs/basics/elements/support.md). |
| 4 - Loads | Three [Load Pattern](../../docs/basics/loads/load-pattern.md)s: G, the frame's own weight and 5 kN/m² of slab and finishes; Q, 3 kN/m² imposed; W, 0.8 kN/m² of wind on the wall at $$x = 0$$. The slab's loads on the main beams over half the width between the frames, the wind on that wall's columns over the width of wall each catches. |
| 5 - Model and analysis | [Assemble](../../docs/basics/assemble.md), three ULS combinations and one SLS one to EN 1990 added by a [Load Combination](../../docs/basics/loads/load-combination.md), and [Run Analysis](../../docs/basics/analysis/run-analysis.md), which solves each. |
| 6 - Views | The frame extruded, coloured by section, its bars and stirrups drawn inside the see-through concrete; and SLS 1 deformed. |
| 7 - Check | [Utilisation](../../docs/basics/results/utilisation.md) on its **Concrete** type over the ULS combinations, a branch each: the largest utilisation, the stirrups needed at most, the governing check of each element, and a plot of every element in the colour of its worst utilisation. |

## Loads and combinations

| Combination | Type | Formula |
| --- | --- | --- |
| ULS 1 | ULS | 1.35 G + 1.5 Q |
| ULS 2 | ULS | 1.35 G + 1.05 Q + 1.5 W |
| ULS 3 | ULS | G + 1.5 W |
| SLS 1 | SLS characteristic | G + Q |

EN 1990's Table A1.2(B), with $$\psi_0 = 0.7$$ for the imposed load of a building.

## The check

| Pieces | Section | Largest | Under | By |
| --- | --- | --- | --- | --- |
| Columns | 300 × 300, 3Ø16 a face, Ø8/150 | 0.82 | ULS 2 | Column: slender both ways, $$\lambda$$ 81 against $$\lambda_{lim}$$ 38 |
| Main beams over the columns | 300 × 500, 3Ø20 top, 2Ø16 bottom | 0.72 | ULS 1 | Combined: the hogging moment over a column |
| Main beams in the span | 300 × 500, 2Ø12 top, 3Ø20 bottom | 0.40 | ULS 1 | Combined |
| Tie beams | 300 × 400, 2Ø16 top and bottom | 0.12 | ULS 1 | Combined |

The columns govern. Nothing braces the frame, so the buckling lengths worked out from the model take
each storey as swaying, $$l_0$$ twice its height: the ground storey's 3.5 m columns buckle over 7 m. At
444 kN under ULS 2 that makes them slender about both axes, and nominal curvature adds 44 kN m about
each — more than the frame's own first-order moments. The beams' shear asks only for the minimum
stirrups of 9.2.2(5), 2.6 cm²/m, which Ø8/150 and Ø8/200 give with room.

<figure><img src="concrete-frame-2.png" alt="The frame, every element coloured by its worst utilisation over the ULS combinations, the columns amber"><figcaption><p>Each element in the colour of its worst utilisation over the three ULS combinations, in bands of 0.2.</p></figcaption></figure>

Open the check's **Design** menu and turn **Report** on: each element's report gives every number on
the way — $$f_{cd}$$, $$f_{yd}$$, $$N_{Rd}$$, the column's $$l_0$$, $$\lambda$$, $$\lambda_{lim}$$,
$$M_{0e}$$, $$e_i$$, $$e_2$$ and $$M_2$$ about each axis, and the shear's $$d$$, $$z$$,
$$V_{Rd,c}$$, $$\cot\theta$$, $$V_{Rd,s}$$ and $$V_{Rd,max}$$.

## Try

- The imposed load up to 5 kN/m², and watch the span pieces' utilisation climb.
- A third storey: the ground floor columns take more, and grow more slender.
- A wider Share, for longer support pieces with their heavier top steel.
- Give the check's **LengthY** and **LengthZ** the storey height, 3.5 m, as for a frame braced by walls:
  the columns' second-order moment drops to a quarter, $$e_2$$ going with $$l_0^2$$.
- **φef** of 2 in the check's Design menu: creep lowers $$\lambda_{lim}$$ and raises the curvature.
