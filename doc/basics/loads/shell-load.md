# Shell

A uniform **surface pressure** on shell elements.

## 🔧 Grasshopper component

`Mesh Load (Alpaca4d)` — **Alpaca4d ▸ 05_Load**, nickname `MeshLoad`

<figure><img src="../../.gitbook/assets/components/mesh-load.png" alt="MeshLoad component" width="318"><figcaption></figcaption></figure>

### Inputs

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| Shell\|Id | `Shell\|Id` | Element or text | *all shells* | The shell to load, or text naming the shells by ElementId: `Slab_1`, a wildcard `Slab*`, an element tag `47`, or `regex:^Slab`. **If left empty the load is applied to every shell element in the model.** |
| Force | `Force` | Vector | — | Pressure `px, py, pz` in `kN/m²`, in **global** axes, or in each shell's own with **Axes** `Local`. |
| Axes | `Axes` | Text | `Global` | `Global` or `Local`: the axes **Force** is in. Local is each shell's own: local 1 and 2 in its plane and 3, *z*, its normal, as **Local Axes** in [Model View](../visualisation/model-view.md) draws them. Wire a **Value List**: it fills with the two. `0` and `1` work too. |

### Outputs

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| Load | `Load` | Load | Surface load, for a [Load Pattern](load-pattern.md). |

## 📈 When to use it

**Use it when**

- Floor live loads, roof snow, wind pressure on a façade, soil pressure on a retaining wall
  — anything acting over an area.

**Do not use it when**

- The pressure varies over the surface. This is **uniform** per element, so a varying
  pressure means grouping the mesh faces and applying a different component to each group.
- The action is along a line or at a point → [Beam Load](beam-load.md) or
  [Point Load](point-load.md).

{% hint style="info" %}
With **Axes** `Global`, the pressure is **not** applied along the shell normal. The vector is in
global axes, so a downward load on a pitched roof given as `0, 0, -q` is a load per square metre
**of the sloping surface**, not of its plan projection. For a snow load defined on plan, scale by
`cos θ` yourself.
{% endhint %}

{% hint style="info" %}
With **Axes** `Local`, the pressure follows each face: `0, 0, -q` pushes every face against its own
normal, square to it, so one Mesh Load puts wind or water on a curved roof or the inside of a
tank. A face's normal comes from the order of its corners, counter-clockwise seen from where it
points (the right-hand rule); turn on **Local Axes** in Model View to see which way each one
faces, and flip a mesh's normals in Rhino if they point the wrong way.
{% endhint %}

{% hint style="info" %}
ASD Shell makes one element per mesh face. To load a whole slab, give its mesh one ElementId on
ASD Shell and type that name into **Shell|Id**: every face of it is loaded, with one Mesh Load.
Each item makes one load, so two names that match the same shell load it twice. A name that
matches no shell loads nothing, and Assemble Model warns about it.
{% endhint %}

The [Barrel Vault](https://alpaca4d.github.io/examples/barrel-vault/) example puts wind on a curved shell: its arc cut into
strips, each facing one way and named on ASD Shell, and one Mesh Load a strip along its normal.
The [Silo: a Dust Explosion and a Tractor's Impact](https://alpaca4d.github.io/examples/silo-explosion-impact/) puts a
pressure inside a silo, along every face's own normal: ASD Shell's elements, in the order of the
mesh's faces, into **Shell|Id**, and each face's normal times the pressure into **Force** - one
Mesh Load a face. Both were built before **Axes**: with `Local`, one Mesh Load does either.

## 🔗 Relation to OpenSees

There is no OpenSees surface-load command for these elements. Alpaca4d converts the pressure
into equivalent nodal loads — the element area divided among its vertices — and writes them
inside the enclosing pattern. A pressure in local axes is turned into global axes face by face
first.

```tcl
load $nodeTag $Fx $Fy $Fz $Mx $My $Mz
```
