# Rigid Diaphragm

A **rigid diaphragm** makes a group of nodes move as if connected by an infinitely stiff
in-plane plate. It is how you model a floor or roof slab that is far stiffer in its own plane
than the columns and walls around it.

## 🔧 Grasshopper component

`Rigid Diaphragm (Alpaca4d)` — **Alpaca4d ▸ 03_Constraint**

<figure><img src="../../.gitbook/assets/components/rigid-diaphragm.png" alt="Rigid Diaphragm component" width="453"><figcaption></figcaption></figure>

### Inputs

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| SlavePoints | `SlavePoints` | Point (list) | — | The nodes tied into the diaphragm. They must lie in an *xy*, *xz* or *yz* plane, unless **Direction** is given. |
| MasterPoint | `MasterPoint` | Point | centroid of the slave points | The node whose motion drives the rigid body. With **Direction** left empty, it must lie in the slave points' plane. |
| Direction | `Direction` | Integer | from the points | Global axis **normal** to the rigid plane: `1` → *yz* plane, `2` → *xz*, `3` → *xy*. Left empty, it is the plane the points lie in. Give it to tie points that are not in one of those planes, such as a pitched roof tied in plan (`3`). |

### Outputs

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| Constraint | `Constraint` | Constraint | Constraint object, to be connected to [Assemble](../assemble.md). |

## 📈 When to use it

**Use it when**

- You are modelling a reinforced-concrete slab or a composite deck as a stiff floor plate,
  one diaphragm per storey.
- You want the lateral response of a building governed by the vertical elements, without
  meshing every floor as shells.

**Do not use it when**

- The floor is genuinely flexible in plane — a timber deck, a slab with a large opening.
  Model it with [Shell](../elements/shell.md) elements instead.
- You only need two nodes tied together → use [Rigid Link](rigid-link.md) or
  [Equal DOF](equal-dof.md).

## 💡 Notes

- OpenSees ties a diaphragm only in a global plane, never a sloped one: Direction `3` ties
  $$u_x$$, $$u_y$$ and $$\theta_z$$, `2` ties $$u_x$$, $$u_z$$ and $$\theta_y$$, and `1` ties
  $$u_y$$, $$u_z$$ and $$\theta_x$$.
- Leave **Direction** empty and the component takes the plane the points lie in, MasterPoint
  included, within the document's absolute tolerance. A floor slab in plan gets `3`. Points that
  set no such plane are refused, with the reason: a pitched roof, points at several levels, a
  MasterPoint off the plane, or points on one line along an axis.
- Give **Direction** to tie such points anyway. OpenSees ties a node off the master's plane all the
  same, as part of one body that is rigid in that plane: with `3`, two storeys move together in
  plan, each at its own height, and a pitched roof is tied in plan. The component notes this as a
  remark.
- A Direction that ties the points in a plane other than their own, such as `3` on a wall in
  *xz*, is kept, with a warning: it ties the wall's $$u_x$$, $$u_y$$ and $$\theta_z$$, not its
  in-plane motion.
- In a definition made with an older Alpaca4d, Direction still holds `3`, its old default.
  Clear it to use the points' plane.
- Diaphragms dominate the global lateral behaviour. Check the direction before reading any
  storey drift.

Every floor of a tall building is one. The towers of a hundred storeys and more shaken by El Centro - the [Bundled Tube](https://alpaca4d.github.io/examples/bundled-tube-earthquake/), [Braced Tube](https://alpaca4d.github.io/examples/braced-tube-earthquake/), [Buttressed Core](https://alpaca4d.github.io/examples/buttressed-core-earthquake/), [Outriggers and a Damper](https://alpaca4d.github.io/examples/outrigger-tower-earthquake/) and [Diagrid](https://alpaca4d.github.io/examples/diagrid-tower-earthquake/) examples - give **SlavePoints** a tree, each floor's nodes on a branch of its own, and **MasterPoint** one of each floor's nodes on the same branches: one Rigid Diaphragm makes a diaphragm a floor. Their floors' mass is given as [Mass Point](../loads/mass-point.md)s at the floors' nodes, which the diaphragms then carry together.

## 🔗 Relation to OpenSees

```tcl
rigidDiaphragm $dir $masterNodeTag $slaveNodeTag1 $slaveNodeTag2 ...
```

Node tags are resolved from the point coordinates by the [Assemble](../assemble.md)
tolerance.
