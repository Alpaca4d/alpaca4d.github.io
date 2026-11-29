# Utilisation

Checks beams against the design code of their material and reports how much of each resistance
they use: **1 is exactly at the limit**. A switcher with a type per material, picked in the
drop-down under it, each with the inputs and outputs of its code:

- **Steel**, to **EN 1993-1-1** (Eurocode 3) — cross-section resistance, flexural buckling,
  lateral-torsional buckling and bending with compression as a member.
- **Timber**, to **EN 1995-1-1** (Eurocode 5) — cross-section resistance, column buckling and
  lateral-torsional buckling, with $$k_{mod}$$ from the service class and the duration of the loads:
  see **Timber** below.
- **Concrete**, to **EN 1992-1-1** (Eurocode 2), for beams with a
  [Concrete Section](../sections/concrete-section.md) — the section under $$N$$, $$M_y$$ and $$M_z$$,
  columns with their second-order effects, shear with the stirrups given and the stirrups needed: a
  first look at a design, see **Concrete** below.

Each type checks its own material alone. A model of both takes two Utilisation components, one of
each type; a beam of the other material comes back with its **Type**, nothing checked, and a remark.

## 🔧 Grasshopper component

`Utilisation (Alpaca4d)` — **Alpaca4d ▸ 08_NumericalOutput**

<figure><img src="../../.gitbook/assets/components/utilisation.png" alt="Utilisation component" width="483"><figcaption></figcaption></figure>

<figure><img src="../../.gitbook/assets/components/utilisation-open.png" alt="Utilisation component with every menu open" width="483"><figcaption><p>With every menu open</p></figcaption></figure>

### Inputs — Steel

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| AlpacaModel | `AlpacaModel` | Model | — | The analysed model. |
| Step | `Step` | Integer | `0` | Which recorded step to check. |
| ElementId | `ElementId` | Text (list) | *(empty)* | Check only some of the beams: an ElementId, a wildcard over them, a tag, or a regular expression. Empty checks them all. |
| LengthY | `LengthY` | Number (list) | *(empty)* | Buckling length $$L_{cr}$$ about local *y* — the minor axis of an I — in `m`. Empty: worked out from the model, see **Buckling lengths from the model** below. One value for every beam, or one per beam checked, in the order of the **Element** output. |
| LengthZ | `LengthZ` | Number (list) | *(empty)* | Buckling length $$L_{cr}$$ about local *z* — the major axis of an I. Empty: worked out from the model. As **LengthY**. |
| LengthLT | `LengthLT` | Number (list) | *(empty)* | Distance between lateral restraints, for lateral-torsional buckling, in `m` — see **Lateral-torsional buckling** below. Empty: worked out from the model. |
| Load | `Load` | Text (list) | `ShearCentre` | Where the load along the beam acts on its section, for lateral-torsional buckling: `ShearCentre`, `Destabilising` (or `Top`) — on the face it comes from, gravity on the top flange, which the beam carries sideways as it twists — or `Stabilising` (or `Bottom`), hung from the face it goes towards. `ShearCentre` neither helps nor hinders. One value, or one per beam, as **LengthY**. |
| Sway | `Sway` | Boolean (list) | `false` | The beam is part of a frame that buckles by swaying: $$C_m = 0.9$$ about both axes (Table B.3). One value, or one per beam, as **LengthY**. |
| Combination | `Combination` | Text (list) | *(empty)* | Load combinations to read, by name or by place from 0. Empty reads every one, a branch each: each result has the combination's place in front of its path, `{combination}`, a value per beam. **Element** and **Type** stay flat lists. Every combination is checked, serviceability ones too: name the ultimate ones to check only those. See [Load Combination](../loads/load-combination.md). |

### Inputs — Timber

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| AlpacaModel | `AlpacaModel` | Model | — | The analysed model. |
| Step | `Step` | Integer | `0` | Which recorded step to check. |
| ElementId | `ElementId` | Text (list) | *(empty)* | Check only some of the beams, as for steel. |
| LengthY | `LengthY` | Number (list) | *(empty)* | Buckling length $$L_{cr}$$ about local *y* — across a rectangle's Width — in `m`, for $$k_c$$. Empty: worked out from the model, as for steel, see **Buckling lengths from the model** below. One value for every beam, or one per beam checked, in the order of the **Element** output. |
| LengthZ | `LengthZ` | Number (list) | *(empty)* | Buckling length $$L_{cr}$$ about local *z* — across a rectangle's Height. Empty: worked out from the model. As **LengthY**. |
| LengthLT | `LengthLT` | Number (list) | *(empty)* | Distance between lateral restraints, for lateral-torsional buckling (6.3.3), in `m`. Empty: worked out from the model. One value, or one per beam, as **LengthY**. |
| Load | `Load` | Text (list) | `ShearCentre` | Where the load acts on the section, for lateral-torsional buckling: `ShearCentre` (the centroid of a rectangle), `Destabilising` (or `Top`) or `Stabilising` (or `Bottom`). One value, or one per beam, as **LengthY**. |
| Combination | `Combination` | Text (list) | *(empty)* | Load combinations to read, as for steel. Each is checked with $$k_{mod}$$ for its own patterns. |

{% hint style="info" %}
**Lengths left empty are worked out from the model**: a 6 m column drawn as twelve beams buckles over
6 m, not 0.5 m. Turn on **Buckling lengths** in [Model View](../visualisation/model-view.md)'s
Buckling menu to see them. A length you give goes over the one worked out, for every beam or for each.
{% endhint %}

### Inputs — Concrete

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| AlpacaModel | `AlpacaModel` | Model | — | The analysed model. |
| Step | `Step` | Integer | `0` | Which recorded step to check. |
| ElementId | `ElementId` | Text (list) | *(empty)* | Check only some of the beams, as for steel. |
| LengthY | `LengthY` | Number (list) | *(empty)* | The column buckling length $$l_0$$ about local *y* — across a rectangle's Width — in `m`, for 5.8. Empty: worked out from the model, as for steel. One value for every beam, or one per beam checked. |
| LengthZ | `LengthZ` | Number (list) | *(empty)* | As **LengthY**, about local *z* — across the Height. |
| Combination | `Combination` | Text (list) | *(empty)* | Load combinations to read, as for steel. Name the ULS ones: the check is an ultimate one. |

