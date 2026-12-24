# Fiber Section from Concrete

Turns a [Reinforced Concrete Section](../sections/concrete-section.md) into a fibre section, for
[Moment Curvature](moment-curvature.md), [Interaction Domain](interaction-domain.md) and a
[ForceBeamColumn](../elements/force-beam-column.md) that yields, with the strengths EN 1992-1-1
gives for a check or for how the section behaves.

## 🔧 Grasshopper component

`Fiber Section from Concrete (Alpaca4d)` — **Alpaca4d ▸ MomentCurvature_βeta**, nickname `FiberFromConcrete`

<figure><img src="../../.gitbook/assets/components/fiber-section-from-concrete.png" alt="FiberFromConcrete component" width="543"><figcaption></figcaption></figure>

### Inputs

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| ConcreteSection | `ConcreteSection` | Section | — | The section, from [Reinforced Concrete Section](../sections/concrete-section.md): its shape, bars and grades. It must have bars. |
| Strengths | `Strengths` | Text | `Design` | The material laws, from the drop-down. `Design`: EN 1992-1-1's parabola-rectangle (3.17) at $$\alpha_{cc} f_{ck} / \gamma_c$$, no tension, the bars flat at $$f_{yk} / \gamma_s$$ (3.2.7 (2) b), held to $$\varepsilon_{ud} = 0.9\,\varepsilon_{uk}$$: the domain to check design forces against, the one [Utilisation](../results/utilisation.md), Concrete uses. `Characteristic`: the same at $$f_{ck}$$ and $$f_{yk}$$, the bars hardening to $$k f_{yk}$$ at $$\varepsilon_{uk}$$. `Mean`: the concrete at $$f_{cm}$$ after (3.14) to $$\varepsilon_{cu1}$$, no tension, the bars at $$1.1 f_{yk}$$ hardening to $$k$$ times that: a moment-curvature that shows how the section behaves. The parabola is Concrete01's, $$n = 2$$: above C50/60, where EN 1992-1-1 gives a smaller $$n$$, it is a little stiff. |
| FiberSize | `FiberSize` | Number | *(empty)* | Size of the concrete's cells, in `m`, at least four along each side. Empty cuts them as the concrete check does; `0.025` makes a section light enough for many beams. |
| γc | `γc` | Number | *(empty)* | Partial factor of the concrete, for Design strengths. Empty: `1.5`. |
| γs | `γs` | Number | *(empty)* | Partial factor of the bars, for Design strengths. Empty: `1.15`. |
| αcc | `αcc` | Number | *(empty)* | Long-term factor on $$f_{ck}$$, for Design strengths. Empty: `1.0`, as EN 1992-1-1 recommends. |

### Outputs

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| FiberSection | `FiberSection` | FiberSection | The fibre section, as [Fiber Section](fiber-section.md)'s. Feed it to [Moment Curvature](moment-curvature.md) or [Interaction Domain](interaction-domain.md), or to the **Section** of a [ForceBeamColumn](../elements/force-beam-column.md) for a beam that yields where its fibres do. It carries its steel's $$\varepsilon_{ud}$$ ($$0.9\,\varepsilon_{uk}$$ at design strengths, $$\varepsilon_{uk}$$ else), which Moment Curvature and Interaction Domain take when their εud is empty. |

## 💡 How it cuts the section

- **The concrete is cut into cells as [Utilisation](../results/utilisation.md), Concrete cuts
  it**: a rectangle into 60 along its height by 24 across, a T alike, finer through its flange, a
  circle into 24 rings of 36. A **FiberSize** cuts cells of about that size instead.
- **Each bar is a fibre** where the section has it, and the concrete a bar takes the place of is
  taken from the cells nearest it, so the concrete's area is the net one the check counts.
- **The axes are the section's own.** *y* and *z* are its local axes about its centroid, as
  [Fiber Section](fiber-section.md#local-axes) draws them: the green *y* and the blue *z* arrows,
  at the area centroid. The preview draws the cells as dots and the bars as pins.
- **Torsion stays elastic**, as on the concrete section: $$G_c J$$, with $$G_c = E_{cm} / 2.4$$
  and $$J$$ the shape's.

## 📈 When to use it

**Use it when**

- The section is a reinforced concrete one, and you want its moment-curvature or its interaction
  domain without building patches, layers and fibre points, and their concrete and steel laws, by
  hand.
- **Design** strengths for [Interaction Domain](interaction-domain.md) and
  [Domain Check](domain-check.md): the domain the concrete check uses.
- **Mean** strengths for [Moment Curvature](moment-curvature.md): Direction 90 sags, the top in
  compression and the bottom bars in tension; -90 hogs.
- **Mean** strengths too on a beam for a [Pushover Analysis](../analysis/pushover.md): its bars
  harden. Design's bars are flat, and a force-based beam cannot invert a section whose fibres
  have all yielded with no hardening (see [On a beam](fiber-section.md#on-a-beam)).

**Do not use it when**

- The section is another shape, or the concrete or the steel needs another law (confined
  concrete, concrete in tension) → build it from [Patch](patch.md), [Layer Fiber](layer.md) and
  [Fiber Point](fiber-point.md) in a [Fiber Section](fiber-section.md).
- The beam stays elastic → the [Reinforced Concrete Section](../sections/concrete-section.md)
  itself, which the concrete check reads.

## 🔗 Relation to OpenSees

```tcl
uniaxialMaterial Concrete01 $concreteTag $fpc $epsc0 $fpcu $epscU
uniaxialMaterial Steel01    $barTag $Fy $E0 $b
section Fiber $secTag -GJ $GJ {
    fiber $y $z $A $concreteTag   ;# a line per cell
    fiber $y $z $A $barTag        ;# a line per bar
}
```

At Design strengths $$f_{pc} = f_{pcu} = -\alpha_{cc} f_{ck} / \gamma_c$$ from $$-\varepsilon_{c2}$$
to $$-\varepsilon_{cu2}$$, and the bars' $$F_y = f_{yk} / \gamma_s$$ with $$b = 0$$. Use
[Serialize](../utility/serialize.md) to see the lines of your section.
