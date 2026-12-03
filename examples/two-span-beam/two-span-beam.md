---
order: 4.7
summary: "A curved beam 30 m long over two spans, a load on each, sized from a list of HEAs: element by element, or one section for the whole beam."
tags: ["Beams & frames", "Optimisation"]
---

# 🌉 Two-Span Beam

<figure><img src="two-span-beam.png" alt="A curved beam over two spans sized from a list of HEAs, a colour for each section and the HEA named where it changes"><figcaption></figcaption></figure>

[two-span-beam](two-span-beam.gh)

A curve about 30 m long rises and falls in a vertical plane. A point along it splits it into two
spans, each cut into elements about 25 cm long. The beam is built in at both ends and pinned
between the spans, HEA300 in S235 to begin with, under ten times its own weight and two point
loads, 150 kN and 200 kN, which sliders move along it. A
[Section Optimiser](../../docs/basics/optimisation/section-optimiser.md) with one
[Design Group](../../docs/basics/optimisation/design-group.md) over the whole beam sizes it from a
list of HEAs.

## The model

| Group | What it does |
| --- | --- |
| 1 - Geometry | The curve's points, scaled by **Span** and **Rise**. The curve, split at the middle support, which **Middle support at** places, each span divided into elements of about **Element length**, 25 cm, so that each span ends on a node. |
| 2 - Member | HEA300 in S235, the **Starting section** and **Grade**, from [Material Library Elastic](../../docs/basics/materials/MaterialDatabase.md) and [Steel Section Library](../../docs/basics/sections/library.md), every element with the ElementId `Beam`. |
| 3 - Supports | Built in at both ends, pinned between the spans. |
| 4 - Loads | The two point loads, **First load** and **Second load**, each at the node closest to where **First load at** or **Second load at** puts it, and ten times the self-weight, the **Gravity factor**, in one [Load Pattern](../../docs/basics/loads/load-pattern.md). |
| 5 - Model | [Assemble](../../docs/basics/assemble.md). |
| 6 - Section Optimiser, one design group over the whole beam | The HEAs in the order to try them, and **Uniform**: off, as it opens, each element takes the first that it can have; on, the whole beam takes the first that every element can have. |
| 7 - The HEA named where it changes | Text tags along the beam, wherever the section changes. |
| 8 - Deformed shape, bending moment and shear | A second [Model View](../../docs/basics/visualisation/model-view.md): the sized beam's deformed shape, coloured by its displacement, with a [Legend](../../docs/basics/visualisation/legend.md), and its bending moment and shear. |

## What it shows

Element by element, the HEA grows towards the middle support and under each load, where the
moments are largest, and shrinks where they cross zero. Turn **Uniform** on and the whole beam
takes the section its worst element needs. Move the loads and the sections follow them.