### Outputs — Steel

One item per beam, in the order of the **Element** output. A check that could not be made is
**empty**, never zero.

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| Axial | `Axial` | Number (list) | $$N$$ against $$A f_y/\gamma_{M0}$$, in tension or compression (6.2.3, 6.2.4). |
| ShearY | `ShearY` | Number (list) | $$V_y$$ against the plastic shear resistance, reduced for torsion (6.2.6, 6.2.7). Along the web of an I. |
| ShearZ | `ShearZ` | Number (list) | $$V_z$$ against the plastic shear resistance, reduced for torsion. Across the flanges of an I. |
| Torsion | `Torsion` | Number (list) | St. Venant shear stress against $$f_y/\sqrt{3}$$ (6.2.7). |
| BendingY | `BendingY` | Number (list) | $$M_y$$ — the minor axis of an I — against $$W_{pl} f_y$$ or $$W_{el} f_y$$, reduced for shear (6.2.5, 6.2.8). |
| BendingZ | `BendingZ` | Number (list) | $$M_z$$ — the major axis of an I — against $$W_{pl} f_y$$ or $$W_{el} f_y$$, reduced for shear. |
| Combined | `Combined` | Number (list) | Bending about both axes with axial force and shear (6.2.9, 6.2.10). |
| BucklingY | `BucklingY` | Number (list) | Flexural buckling about local *y* — the minor axis of an I (6.3.1). Zero when the beam is not in compression. |
| BucklingZ | `BucklingZ` | Number (list) | Flexural buckling about local *z* — the major axis of an I (6.3.1). |
| LTB | `LTB` | Number (list) | Lateral-torsional buckling (6.3.2): the major axis moment against $$\chi_{LT} W f_y/\gamma_{M1}$$, the worst piece between lateral restraints. Zero with no major axis bending, and for a tube or a round bar. |
| InteractionY | `InteractionY` | Number (list) | Bending and axial compression as a member (6.3.3, Annex B): the one of (6.61) and (6.62) whose $$\chi$$ is about local *y* — (6.62) for an I. Zero with no bending, or with bending about one axis and no compression. |
| InteractionZ | `InteractionZ` | Number (list) | As **InteractionY**, about local *z* — (6.61) for an I. |
| Max | `Max` | Number (list) | The largest of the above. Empty when a check that applies could not be made. |
| Element | `Element` | Element (list) | The beams checked. |

### Outputs — Timber

One item per beam, as for steel.

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| Axial | `Axial` | Number (list) | $$N$$ against $$f_{t,0,d}$$ with $$k_h$$ in tension (6.1.2), or $$f_{c,0,d}$$ in compression (6.1.4). |
| ShearY | `ShearY` | Number (list) | $$V_y$$: $$1.5 V/(k_{cr} A)$$ — $$4V/3$$ for a circle — against $$f_{v,d}$$ (6.1.7), $$k_{cr} = 0.67$$. |
| ShearZ | `ShearZ` | Number (list) | $$V_z$$, as **ShearY**. |
| Torsion | `Torsion` | Number (list) | St. Venant shear stress against $$k_\text{shape} f_{v,d}$$ (6.1.8). |
| BendingY | `BendingY` | Number (list) | $$M_y$$, across a rectangle's Width: $$\sigma_{m,d}$$ against $$f_{m,d}$$ with $$k_h$$ (6.1.6). |
| BendingZ | `BendingZ` | Number (list) | $$M_z$$, across a rectangle's Height: $$\sigma_{m,d}$$ against $$f_{m,d}$$ with $$k_h$$ (6.1.6). |
| Combined | `Combined` | Number (list) | Bending about both axes with axial force, $$k_m$$ on the other axis: (6.11)-(6.12) in bending, (6.17)-(6.18) with tension, (6.19)-(6.20) with compression. |
| BucklingY | `BucklingY` | Number (list) | $$\sigma_{c,0,d}$$ against $$k_c f_{c,0,d}$$, buckling about local *y* (6.3.2). Zero when the beam is not in compression. |
| BucklingZ | `BucklingZ` | Number (list) | As **BucklingY**, about local *z*. |
| LTB | `LTB` | Number (list) | Lateral-torsional buckling, the worst piece between lateral restraints: $$\sigma_{m,d}$$ against $$k_{crit} f_{m,d}$$ (6.33), and (6.35) with compression. Zero with no major axis bending, and for a circle. |
| InteractionY | `InteractionY` | Number (list) | Compression with bending, buckling about local *y*: (6.23). Zero with no compression, or with $$\lambda_{rel} \le 0.3$$ about both axes, when (6.19)-(6.20) in **Combined** are all 6.3.2(2) asks. |
| InteractionZ | `InteractionZ` | Number (list) | As **InteractionY**, about local *z*: (6.24). |
| Max | `Max` | Number (list) | The largest of the above. Empty when a check that applies could not be made. |
| Element | `Element` | Element (list) | The beams checked. |

### Outputs — Concrete

