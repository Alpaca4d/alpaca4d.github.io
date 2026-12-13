# Material Database

The **material database** turns a standard grade name into an elastic material, so you do not
have to type $$E$$, $$G$$, $$\nu$$ and $$\rho$$ by hand.

## 🔧 Grasshopper component

`Material Library Elastic (Alpaca4d)` — **Alpaca4d ▸ 00_Material**

<figure><img src="../../.gitbook/assets/components/material-library-elastic.png" alt="Material Library Elastic component" width="348"><figcaption></figcaption></figure>

### Options

Three dropdowns live on the component body, under the **Library** menu:

| Dropdown | Values | Default |
| --- | --- | --- |
| **Type** | Steel, Concrete, Timber, Plastic, Reinforcement — plus any type found in a custom database | `Steel` |
| **Grade** | `All`, then the grades of the selected type | `S235` |
| **Model** | `Uniaxial` or `nD` | `Uniaxial` |

Set **Grade** to `All` for every grade of the type as a list, in the order the database lists
them — weakest first for steel, `S235` to `S450`. Pick from it with List Item and a slider to
let an optimisation choose the grade. Connect a Panel to the output to read the list: each
material shows as its name.

Built-in grades:

| Type | Grades |
| --- | --- |
| Steel | S235, S275, S355, S450 |
| Concrete | C12_15 to C90_105 (EN 1992-1-1 Table 3.1), and C28_35 and C32_40 |
| Timber | GOB_Green_Oak; C14 to C50 and D30 to D70 (EN 338:2016); GL20h to GL32h and GL20c to GL32c (EN 14080) |
| Plastic | PVC, HDPE, PE, PP, PS, PET, PC, PLA, PVA, PTFE, PEEK, PVDF |
| Reinforcement | B400A, B400B, B400C, B450A, B450C, B500A, B500B, B500C, B550B (EN 1992-1-1 3.2 and Annex C) |

### Inputs

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| Material Name | `Name` | Text | *(empty)* | Type a grade name directly, e.g. `S235`. **Overrides the dropdowns** and moves them to match. With several names the dropdowns show `---`, and Type shows the type when they share one. An unknown name is an error, not a fallback. |
| DatabasePath | `DBPath` | Generic | *(empty)* | Path to a custom JSON database with the same schema as the built-in ones. Its type is merged into the **Type** dropdown, and takes priority over a built-in type of the same name. |
| Colour | `Colour` | Colour | *(empty)* | The colour the material is drawn in when [Model View](../visualisation/model-view.md) colours the elements **by material** — every grade of the list, with **Grade** set to `All`. Left empty, Model View gives each material a colour of its own. Display only: the analysis never reads it. |

### Outputs

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| Material | `Material` | Material | A [Uniaxial](Uniaxial.md) material when **Model = Uniaxial**, an [nD](ND.md) `ElasticIsotropic` material when **Model = nD**. With **Grade** set to `All`, a list of them, one per grade. |

## 💡 How the properties are derived

Each database entry stores `E` and `G` in **MPa** and `rho` in **kg/m³**. The component:

1. Converts `E` and `G` to `kN/m²` by ×1000.
2. Passes `G` through unchanged: the beams' shear and torsion stiffness use the database's own `G`.
3. Derives Poisson's ratio from the pair, `ν = E/(2G) − 1`, when it falls between 0 and 0.5. Steel
   and concrete do (0.3 and 0.2). Timber does not: its `E_mean/G_mean` is about 16, because timber
   is not isotropic, so its `ν` is set to 0.35.
4. Passes `rho` through unchanged.

An nD material reaches OpenSees as `E` and `ν` only (`nDMaterial ElasticIsotropic`), so a shell or
solid of timber is isotropic, with a shear modulus of $$E/2.7$$, much stiffer in shear than the
grade's $$G_\text{mean}$$.

The grade name becomes the material name.

## 💡 Design grade

