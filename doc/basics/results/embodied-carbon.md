# Embodied Carbon

The embodied carbon of a model, in kgCO₂e: each element's material matched to a building product of
**Boverket's climate database** (Sweden's generic climate data, published as open data), and its
volume weighed at that product's density. It needs no analysis: an assembled model is enough.

## 🔧 Grasshopper component

`Embodied Carbon (Alpaca4d)` — **Alpaca4d ▸ 08_NumericalOutput**

<figure><img src="../../.gitbook/assets/components/embodied-carbon.png" alt="Carbon component" width="498"><figcaption></figcaption></figure>

### Inputs

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| AlpacaModel | `AlpacaModel` | Model | — | The model, from [Assemble Model](../assemble.md) or an analysis. It is measured, not analysed. |
| Carbon | `Carbon` | Text (list) | *(empty)* | Your own values, one per line: `name = value`. The name is a material's (`S355`, `C30_37`, `GL24h`), or a family: `Steel`, `Concrete`, `Rebar`, `Timber`, `Sawn`, `Glulam`, `CLT`. The value is A1-A3 in kgCO₂e/kg, from an EPD (`S355 = 1.13`), or another of Boverket's products by its resource ID (`Concrete = 6000000033`). A material's own name wins over its family. A value of yours is weighed at the material's own density, as an EPD is per kg of your product; a Boverket product at Boverket's density. A4 and A5 still come from the Boverket product the material is matched to. |
| Rebar | `Rebar` | Text (list) | `100` | Reinforcement taken to be in concrete that has no bars of its own, in kg/m³: one rate for all (`100`), or a rate by the element's kind, one per line: `Column = 225`, `Beam = 150`, `Slab = 92`, `Wall = 65`, `Shell`, `Solid`. A kind not given takes the plain rate. A column is a beam within 30° of vertical; a slab a shell within 30° of horizontal, a wall one within 30° of vertical. A [Concrete Section](../sections/concrete-section.md)'s bars and stirrups, a fibre section's steel fibres and a layered shell's steel layers are counted as they are instead. Not added to precast concrete, whose values include it. `0` for plain concrete. |
| Connections | `Connections` | Number | `0` | Added to the structural steel's mass for its connections, in %. |

### Menu

Each dropdown has its name above it, and says what it does when you hover over it.

| Menu | Choices | What it does |
| --- | --- | --- |
| Value | **Conservative**, Typical | Boverket gives a typical A1-A3 for the Swedish market and a conservative one, 1.25 times higher. A Swedish climate declaration with generic data takes the conservative one. |
| Modules | **A1-A3**, A1-A5 | What **Total**, **Carbon** and **ElementCarbon** add up: the product stage alone, or with transport to site (A4) and the material wasted on site (A5). The **A1-A3**, **A4** and **A5** outputs give each module apart whichever you pick; this picks the one number to optimise or colour by. |
| Steel | **80 % primary**, Scrap-based | Which of Boverket's structural steels: mostly from iron ore, or from scrap in an electric arc furnace. Rebar is always scrap-based. |
| Concrete | **Standard**, Climate-improved, Precast, Precast, climate-improved | Ready-mix concrete of each element's class, standard or climate-improved; or precast elements of each element's kind, their reinforcement included, so no **Rebar** is added. |
| Group by | **Material**, Section, Product, Element | What each row of **Groups**, **Mass**, **A1-A3**, **A4**, **A5**, **Biogenic** and **Carbon** adds up: a material each (`S355`, `C30_37`, `Rebar allowance 100 kg/m³`), a bill of materials; a section each, its concrete, steel layers and rebar together, to compare sections; a Boverket product each, as a climate declaration lists them; or an element each. Every choice gives the same **Total**. |

### Outputs

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| Total | `Total` | Number | The model's embodied carbon for the modules picked, in kgCO₂e. Wire it into [NL-Opt](../optimisation/non-linear-optimisation.md) as the objective, or into the Explorer. |
| Groups | `Groups` | Text (list) | The rows, by the **Group by** menu: materials, sections, products or elements. |
| Mass | `Mass` | Number (list) | Each row's mass in kg: at the density Boverket's values are per kg of, or at the material's own for a value given in **Carbon**. |
| A1-A3 | `A1-A3` | Number (list) | Each row's product stage, in kgCO₂e: raw materials, transport to the factory, making the product. |
| A4 | `A4` | Number (list) | Each row's transport to site, in kgCO₂e, over Boverket's generic distance for each product. |
| A5 | `A5` | Number (list) | Each row's material wasted on site, in kgCO₂e: (waste factor - 1) x (A1-A3 + A4). Not the site's energy, which depends on the site rather than the structure. |
| Biogenic | `Biogenic` | Number (list) | CO₂ stored in each row's timber, in kgCO₂: mass x biogenic carbon x 44/12. Reported apart, never taken off the total. |
| Carbon | `Carbon` | Number (list) | Each row's carbon for the modules picked, in kgCO₂e. |
| Element | `Element` | Element (list) | The elements reported, in the same order as ElementCarbon. |
| ElementCarbon | `ElementCarbon` | Number (list) | Each element's carbon for the modules picked, in kgCO₂e, to colour the model by. |
| Report | `Report` | Report | The table: each row's Boverket product and resource ID, its factor, where the factor came from, and what was assumed. A Panel shows the text; Deconstruct Anything splits it into values. |

