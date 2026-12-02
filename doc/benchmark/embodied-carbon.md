# Embodied Carbon

Two published embodied carbon calculations, rebuilt in Alpaca4d and counted by
[Embodied Carbon](../basics/results/embodied-carbon.md) with the same carbon factors: LUSAS's worked
example of a five-storey building in two schemes, and IStructE's worked example of a pavilion. Every
quantity is measured from the Alpaca4d model, and every Alpaca4d value on this page comes from running
the definitions, nothing typed in by hand.

## 1. LUSAS: a five-storey building, RC and steel-composite

The worked example *Embodied carbon calculator* of LUSAS 22.0 compares two schemes for one building
at concept stage, modules A1-A3, with the UK average factors of IStructE (2022). Its bill of materials
lists every length, area, volume and mass by geometric attribute, and its calculator tables the carbon
of each; the layout below is read off them.

| | |
| --- | --- |
| Building | 24 × 18 m, five storeys of 4 m; 2 160 m² of floor |
| RC scheme | C32/40 flat slab 0.3 m, in 6 × 6 panels a floor; four corner columns 0.3 × 0.3 m and four internal ones 0.5 × 0.5 m a storey; four shear walls 4 m long on the long sides and four 3 m long on the short ones a storey |
| Steel-composite scheme | S355 frame on an 8 × 6 m grid: UKC 203x203x60 corner columns, UKC 254x254x73 edge and internal ones; UKB 457x191x74 primaries every 8 m; UKB 457x191x67 secondaries every 3 m; CHS 139.7x5 chevrons in an 8 m and a 6 m bay of each face; ComFlor 60 deck, 0.138 m³ of C25/30 per m² |
| Factors, kgCO₂e/kg | concrete C32/40 0.12, C25/30 0.1; reinforcement and mesh 0.76; steel sections 1.74; deck profile 2.83 |
| Reinforcement | RC: 225 kg/m³ in columns, 92 in the slab, 65 in walls; deck: A252 mesh 28 kg/m³, the profile 72 kg/m³ of slab |
| Concrete density | 2 548.42 kg/m³, LUSAS's (25 kN/m³) |

In Alpaca4d, each factor goes in the **Carbon** input (`Concrete = 0.12`, `Rebar = 0.76`), so every
material is weighed at its own density, the reinforcement in **Rebar** by kind (`Column = 225`,
`Slab = 92`, `Wall = 65`), and the deck is a [Layered Shell Section](../basics/sections/layered-shell.md):
the concrete, with the profile as a steel layer of LUSAS's 72 kg/m³.

### 1.1 Benchmark

| | Elements | LUSAS | Alpaca4d | Difference |
| --- | --- | --- | --- | --- |
| RC scheme | 260 | 316 118 kgCO₂e = 146.4 kgCO₂e/m² | 316 118 kgCO₂e = 146.4 kgCO₂e/m² | 0.00% |
| Steel-composite scheme | 630 | 332 687 kgCO₂e = 154.0 kgCO₂e/m² | 332 687 kgCO₂e = 154.0 kgCO₂e/m² | 0.00% |

Every row of LUSAS's tables matches: each volume and each mass (the steel within 0.05%, the section
areas being taken from the steel tables to three figures), and the carbon of each geometric attribute.
The element counts are LUSAS's feature counts.

{% hint style="info" %}
**What the worked example leaves open.** Where the columns, walls and braces stand is not given, but
carbon reads only their lengths and areas: the chevrons, in a 6 m and an 8 m bay, have LUSAS's mean
brace of (5.000 + 5.657) / 2 = 5.328 m. The shear walls are named 0.25 and 0.2 m thick, but LUSAS
counts them at 0.3 m - 72 m³ for 240 m², 96 m³ for 320 m² - and the definition does too; at their
names' thickness, the RC scheme would have 44 m³ less concrete, 15.6 tCO₂e less. The text gives the
concrete as C32/37 and the steel factor as 0.1740, the model C32/40 and 1.74.
{% endhint %}