For a steel grade the material also carries its **design grade** — $$f_y$$ and $$f_u$$ from EN 1993-1-1
Table 3.1, including the lower values for plates thicker than 40 mm — which
[Utilisation](../results/utilisation.md) checks the beam against. A timber class carries its
characteristic strengths and stiffnesses — $$f_{m,k}$$, $$f_{t,0,k}$$, $$f_{c,0,k}$$, $$f_{v,k}$$,
$$E_{0{,}05}$$, $$G_\text{mean}$$, $$\rho_k$$ — for the EN 1995-1-1 check, and whether it is solid
timber or glulam. The solver never sees either. Only the **Uniaxial** model carries one, since
that is what beams are made of.

The timber classes follow EN 338:2016 (solid timber) and EN 14080 (glulam). The analysis takes
`E_mean` as $$E$$; `E0_05`, the strengths and, for glulam, `G_05` are for the check alone.

A concrete carries its class of EN 1992-1-1 Table 3.1, from its name — `C30_37` is C30/37 — and a
reinforcement its $$f_{yk}$$, $$k$$ and $$\varepsilon_{uk}$$: what a
[Concrete Section](../sections/concrete-section.md) takes as its **Concrete** and **Steel**.
Reinforcement is $$E_s = 200\ \text{GPa}$$ (3.2.7(4)) and 7 850 kg/m³. The built-in concretes take
Table 3.1's $$E_{cm}$$ as $$E$$ — C30/37 33 GPa — with $$\nu = 0.2$$ (3.1.3(4)), so $$G = E/2.4$$,
and 2 500 kg/m³: the same stiffness a Concrete Section given the class as text, `C30/37`, has.
C28_35 and C32_40, which national annexes add, are worked out from the expressions under the
table, rounded as it rounds.

## 💡 Custom databases

A custom database is a JSON object keyed by grade name. The built-in steel file looks like
this:

```json
{
  "S235": {
    "rho": 7850,
    "E": 210000,
    "G": 80769,
    "fy": 235,
    "fu": 360,
    "fy_40_80": 215,
    "fu_40_80": 360,
    "epsilon_yield": 0.015,
    "epsilon_max_Stress": 0.11,
    "strainAtRupture": 0.17,
    "material_type": "Steel"
  }
}
```

`E`, `G`, `rho` and `material_type` make the elastic material. `material_type` is what the
**Type** dropdown lists, so give every entry in one file the same value.

An entry whose `material_type` is `Steel` and which gives `fy` is also a design grade, for
[Utilisation](../results/utilisation.md): `fy` and `fu` in N/mm² for plates up to 40 mm thick, and
`fy_40_80` and `fu_40_80`, if given, for 40 to 80 mm. Strain values are not read.

An entry whose `material_type` is `Reinforcement` is a reinforcing steel: `fyk` in N/mm², `k`
$$(f_t/f_y)_k$$, `epsilon_uk` in %, and `ductility_class` A, B or C; `k` and `epsilon_uk` left out take
the class's least, Table C.1.

An entry whose `material_type` is `Timber` is a timber class, with the keys of the built-in timber
file, all in N/mm² but the densities in kg/m³: `fm_k`, `ft_0_k`, `ft_90_k`, `fc_0_k`, `fc_90_k`,
`fv_k`, `E_mean`, `E0_05`, `G_mean`, `rho_k`, `rho_mean`, and `G_05` where it is tabulated. A
`type` of `Glulam` makes it glulam; anything else is solid timber. The check needs `fm_k`,
`ft_0_k`, `fc_0_k`, `fv_k`, `E0_05` and `G_mean`; a class without one is left unchecked.

## 📈 When to use it

**Use it when**

- You want a standard grade, with its `E`, `G` and density from the standard, not typed by hand.
- Your office has its own grades or a national standard not in the default set → point
  **DatabasePath** at a JSON file.

**Do not use it when**

- The material is non-standard → use [Uniaxial](Uniaxial.md) or [nD](ND.md) directly.
- You need non-linearity → the database is elastic only. See
  [Moment Curvature](../moment-curvature/README.md) for `Concrete01`, `Steel01` and
  `ReinforcingSteel`.