One item per beam, as for steel. A beam whose section is not a Concrete Section is not checked: its
**Max** is empty and its **Type** says what it is.

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| Axial | `Axial` | Number (list) | $$N$$ against the section's resistance in pure compression, $$(A_c - A_s) f_{cd} + A_s \sigma_s(\varepsilon_{c2})$$, or pure tension, $$A_s f_{yd}$$. |
| Combined | `Combined` | Number (list) | $$N$$, $$M_y$$ and $$M_z$$ against the section's $$N$$-$$M_y$$-$$M_z$$ domain (6.1), $$N$$ held and the moments scaled to the boundary, at every integration point; in compression the moments at least $$N e_0$$, $$e_0 = \max(h/30, 20\ \text{mm})$$, one direction at a time (6.1(4)). |
| Column | `Column` | Number (list) | The member as a column (5.8): the imperfection, and past $$\lambda_{lim}$$ the second-order moment of nominal curvature, along its piece of member; see **Concrete** below. Zero in tension, and for a beam that is neither upright nor under $$0.1 A_c f_{cd}$$ of compression. |
| ShearY | `ShearY` | Number (list) | $$V_y$$ against the larger of $$V_{Rd,c}$$ (6.2.2) and the stirrups' $$V_{Rd,s}$$ at the strut angle that gives most, no more than $$V_{Rd,max}$$ (6.2.3). |
| ShearZ | `ShearZ` | Number (list) | $$V_z$$, as **ShearY**, with the legs along the Width. |
| AswY | `AswY` | Number (list) | The stirrups needed for $$V_y$$, in `cm²/m`: $$V/(z f_{ywd} \cot\theta)$$ at the flattest strut $$V_{Rd,max}$$ allows, none up to $$V_{Rd,c}$$; a beam's at least the minimum of 9.2.2(5). Empty where the strut crushes whatever the stirrups. |
| AswZ | `AswZ` | Number (list) | As **AswY**, for $$V_z$$, with no minimum. |
| Max | `Max` | Number (list) | The largest of the utilisations. |
| Element | `Element` | Element (list) | The beams checked. |

### Design menu

Below the component, folded away until you open it. Its inputs are set once per project and then
left alone; its outputs say more about a beam than how loaded it is.

**Steel**

| Input | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| Fabrication | `Fabrication` | Text | `Rolled` | How the sections were made: `Rolled` (rolled I-sections and hot-finished hollow sections) or `Welded` (welded I-sections and cold-formed hollow sections). Sets the buckling curves (Tables 6.2, 6.4, 6.5) and an I's shear area. |
| γM0 | `γM0` | Number | `1.0` | Partial factor for the resistance of cross-sections. A National Annex may set another value. |
| γM1 | `γM1` | Number | `1.0` | Partial factor for the resistance of members to instability. A National Annex may set another value. |
| Report | `Report` | Boolean | `false` | Write the **Report** output. Off by default: on a large model the text is most of the work, and off, none of it is written. |

| Output | Nick | Type | Description |
| --- | --- | --- | --- |
| Type | `Type` | Text (list) | What the beam is made of, from its material: `Steel`, `Timber`, or `Unknown` when the material has no design grade. |
| Class | `Class` | Integer (list) | Cross-section class, 1 to 4, the worst along the beam. |
| Governing | `Governing` | Text (list) | Which check gives **Max**, or which checks could not be made. |
| Report | `Report` | Text (list) | Everything worked out on the way — grade, $$f_y$$, class, section properties, resistances, where each check governs and what is not covered. Put it in a panel to check a member by hand. Empty unless the **Report** input is on. |

**Timber**

| Input | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| ServiceClass | `ServiceClass` | Integer (list) | `1` | The service class, 1, 2 or 3 (EN 1995-1-1 2.3.1.3), which sets $$k_{mod}$$ with the duration of the loads: 1 heated indoors, 2 covered but unheated, 3 exposed to the weather. One value, or one per beam, as **LengthY**. |
| γM | `γM` | Number | *(empty)* | The partial factor for the material. Empty takes Table 2.3's recommended value — 1.3 for solid timber, 1.25 for glulam, 1.0 in an accidental combination. A National Annex may set others. |
| Report | `Report` | Boolean | `false` | Write the **Report** output, as for steel. |

| Output | Nick | Type | Description |
| --- | --- | --- | --- |
| Type | `Type` | Text (list) | What the beam is made of: `Timber`, `Steel`, or `Unknown`. |
| kmod | `kmod` | Number (list) | $$k_{mod}$$ each beam was checked with: Table 3.1, from its service class and the shortest load duration of the combination. |
| Governing | `Governing` | Text (list) | Which check gives **Max**, or which checks could not be made. |
| Report | `Report` | Report (list) | Everything worked out on the way, as an object: a Panel shows it as text; [Deconstruct](../utility/deconstruct.md) splits it into its values — Grade, the strengths, ServiceClass, Duration and DurationSource, Kmod, GammaM and GammaMSource, KhY, KhZ, KhTension, the section's properties, the design strengths (Ft0d, Fc0d, FmYd, FmZd, Fvd), KcY, KcZ, Mcr, Kcrit, Max, Governing — and **Checks**, which a second Deconstruct splits into each check's Name, Value, Clause, Section, Position and Detail. Empty unless the **Report** input is on. |

**Concrete**

| Input | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| γc | `γc` | Number | `1.5` | Partial factor for concrete, persistent and transient combinations (Table 2.1N); an accidental combination takes 1.2. |
| γs | `γs` | Number | `1.15` | Partial factor for reinforcement; an accidental combination takes 1.0. |
| αcc | `αcc` | Number | `1.0` | $$\alpha_{cc}$$ of $$f_{cd} = \alpha_{cc} f_{ck}/\gamma_c$$ (3.1.6(1)P): 1.0 is recommended; some National Annexes take 0.85. |
| φef | `φef` | Number | `0` | The effective creep ratio of 5.8.4, for $$\lambda_{lim}$$ and the nominal curvature of columns. Left at 0, columns are checked without creep, as a remark says. |
| Report | `Report` | Boolean | `false` | Write the **Report** output, as for steel. |

| Output | Nick | Type | Description |
| --- | --- | --- | --- |
| Type | `Type` | Text (list) | `Concrete`, `Steel`, `Timber` or `Unknown`. |
| Governing | `Governing` | Text (list) | Which check gives **Max**. |
| Detailing | `Detailing` | Text (list) | The limits of $$A_s$$ each beam breaks — $$A_{s,max} = 0.04 A_c$$; a beam's $$A_{s,min}$$ on each face a moment stretches (9.2.1.1(1)); a column's $$A_{s,min} = \max(0.10 N/f_{yd}, 0.002 A_c)$$ (9.5.2(2)) and its 4 or 6 bars (9.5.2(4)) — in words; empty when none. |
| Report | `Report` | Report (list) | Everything worked out, as an object: a Panel shows it as text; Deconstruct splits it into its values — Concrete, Steel, Fcd, Fyd, NRdCompression, NRdTension, ColumnN, ColumnBiaxial, ColumnAt, ColumnY and ColumnZ ($$l_0$$, $$\lambda$$, $$\lambda_{lim}$$, $$M_{01}$$, $$M_{02}$$, $$M_{0e}$$, $$e_i$$, $$1/r$$, $$e_2$$, $$M_2$$, $$M_{Ed}$$), ShearY and ShearZ ($$V$$, $$b_w$$, $$d$$, $$z$$, $$V_{Rd,c}$$, $$\cot\theta$$, $$V_{Rd,s}$$, $$V_{Rd,max}$$, the stirrups given, needed and the minimum), Detailing, Max, Governing. Empty unless the **Report** input is on. |

