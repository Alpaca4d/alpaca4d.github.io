# Brick Stresses

The full stress tensor at every solid element, plus the Von Mises equivalent stress.

## 🔧 Grasshopper component

`Brick Stresses (Alpaca4d)` — **Alpaca4d ▸ 08_NumericalOutput**

<figure><img src="../../.gitbook/assets/components/brick-stresses.png" alt="Brick Stresses component" width="423"><figcaption></figcaption></figure>

Applies to [SSP Brick](../elements/brick.md) and
[Ten Node Tetrahedron](../elements/ten-node-tetrahedron.md) elements, and to the four node
tetrahedra of a definition made before Ten Node Tetrahedron replaced them.

### Inputs

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| AlpacaModel | `AlpacaModel` | Model | — | The analysed model. |
| History | `History` | Boolean | `false` | Read every recorded step instead of one. Each output becomes a tree `{step}` holding that step's value per element. **Step** is ignored. |
| Step | `Step` | Integer | `0` | Analysis step. |
| ElementId | `ElementId` | Text (list) | *(empty)* | Read only some of the solids: an ElementId, a wildcard over them, a tag, or a regular expression. Empty reads them all. |
| Axes | `Axes` | Integer | `0` | The frame the six components are read in: 0 global, 1 each element's own, from its node numbering. **Plane** gives the frame used. |
| Combination | `Combination` | Text (list) | *(empty)* | Which load combinations to read, by name or by place from 0; empty reads every one. Each result then has the combination's place in front of its path: `{combination}`, or `{combination; step}` with **History**. **Element** and **Plane** stay flat lists. See [Load Combination](../loads/load-combination.md). |

### Outputs

One value per element. An SSP Brick and a four node tetrahedron have a single integration
point; a Ten Node Tetrahedron has four, and its value is their mean, the stress at its centre.
The outputs are flat lists, four node tetrahedra first, then ten node ones, then bricks, each
in the order they were assembled; the **Element** output says which is which.

The components are in **global** axes by default. Set **Axes** to local to read them in each
element's own axes instead — axes 1, 2 and 3 of **Local Axes** in
[Model View](../visualisation/model-view.md), worked out from the node order — and the
**Plane** output gives that frame for every element. Von Mises is the same in either.

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| Sigma11 | `σ₁₁` | Number (list) | Normal stress along axis 1, in `kN/m²`. |
| Sigma22 | `σ₂₂` | Number (list) | Normal stress along axis 2. |
| Sigma33 | `σ₃₃` | Number (list) | Normal stress along axis 3. |
| Sigma12 | `σ₁₂` | Number (list) | Shear stress in the 1–2 plane. |
| Sigma23 | `σ₂₃` | Number (list) | Shear stress in the 2–3 plane. |
| Sigma13 | `σ₁₃` | Number (list) | Shear stress in the 1–3 plane. |
| VonMises | `VonMises` | Number (list) | Von Mises equivalent stress, in `kN/m²`. |
| Element | `Element` | Element (list) | The solids read, in the same order as the stresses. |
| Plane | `Plane` | Plane (list) | The frame each element's components are in: the world plane at its centre with **Axes** global, its own axes with **Axes** local. |

With **History** on, each of them becomes a tree with one branch per step, `{step}`, holding
that step's value per element.

{% hint style="info" %}
**Units.** The table gives the units a new component starts in. Right-click it ▸ **Units** to pick
others — kPa (= kN/m²), MPa (= N/mm²) or kN/cm². The numbers are converted as they come out, each output's tooltip says its unit,
and the choice is saved with the definition. See [Units](../../concepts/units.md#units-of-the-result-components).
{% endhint %}

## 📈 When to use it

**Use it when**

- You are checking a solid region against a strength criterion — Von Mises for a ductile
  material, the principal stresses for a brittle one.
- You need the stress state at a detail: a bearing, an anchorage, a stress concentration.

**Do not use it when**

- You want a contour → [Model View](../visualisation/model-view.md), with *Brick stresses* ticked, which
  colours the mesh by any of the seven quantities.

{% hint style="info" %}
An [SSP Brick](../elements/brick.md) has a **single integration point**, at the centroid.
Each branch therefore holds one value per element, and the stress you get is an element
average — fine for a global picture, coarse near a concentration. Refine the mesh where the
gradient is steep.
{% endhint %}