{% hint style="warning" %}
**Reinforcement counted twice.** LUSAS weighs concrete at 25 kN/m³, a reinforced concrete's self-weight,
and adds the reinforcement on top, so its steel is in both. Embodied Carbon says so in a remark when a
value of yours is weighed at such a density. For your own models, give the concrete material plain
concrete's density, about 2 400 kg/m³, when the reinforcement is counted apart; with Boverket's values,
it weighs ready-mix concrete at Boverket's 2 350 kg/m³ whatever the material's density.
{% endhint %}

### 1.2 Download Grasshopper benchmark file

[embodied-carbon-lusas](https://raw.githubusercontent.com/Alpaca4d/alpaca4d.github.io/main/doc/benchmark/embodied-carbon/embodied-carbon-lusas.gh)

Both schemes, each in its group: the geometry typed in as lines and as rectangles that Mesh Plane
meshes, the materials and sections named as LUSAS's attributes, Assemble Model and Embodied Carbon
grouped by section, beside panels with LUSAS's totals. No analysis is run, so no licence is needed.

## 2. IStructE: a pavilion, A1-A5

The worked example *Quick embodied carbon calculation* in IStructE's *A brief guide to calculating
embodied carbon* (The Structural Engineer, July 2020): a single-storey braced steel frame on a 42 × 16 m
grid, a 120 mm ground-bearing slab on 24 pads 1.5 × 1.5 × 0.4 m and a 150 mm CLT roof, 792 m², with UK
factors. The guide sets the steel at 30 kg/m² with its connections; the frame here has one section
whose area makes it weigh that.

| | IStructE | Alpaca4d, the guide's A1-A3 factors in **Carbon** | Alpaca4d, Boverket's values |
| --- | --- | --- | --- |
| Concrete, CLT, steel, rebar | 116.6 m³, 118.8 m³, 23.8 t, 10.5 t | the same, measured from the model | the same |
| A1-A3 | 125.1 tCO₂e | 124.9 tCO₂e | 129.9 tCO₂e |
| A1-A5 | 140.6 tCO₂e, A5 waste only | 138.6 tCO₂e | 143.4 tCO₂e = 181 kgCO₂e/m² |
| CO₂ stored in the CLT | 97.4 t | 95.8 t | 89.1 t |

A1-A3 matches the guide's to its rounding: the guide prints each material to 0.1 t from masses rounded
to 0.1 t. A4 and A5 differ because Embodied Carbon takes them from Boverket: Boverket counts 5% of steel
wasted on site where the guide counts 1%, and its CLT is Swedish where the guide's comes from elsewhere
in Europe. The stored CO₂ differs by the carbon content of the wood: Boverket's 0.44 kg C/kg gives
1.613 kgCO₂/kg, the guide 1.64. With Boverket's values, CLT is weighed at Boverket's 465 kg/m³.

## ⚙️ How the numbers were produced

Counted on 1 December 2026 with Alpaca4d 0.12.0 and Boverket's climate database 02.07.000, in Rhino 8.
Both buildings were built from the real components and solved by scripts running inside Rhino, and the
LUSAS definition offered above was built and solved the same way: the values in the tables are
Embodied Carbon's own output. The scripts are in the Alpaca4d repository, in `Alpaca4d.Test/Carbon/`.

## 📚 References

- LUSAS, *Worked Example: Embodied carbon calculator*, LUSAS 22.0 documentation, Finite Element Analysis
  Ltd.
- J. Orr, O. Gibbons, W. Arnold, "A brief guide to calculating embodied carbon", *The Structural
  Engineer* 98 (7), July 2020, pp. 22-27.
- O. P. Gibbons, J. J. Orr, W. Arnold, *How to calculate embodied carbon*, 3rd edition, IStructE, 2025.
- Boverket, *Boverkets klimatdatabas*, version 02.07.000, January 2026.
