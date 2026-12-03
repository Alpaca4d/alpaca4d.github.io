---
order: 4
summary: "A steel truss footbridge, and a study of 108 designs over its span, depth, panels and chords."
tags: ["Beams & frames", "Optimisation"]
---

# 🌉 Footbridge Study

<figure><img src="footbridge-study.png" alt="The Alpaca4d Explorer open on the footbridge study: 108 designs on parallel axes, a gallery, and one design with its picture, inputs and results"><figcaption><p>The Alpaca4d Explorer, open on the footbridge sample study</p></figcaption></figure>

[footbridge-study](footbridge-study.gh)

The [Explorer](../../docs/basics/optimisation/README.md) example: a steel footbridge analysed with
Alpaca4d, and a design study of it. Two Warren trusses side by side, joined by cross beams at
every node, pinned at one end and free to slide along the span at the other, carry their own
weight and a deck load.

The study steps through four inputs:

| Input | Values |
| --- | --- |
| Span | 20, 25, 30, 35 m |
| Depth | 1.5, 2.25, 3 m |
| Panels | 6, 8, 10 |
| Chord | HEA 160, HEA 200, HEA 240 |

108 designs. Each is analysed, checked to EN 1993-1-1 with
[Utilisation](../../docs/basics/results/utilisation.md), solved for its first natural frequency, and
recorded with its mass, largest deflection, highest utilisation and frequency, a picture and its
3D model.

## Running the study

1. Save the definition. The study is recorded next to it, in `AlpacaExplorer`.
2. Show the bridge in a perspective view in Rhino: each design's picture is taken from the active
   viewport.
3. Set **Write**, on [Explorer Record](../../docs/basics/optimisation/explorer-record.md), to true.
4. Press **Fly** under [Explorer Inputs](../../docs/basics/optimisation/explorer-inputs.md).
   Right-click it ▸ **Test fly** runs three designs first, to check the pictures.
5. Right-click Explorer Record ▸ **Open the Alpaca4d Explorer**, and drop the study folder on the
   page.

The groups on the canvas follow the data: the design inputs with Explorer Inputs, the trusses drawn
with Grasshopper's own components, the members, the supports, the loads, the analysis, the results,
and what each design is saved with.

::: info
The picture above is the [Alpaca4d Explorer](https://alpaca4d.github.io/explorer/) open on its
sample study: the same bridge, with results estimated by hand rather than analysed. Your own run
records Alpaca4d's results in the same layout.
:::