{% hint style="danger" %}
**Steel, not checked yet:** torsional and torsional-flexural buckling (6.3.1.4) — which can govern a pair
of angles in compression — warping torsion, shear buckling of slender webs (EN 1993-1-5) and
Class 4 sections. **6.3.3 is for doubly symmetric sections only**: an I with unequal flanges or a
pair of angles in compression and bending gets no interaction, and no **Max**.

**Timber, not checked yet:** compression and tension across the grain (6.1.5 — bearing at
supports and under point loads), shear and torsion together, notched, curved and tapered members
(6.4, 6.5), system strength $$k_{sys}$$ (6.6), connections, fire, and the serviceability checks —
deflection with $$k_{def}$$ and vibration.

Frame stability is the model's: the forces are the analysis's, with whatever second-order
effects and imperfections it includes.
{% endhint %}

## 💡 Where the grade comes from

From the beam's **material**. Make it with [Material Database](../materials/MaterialDatabase.md),
which stamps the grade on it, or give a [Uniaxial](../materials/Uniaxial.md) material the name
of its grade: `S355`, `S355JR`, `s355 j2` and `S 355` are all S355; `C24`, `GL24h` and `gl 24 h`
are timber classes. A material with any other name is `Unknown` and is left unchecked, with a
warning.

$$f_y$$ follows EN 1993-1-1 **Table 3.1** for the section's thickest plate, including the lower value
for plates thicker than 40 mm:

| Grade | $$t \le 40\ \text{mm}$$ | $$40 < t \le 80\ \text{mm}$$ |
| --- | --- | --- |
| S235 | 235 | 215 |
| S275 | 275 | 255 |
| S355 | 355 | 335 |
| S450 | 440 | 410 |

## 💡 Axes

Alpaca4d's local axes, as in [Beam Forces](beam-forces.md): local *y* along the depth of the
section as drawn, local *z* across it. For an I that makes **bending about z the major axis** —
EN 1993-1-1's y-y — and **ShearY** the shear along the web. So `BendingZ` and `BucklingZ` are the
major axis of an I, `BendingY` and `BucklingY` the minor.

## 💡 What is checked

| Check | Clause | How |
| --- | --- | --- |
| Class | 5.5, Table 5.2 | Every flange, web and wall, for the stress it carries at each integration point |
| Axial | 6.2.3, 6.2.4 | $$N/(A f_y/\gamma_{M0})$$ |
| Shear | 6.2.6, 6.2.7(9) | $$V/(A_v f_y/\sqrt{3}/\gamma_{M0})$$, the shear area from 6.2.6(3), reduced for the torsional shear stress |
| Torsion | 6.2.7 | $$\tau_t/(f_y/\sqrt{3}/\gamma_{M0})$$, St. Venant — the only torsion the analysis has |
| Bending | 6.2.5, 6.2.8 | $$M/(W f_y/\gamma_{M0})$$: $$W_{pl}$$ for Class 1 and 2, $$W_{el}$$ for Class 3. Past half the shear resistance, $$f_y$$ is reduced over the shear area — (6.30) for an I |
| Combined | 6.2.9, 6.2.10 | Class 1 and 2: the reduced plastic moments $$M_{N,Rd}$$ and the biaxial criterion (6.41), with the exponents of the shape. Class 3: the largest direct stress against $$f_y/\gamma_{M0}$$ |
| Buckling | 6.3.1 | $$N/(\chi A f_y/\gamma_{M1})$$ about each axis, for the largest compression along the beam, with the buckling curve of Table 6.2 |
| LTB | 6.3.2 | $$M/(\chi_{LT} W f_y/\gamma_{M1})$$ for every piece between lateral restraints, $$M_{cr}$$ from the beam's own moment diagram — see below |
| Interaction | 6.3.3, Annex B | (6.61) and (6.62) with the interaction factors of Annex B (method 2), the largest $$N$$ and $$M$$ along the beam |

Every cross-section check is made at **every integration point** — five along a beam — and the
worst is reported; the **Report** says where.

The reduced plastic moments by shape:

| Section | $$M_{N,Rd}$$ | Exponents in (6.41) |
| --- | --- | --- |
| [I Section](../sections/h-section.md), equal flanges | (6.36) to (6.38) | 2 on $$M_z$$, $$5n \ge 1$$ on $$M_y$$ |
| [Rectangular Hollow](../sections/rectangular-hollow.md), uniform walls | (6.39), (6.40) | $$1.66/(1 - 1.13n^2) \le 6$$ |
| [Circular](../sections/circular.md), tube or bar | $$M_{pl}(1 - n^{1.7})$$ | 2 |
| [Rectangular](../sections/rectangular.md) | $$M_{pl}(1 - n^2)$$ | 1 |
| Unequal I, uneven box, [Double L-Angle](../sections/double-angle.md) | none given | the linear sum of 6.2.1(7) |

{% hint style="info" %}
**Combined** is reported as the largest of each moment over its reduced resistance and the
left-hand side of (6.41). It is $$\le 1$$ exactly when (6.41) holds — but where (6.41) alone would turn a
member at 90% of its reduced moment into 0.81 (an exponent of 2), this reads 0.9. Some tools report
the left-hand side alone, so their number can be lower for the same member.
{% endhint %}

## 💡 Buckling curves

Table 6.2, from the shape and **Fabrication** — `Rolled` picks the rolled I and hot-finished rows,
`Welded` the welded I and cold-formed ones:

| Section | Major axis | Minor axis |
| --- | --- | --- |
| Rolled I, $$h/b > 1.2$$, $$t_f \le 40\ \text{mm}$$ | a | b |
| Rolled I, $$h/b > 1.2$$, $$40 < t_f \le 100\ \text{mm}$$ | b | c |
| Rolled I, $$h/b \le 1.2$$, $$t_f \le 100\ \text{mm}$$ | b | c |
| Rolled I, $$h/b \le 1.2$$, $$t_f > 100\ \text{mm}$$ | d | d |
| Welded I, $$t_f \le 40\ \text{mm}$$ | b | c |
| Welded I, $$t_f > 40\ \text{mm}$$ | c | d |
| Hollow, rectangular or circular, hot finished | a | a |
| Hollow, cold formed | c | c |
| Solid bar, rectangular or round | c | c |
| Double L-Angle | b | b |

From $$f_y = 460\ \text{N/mm}^2$$ the rolled I and hot-finished rows take Table 6.2's S460 column instead —
a0, a or c. An I with **unequal flanges** takes the welded rows whatever **Fabrication** says — nobody rolls
one.

Buckling may be ignored where $$\bar{\lambda} \le 0.2$$ or $$N_{Ed} \le 0.04 N_{cr}$$ (6.3.1.2(4)); the check
then reads the cross-section's compression at $$\gamma_{M1}$$.

## 💡 Lateral-torsional buckling

**$$M_{cr}$$** is worked out on the moment diagram each beam actually carries, rather than read from
tables of $$C_1$$ and $$C_2$$: the classical energy solution LTBeam uses, with the beam's lateral deflection
and twist as sine series. EN 1993-1-1 gives no formula for $$M_{cr}$$ and asks only that it allow for the
loading, the moment distribution and the restraints, which this does. Between its nodes a beam under
a uniform load carries a parabola, so the diagram through the integration points is exact. The
**Report** gives the $$C_1$$ it amounts to.

- **Restraints.** Each beam is held sideways and against twist at both ends and at equal steps no
  longer than **LengthLT** in between, and is free to rotate and warp at each of them — fork
  supports, $$k = k_w = 1$$. Each piece is checked on its own part of the diagram.
- **Longer than the beam**, **LengthLT** stands for an unrestrained length the beam is only part of,
  or for a cantilever's effective length. The rest of that length's diagram cannot be known from this
  beam, so its peak moment is taken as uniform over all of it — the most severe distribution.
- **Load height.** `Destabilising` puts the load on the extreme fibre it comes from, `Stabilising` on
  the one it goes towards; which face that is follows from the direction of the load along the beam.
- **Monosymmetric sections** — an I with unequal flanges, a pair of angles — include the Wagner
  term, with the shear centre where it is.
- **$$\chi_{LT}$$** by **6.3.2.3** for a rolled or equivalent welded I, with the recommended
  $$\bar{\lambda}_{LT,0} = 0.4$$ and $$\beta = 0.75$$ and curves b to d of Table 6.5, **without** the
  modification $$f$$ of 6.3.2.3(2) — a National Annex may allow it, and leaving it out is the safe
  side. Everything else by the general case **6.3.2.2**, curve d for anything but an I.
- Lateral-torsional buckling may be ignored where $$\bar{\lambda}_{LT} \le \bar{\lambda}_{LT,0}$$ or
  $$M_{Ed} \le \bar{\lambda}_{LT,0}^2 M_{cr}$$ (6.3.2.2(4)); **LTB** then reads the cross-section at
  $$\gamma_{M1}$$. 6.3.3 takes $$\chi_{LT}$$ from the curve all the same: compression lowers the
  moment a beam buckles at.

A tube or a round bar is the same about every axis and cannot buckle sideways. A box can, if it is
long and narrow enough.

## 💡 Bending and compression (6.3.3)

(6.61) and (6.62), the standard's y being the major axis, with Annex B's interaction factors —
Table B.2 for open sections, which can twist, Table B.1 for boxes and tubes. $$C_m$$ comes from Table B.3
on each beam's own diagram — unless its buckling length about that axis is longer than the beam, when
the diagram that matters is not the beam's and $$C_m = 1$$, or unless **Sway** is on, when it is 0.9.
$$C_{mLT}$$ is that of the piece between restraints with the lowest $$\chi_{LT}$$.

Both are reported for every beam with compression and bending, and for a beam bent about both axes
without compression — the only rule EN 1993-1-1 has that puts lateral-torsional buckling and minor
axis bending together.

## ⚠️ Class 4, and checks that could not be made

**Class 3 at low stress.** A part that fails the Class 3 limit is given the second chance of
**5.5.2(9)**: it is Class 3 after all if it meets the limit with $$\varepsilon$$ raised by
$$\sqrt{(f_y/\gamma_{M0})/\sigma_{com,Ed}}$$, $$\sigma_{com,Ed}$$ the compression it actually carries.
Without it, every point of a slender I where the moment passes through zero would read as Class 4
under the slightest axial force — the web of an IPE 300 in S355 is Class 4 in pure compression. Such
a section is checked elastically, and the component says so with a remark.

**Class 4.** A section still Class 4 after that needs the effective properties of EN 1993-1-5, which
are not worked out yet. The beam is **not checked at all** — its outputs are empty — and the
component warns.

**Class 4 for buckling only.** 5.5.2(10) forbids the second chance for member buckling, which is
classified by Table 5.2 alone. A beam whose section is Class 4 in compression gets its cross-section
checks, but its **buckling is not checked** unless $$N_{Ed} \le 0.04 N_{cr}$$ — and then **Max is empty** and
**Governing** reads `Not checked: BucklingY, BucklingZ`. A largest value over the checks that were
made would read as a verdict on the beam, and it is not one.

The component's messages:

| Message | Level | Means |
| --- | --- | --- |
| *... have a material with no design grade and are not checked* | Warning | **Type** is `Unknown`. Give the material a grade. |
| *... are Class 4 and are not checked at all* | Warning | The section is Class 4 even at the stress it carries. Outputs empty. |
| *... are Class 4 by Table 5.2 alone, so their member checks are not made and Max is empty* | Warning | Cross-section checked; buckling, LTB and 6.3.3 not. |
| *... are not doubly symmetric ... 6.3.3 covers doubly symmetric members only* | Warning | An unequal I or a pair of angles in compression and bending: no interaction, no **Max**. |
| *... use a section with no shape* | Warning | A [Generic Section](../sections/parametric-cross-section.md): no plates to check. |
| *... have checks that could not be made, so no Max* | Warning | Anything else missing — see the **Report**. |
| *... taken as Class 3 under 5.5.2(9)* | Remark | Checked, elastically, at the low stress the part carries. |
| *... beam(s) are timber, left to the Timber type* (or *steel, left to the Steel type*) | Remark | Beams of the other material, not checked by this type: use a second Utilisation of the other type for them. |
| *... timber beam(s) are not checked* | Warning | Timber type: a section that is not a solid rectangle or circle, or a grade without a strength the check needs. |
| *k_mod from the shortest load duration of each combination* | Remark | Timber type: what timber is checked with, and what it is not checked for yet. |
| *Load pattern(s) ... have no Duration* | Remark | Timber type: those patterns count as permanent. Set their duration in the [Load Pattern](../loads/load-pattern.md)'s **Duration** menu. |
| *Lengths worked out from the model count no slab or wall as a restraint* | Remark | The model has shells or solids, which the worked-out lengths ignore: give the lengths a slab or a wall shortens. |
| *The model is too large to find its bracing in* | Warning | Over about 300 000 unknowns: each member got its own length. Give the lengths. |

## 💡 Buckling lengths from the model

Where a length input is empty, each beam's $$L_{cr}$$ about *y* and *z* and its $$L_{LT}$$ come from the
geometry of the model, in three steps.

1. **Members.** Beams that run on in line, kinked by less than 10° where they meet, are one member.
   A change of section does not split one, so the lengths stay put while the
   [Section Optimiser](../optimisation/section-optimiser.md) changes sections.
2. **Where the structure holds each node.** The model is taken as pin-jointed: each member pushes and
   pulls only, and supports, constraints and links hold what they hold. A direction a node can move
   in without stretching anything is free; the rest are held. Bracing, a braced floor and a
   [Rigid Diaphragm](../constraints/diaphragm.md) all hold nodes this way.
3. **Held points and lengths.** Along each member, across each of its local axes, a joint is held
   when the structure holds it within 45° of that axis, or when it sits inside another member that
   bends that way about its strong axis and is held either side: a secondary beam on a main beam, a
   purlin on a rafter. A beam's length is then:
   - the distance between the held points either side of it, along the member;
   - twice the distance to the last held point, from a free end — a cantilever;
   - twice each storey, from a held base up a column whose floors are not held — a sway frame;
   - the whole member, where nothing holds it.

Each beam takes the restraints across its own local axes, so a column turned 90° swaps its two
lengths. $$L_{LT}$$ is the length about the axis the section is weak about.

Good to know:

- **Slabs and walls hold nothing here.** A beam under a slab is taken as free sideways, which is safe
  but long: give **LengthY** or **LengthLT** by hand, or tie the floor with a
  [Rigid Diaphragm](../constraints/diaphragm.md).
- **Sway columns get twice the storey height.** A column on a pinned base under a flexible beam can
  need more; with a second-order analysis that includes the sway imperfections, EN 1993-1-1 5.2.2(7)
  lets you give the storey height instead.
- A pin-jointed frame ignores the stiffness of its joints, so most lengths are on the safe side.

## 💡 Timber, EN 1995-1-1

The **Timber** type checks a beam whose material is an EN 338 class (C14 to C50, D30 to D70) or an
EN 14080 glulam class (GL20h to GL32h, GL20c to GL32c) to EN 1995-1-1, with the recommended values
throughout.
Its section must be a solid [Rectangular](../sections/rectangular.md) or a solid
[Circular](../sections/circular.md) section; any other is left unchecked, with a warning. $$M_z$$ bends
across the rectangle's **Height**, $$M_y$$ across its **Width**.

Every design strength is $$f_d = k_{mod} f_k/\gamma_M$$ (2.14):

- **$$k_{mod}$$**, Table 3.1 — the **kmod** output — from the beam's **ServiceClass** (Design menu, 1 unless given) and the
  **duration of the loads**: the shortest among the load patterns of the combination checked
  (3.1.3(2)). Each pattern's duration is set in its [Load Pattern](../loads/load-pattern.md)'s
  **Duration** menu. A pattern left **Not set** counts as permanent, the lowest $$k_{mod}$$, and the
  component names it in a remark — so a model whose patterns have no duration is checked on the
  safe side.

  | Service class | Permanent | Long-term | Medium-term | Short-term | Instantaneous |
  | --- | --- | --- | --- | --- | --- |
  | 1, 2 | 0.60 | 0.70 | 0.80 | 0.90 | 1.10 |
  | 3 | 0.50 | 0.55 | 0.65 | 0.70 | 0.90 |

- **$$\gamma_M$$**, Table 2.3: 1.3 for solid timber, 1.25 for glulam, 1.0 in a combination of type
  `Accidental` from [Load Combination](../loads/load-combination.md) — or the **γM** given.
- **$$k_h$$** on $$f_{m,k}$$ and $$f_{t,0,k}$$ for a member less deep than the reference:
  $$(150/h)^{0.2} \le 1.3$$ for solid timber up to $$\rho_k$$ 700 kg/m³ (3.1),
  $$(600/h)^{0.1} \le 1.1$$ for glulam (3.2), with the depth each moment bends across, and the
  largest side in tension.