## 💡 How it counts

Carbon is quantity times a factor per kg, as IStructE's *How to calculate embodied carbon* sets out:

1. Each element is measured: a beam's length times its section's area, a shell's area times its
   thickness (each layer of a layered shell apart), a solid's volume.
2. Its material is matched to one of Boverket's products:

   | Material | Boverket product |
   | --- | --- |
   | Steel S235 to S450, beams and shells | Structural steel, all sorts, 80 % primary material (`6000000150`), or 100 % scrap-based (`6000000151`) |
   | Concrete C20/25 to C60/75 | Ready-mix concrete for buildings of the same class, standard or climate-improved |
   | Concrete C12/15 and C16/20 | C20/25, with a remark: an overestimate |
   | Concrete C70/85 to C90/105 | C60/75, with a remark: **an underestimate** |
   | Concrete of no known class | C30/37, with a remark |
   | Precast concrete | By the element: a column (a beam within 30° of vertical) as Columns, another beam as Beams slack-reinforced, a slab as Solid floor structure, a wall as Solid interior wall panel, anything else as Precast reinforced concrete, other |
   | Reinforcement B400 to B500, and steel inside concrete | Steel rebar, 100 % scrap-based (`6000000154`) |
   | Timber C14 to C50, beams | Sawn timber, coniferous (`6000000007`) |
   | Glulam GL20 to GL32, beams | Glulam (`6000000168`) |
   | Timber shells | Cross-laminated timber (`6000000167`) |
   | Hardwood, D-grades | Sawn timber, with a remark: Boverket has softwood only |
   | Anything else | No product: shown as a row with no factor and a warning, never as a silent zero. Give it a value in **Carbon**. |

3. The volume is weighed at the density the product's values are per kg of: 2 350 kg/m³ for
   ready-mix concrete, 455 for sawn timber, 434 for glulam, 465 for CLT, 7 850 for steel.
   Alpaca4d's own densities are for the analysis: its concrete's 2 500 kg/m³ has the
   reinforcement in it, which is counted here apart. A value given in **Carbon** is per kg of
   your product, and is weighed at the material's own density: give concrete plain concrete's,
   about 2 400 kg/m³, or its reinforcement is counted twice - a remark says so.
4. A1-A3 is the mass times the factor; A4 the mass times Boverket's A4 per kg; A5 the waste
   factor less one, times A1-A3 and A4.

Boverket does not tell hot-rolled sections, plate and hollow sections apart: all structural steel
has one value. Give your own for each in **Carbon** when you have them from an EPD.

{% hint style="info" %}
The values are a copy of Boverket's climate database, version 02.07.000 (January 2026), bundled
with Alpaca4d; the Report names the version. Boverket asks to be credited as the source when its
data is used: *Boverket, klimatdatabas*. Its values are generic ones for the Swedish market; a
product's own EPD, given in **Carbon**, is closer for a known supplier.
{% endhint %}

## ✅ Checked against published worked examples

Two published calculations were rebuilt in Alpaca4d and counted with their own factors in **Carbon**:

| | Published | Embodied Carbon |
| --- | --- | --- |
| LUSAS 22.0, five storeys, RC scheme, A1-A3 | 316 118 kgCO₂e | 316 118 kgCO₂e |
| LUSAS 22.0, five storeys, steel-composite scheme, A1-A3 | 332 687 kgCO₂e | 332 687 kgCO₂e |
| IStructE pavilion, A1-A3 | 125.1 tCO₂e, to 0.1 t | 124.9 tCO₂e |

The [Embodied Carbon benchmark](../../benchmark/embodied-carbon.md) gives the models, every quantity
and the LUSAS definition to download.

## 📈 When to use it

**Use it when**

- You want the embodied carbon of a structural scheme early, to compare options: steel against
  timber, a lower concrete class, climate-improved concrete.
- You want carbon as an objective: wire **Total** into [NL-Opt](../optimisation/non-linear-optimisation.md).
- You need the structure's A1-A5 for a climate declaration, with generic data.

**Not for**

- A whole-building assessment: finishes, services and the site's energy are not in the model.
- The use stage and end of life (B, C, D modules).