| Check | Clause | How |
| --- | --- | --- |
| Axial | 6.1.2, 6.1.4 | $$\sigma_{t,0,d}/f_{t,0,d}$$, or $$\sigma_{c,0,d}/f_{c,0,d}$$ |
| Shear | 6.1.7 | $$1.5 V/(k_{cr} A)$$ — $$4V/(3 k_{cr} A)$$ for a circle — against $$f_{v,d}$$, $$k_{cr} = 0.67$$ |
| Torsion | 6.1.8 | $$\tau_{tor,d}$$ against $$k_\text{shape} f_{v,d}$$: $$1 + 0.15 h/b \le 2$$ for a rectangle, 1.2 for a circle |
| Bending | 6.1.6 | $$\sigma_{m,d}/f_{m,d}$$ about each axis |
| Combined | 6.1.6, 6.2.3, 6.2.4 | (6.11)-(6.12) in bending, (6.17)-(6.18) with tension, (6.19)-(6.20) with compression; $$k_m = 0.7$$ for a rectangle, 1.0 for a circle |
| Buckling | 6.3.2 | $$\sigma_{c,0,d}/(k_c f_{c,0,d})$$ about each axis, for the largest compression along the beam; $$\beta_c$$ 0.2 for solid timber, 0.1 for glulam |
| Interaction | 6.3.2 | (6.23) and (6.24) at every integration point with the largest compression; left to (6.19)-(6.20) when $$\lambda_{rel} \le 0.3$$ about both axes, as 6.3.2(2) says |
| LTB | 6.3.3 | (6.33) $$\sigma_{m,d}/(k_{crit} f_{m,d})$$, and (6.35) with compression, $$k_c$$ about the minor axis |

**$$\sigma_{m,crit}$$** is $$M_{cr}/W$$ "according to the classical theory of stability, with 5-percentile
stiffness values" (6.3.3(2)): $$M_{cr}$$ is worked out on the beam's own moment diagram, as for steel —
fork supports every **LengthLT**, the load at the height **Load** gives — with $$E_{0{,}05}$$ and
$$G_{0{,}05}$$. For a uniform moment it is (6.32) exactly; for a uniform load it is within 1.4% of
Table 6.1's $$l_{ef} = 0.9\,l$$. $$G_{0{,}05}$$ is tabulated for glulam (540 N/mm²) and
$$G_\text{mean} E_{0{,}05}/E_{0,\text{mean}}$$ for solid timber.

The [Wave Roof Hall](https://alpaca4d.github.io/examples/wave-roof-hall/) example checks glulam arches
and purlins on the Timber type and their steel frame on the Steel type, over six ULS combinations.

{% hint style="info" %}
**Every combination is checked, serviceability ones too**, each with $$k_{mod}$$ for its own patterns:
name the ultimate ones in **Combination** to check only those. A model without combinations has
all its patterns acting at once, and the shortest of them sets $$k_{mod}$$.
{% endhint %}

## 💡 Concrete, EN 1992-1-1

A first look at a design, for beams and columns with a [Concrete Section](../sections/concrete-section.md):
the forces come from the analysis, in which the section is elastic gross concrete, and are checked
against what its bars and stirrups resist.

- **The section (6.1)** is checked against its $$N$$-$$M_y$$-$$M_z$$ domain: every combination of axial
  force and bending about both axes it carries without a fibre passing its ultimate strain — the
  [Interaction Domain](../moment-curvature/interaction-domain.md)'s sweep, here with EN 1992-1-1's own
  design laws: the parabola-rectangle at $$f_{cd}$$ for the concrete, net of the bars (3.1.7), and the
  bilinear law with a horizontal top at $$f_{yd}$$ for the steel, held to
  $$\varepsilon_{ud} = 0.9 \varepsilon_{uk}$$ (3.2.7). No OpenSees run: the laws are drawn, and the
  domain is drawn as levels of constant $$N$$, more of them where it bends, each the convex hull of its
  points — only the levels a check needs, those around $$N = 0$$ for a beam, a few hundredths of a
  second, kept for the next — after which a check takes
  microseconds. Drawn inside the domain, it errs on the safe side, by under 1.2 %
  against the domain traced at 720 points a level. Against hand calculations of the stress block —
  beams, a T sagging and hogging, columns at two axial forces — it agrees within 0.3 %. The same
  check sizes bars in the [Section Optimiser](../optimisation/section-optimiser.md).
- **Columns (5.8)**: the members are the ones the buckling lengths come from — beams in line one
  member — and each piece of a member between restraints is a column with its own $$l_0$$. Every
  station of every beam in it is checked with $$N$$ of the piece, its own first-order moments, the
  imperfection $$e_i = l_0/400$$ (5.2(7)) and, where $$\lambda$$ passes $$\lambda_{lim}$$ (5.8.3.1), the
  second-order moment $$N e_2$$ of nominal curvature (5.8.8), with $$d = h/2 + i_s$$; both spread along
  the piece as it bows, $$\sin(\pi \xi)$$ between restraints, in full on an unbraced piece. Between
  restraints the first-order moment is raised to (5.32)'s $$M_{0e}$$ as far as that bow reaches, and an
  end keeps its $$M_{02}$$. The imperfection about one axis at a time (5.8.9(2)); the two directions on
  their own or together as 5.8.9(3) says; the moment about the imperfect axis at least $$N e_0$$. So a
  member whose pieces have sections of their own has each checked under its own share. Only upright
  members, and others under at least $$0.1 A_c f_{cd}$$ of compression, are columns: a beam's few kN of
  axial force is left to **Combined**.
- **Shear (6.2)** in each direction, with the face the moment stretches: $$d$$ from the other face to
  the stretched bars, $$b_w$$ the web (a circle's $$\pi D/4$$), $$z = 0.9 d$$, $$\rho_l$$ from the
  stretched bars. The stirrups given resist $$V_{Rd,s}$$ at the $$\cot\theta$$ between 1 and 2.5 that
  gives most, $$V_{Rd,max}$$ its cap; the stirrups needed are at the flattest strut $$V_{Rd,max}$$ allows.
- **Not checked**: torsion, punching, cracks and deflection, anchorage and laps, and a column's links
  (9.5.3).

Benchmarks: `Alpaca4d.Test/ConcreteCheck` holds the hand calculations; the
[Concrete Frame](https://alpaca4d.github.io/examples/concrete-frame/) example checks a two-storey
frame end to end.

## 💡 Sharp corners

The check uses the section the analysis used. An [I Section](../sections/h-section.md) — including
the [Steel Section Library](../sections/library.md) profiles — has **no root radius**, and a hollow
section no corner radius. Against a rolled catalogue section that makes $$A$$ and $$W_{pl}$$ a few percent
low (an IPE 300's $$W_{pl,y}$$ is 602 cm³ against the catalogue's 628) and a web's $$c/t$$ a little high:
all on the safe side. Box walls are classified on their flat width $$h - 3t$$, as the section tables do for
hot-finished tubes.

## 📈 When to use it

**Use it when**

- You want to know whether steel, timber or reinforced concrete members are big enough, and which
  check governs.
- You are sizing members: feed **Max** back into a section choice.

**Do not use it when**

- The member is a pair of angles or an unequal I in compression, where torsional-flexural
  buckling or 6.3.4 may govern → check those yourself; this component does not yet.
- You only want the stresses → [Beam Stresses](beam-stresses.md).

## ✅ How it is checked

The rules are set against published worked examples, each in its own units and to the digits
printed:

| Source | Member | Checked |
| --- | --- | --- |
| JRC 2014, *Eurocodes — Design of steel buildings with worked examples*, Example 1 | HEB 340 column, S355 | class, $$N_{c,Rd}$$, $$\bar{\lambda}$$, curves, $$\chi$$, $$N_{b,Rd}$$ |
| ibid., Example 2 | IPE 400 beam, S355 | class, $$M_{pl,Rd}$$, $$V_{pl,Rd}$$, shear area, shear buckling limit |
| Gardner & Nethercot, *Designers' Guide to EN 1993-1-1*, Example 6.6 | UKB 457×191×98, S275 | class, $$N_{pl,Rd}$$, $$M_{pl,Rd}$$, $$M_{N,y,Rd}$$ |
| ibid., Example 6.7 | CHS 244.5×10 column, S355 | **end to end through Alpaca4d's own section**: class, $$N_{cr}$$, $$\bar{\lambda}$$, $$\chi$$, $$N_{b,Rd}$$, utilisation 0.71 |
| Structville, *Design of steel columns for biaxial bending* | UKC 254×254×89, S275 | $$M_{N,y,Rd}$$, $$M_{N,z,Rd}$$, $$\beta$$, (6.41), $$\chi$$ |
| ECCS No. 119, Worked Example 5, as SOFiSTiK verification DCE-EN24 | IPE 500, S235, 3.75 m | $$M_{cr,0}$$ 895 kNm, **$$C_1$$ 1.194 of a −100 / 199 / −100 kNm diagram** against SOFiSTiK's eigenvalue analysis, $$\bar{\lambda}_{LT}$$, $$\chi_{LT}$$ by 6.3.2.2 |
| Schneider, *Bautabellen für Ingenieure*, Example 8-41, as SOFiSTiK verification DCE-EN29 | HEA 200 beam-column, S235, 8 m held at mid-length | $$\bar{\lambda}$$, $$\chi$$, $$N_{cr}$$, $$\bar{\lambda}_{LT}$$, $$\chi_{LT}$$ by 6.3.2.3, $$C_{my}$$, $$C_{mLT}$$, $$k_{yy}$$, $$k_{zy}$$, (6.61) 0.96, (6.62) 0.79 — and end to end through Alpaca4d's own HEA 200 |

The critical moment is also held to the closed forms — uniform moment, doubly and singly
symmetric — and to the $$C_1$$ and $$C_2$$ of ENV 1993-1-1 Annex F. Then every shape against hand formulas,
members worked by hand, and the whole chain — a recorder file solved by OpenSees, read and checked.

**Timber** is set against Swedish Wood, *Design of timber structures, Volume 3: Examples* (edition
3:2022, EN 1995-1-1 without a National Annex), to the digits printed:

| Source | Member | Checked |
| --- | --- | --- |
| Example 3.1 | C24 joist 45 × 220, 4.5 m | $$k_{mod}$$, $$k_h$$, $$f_{m,d}$$ 14.8, $$f_{v,d}$$ 2.46, $$V_{Rd}$$ 10.9 kN, bending 0.94, shear 0.41 |
| Example 3.4 | GL30c beam 115 × 630, 10 m | $$\gamma_M$$, $$k_h$$, $$W_y$$, $$f_{m,y,d}$$ 19.20, $$f_{v,d}$$ 2.24, bending 0.51, shear 0.22; $$\sigma_{m,crit}$$ 19.1, $$\lambda_{rel,m}$$ 1.25, $$k_{crit}$$ 0.62, $$M_{Rd}$$ 90.6 kNm from the book's own $$\sigma_{m,crit}$$ |

{% hint style="info" %}
For Example 3.4's lateral-torsional buckling Utilisation reads **1.10** where the book has **0.82**,
on the safe side, for two reasons. Its point load at mid-span puts a triangle in the moment diagram,
not a parabola, so the peak moment is taken as uniform over **LengthLT** ($$C_1 = 1$$), where Table 6.1
credits the point load with $$l_{ef} = 0.8\,l$$. And $$\sigma_{m,crit}$$ comes from (6.32), with glulam's
$$G_{0{,}05} = 540\ \text{N/mm}^2$$ and the section's own torsion constant, where the book uses (6.33) —
written for solid softwood — which implies $$G/E = 1/16$$ against glulam's 1/20: about 20% higher for
this section.
{% endhint %}

It is also held to Tables 2.3 and 3.1, $$k_h$$, $$k_c$$, $$k_{crit}$$ and $$k_\text{shape}$$ value by value;
to EN 338:2016 and EN 14080 for the classes; every output of solid, glulam and round members to the expressions
written out by hand; $$M_{cr}$$ to (6.32) and to Table 6.1; the load duration from the patterns through
each combination; and the whole chain, three timber cantilevers solved by OpenSees.

{% hint style="info" %}
End to end, the Schneider column reads **1.00** for (6.61) against the book's 0.96: Alpaca4d's
HEA 200 has no root radii, so its area is 5% low. $$M_{cr}$$ comes out at 256 kNm against the book's
220.9, because the book's load-height term is DIN 18800's fixed $$0.5 z_p$$ whatever the diagram. Most
of each half's moment comes from the reaction, not from the top-flange load. With the load at the
shear centre the two agree: $$C_1$$ 1.336 against the book's $$\zeta = 1.35$$.
{% endhint %}
