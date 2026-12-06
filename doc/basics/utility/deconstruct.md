# Deconstruct

Explodes any Alpaca4d object into its fields and properties, one output each. The outputs are
built from the object it is given, so the component changes shape as you plug things in.

## 🔧 Grasshopper component

`Deconstruct (Alpaca4d)` — **Alpaca4d ▸ 10_Utility**

<figure><img src="../../.gitbook/assets/components/deconstruct.png" alt="Deconstruct component" width="205"><figcaption></figcaption></figure>

### Inputs

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| object | `object` | Generic | — | Any Alpaca4d object: an element, a section, a material, a load, a support, a model. |

### Outputs

| Name | Description |
| --- | --- |
| Object Class | The type name of the object. |
| *(varies)* | One output per field or property of the object, named after it. An assembled model and a support give their main parts only, and an element, a load, a material or a constraint leaves out what only OpenSees needs, unless **Every member** is ticked — see below. |

## 📈 When to use it

**Use it when**

- You are not sure what a component produced, or what an object carries.
- You need a property that no component exposes — the computed area of a section, the node
  tags of an element, the resolved geometric transformation of a beam.
- You are learning the library, or building a custom preview or filter.

**Do not use it when**

- A dedicated component gives you the same thing. Deconstruct reaches internals that are free
  to change between versions; a definition leaning on them is more fragile than one that
  does not.

### Every member

An assembled model carries some seventy fields and properties, most of them lists and indexes it
keeps for its own use. Deconstruct gives the 25 worth having, in this order: `Elements`, `Beams`,
`Shells`, `Bricks`, `Links`, `UniquePoints` (the nodes), `Supports`, `Constraint`, `Materials`,
`LoadPatterns`, `Loads`, `Mass`, `LumpedMass`, `TotalMass`, `Combination`, `IsAnalysed`,
`NumberOfModes`, `Eigenvalues`, `CombinationResults`, `Footfall`, `Warnings`, `Remarks`, `FileName`
(the OpenSees deck), `Tcl` (its lines) and `SolverVersion`. Right-click the component and tick
**Every member** for all of them; the choice is saved with the file.

A support gives the 12 that say what it is: `Pos`, `Plane` (the frame it holds in), `Tx`, `Ty`,
`Tz`, `Rx`, `Ry`, `Rz`, `Preset` (Fixed, Pinned and the others, or nothing), `Springs`, `IsOneWay`
(a spring that pushes back one way only) and `Description`. **Every member** adds the nodes,
springs and materials Assemble Model gives it to write it for OpenSees.

An element, a load, a material or a constraint gives what it was given and what that means, and
leaves out what only Assemble Model or OpenSees needs:

| Object | Left out |
| --- | --- |
| Element | `Type` (the Object Class says it), `Ndf` (degrees of freedom per node), `ElementClass` |
| Load | `Type`, `Ndf`, `Id` and `PatternTag` (the tags OpenSees knows it by), and a Mesh Load's `PointLoads` (the node loads it is split into) |
| Material | `Id` (its OpenSees tag), `MaterialDimension` and `MaterialType` (words the deck writes), J2 Plasticity's `PlateId`, and six values the fibre analyses work out from the inputs: `IsConcrete`, `InitialModulus`, `YieldStrain`, `PeakStrain`, `CrushingStrain`, `DefaultDensity` |
| Constraint | `ConstraintType`, and the node tags Assemble Model gives it (`MasterNodeId`, `SlaveNodeId`, `RetainedNodeId`, `ConstrainedNodeId`): its nodes are there as points |

A Point Load, for one, gives `Pos`, `Force`, `Moment` and `TimeSeries`. An element keeps its `Id`,
the number Model View's tags show, and its node tags. **Every member** shows the rest.

Any other object - a section, a time series, a load pattern, a report - gives every public field
and property, as before. A Deconstruct saved before there was a choice opens with **Every member**
on, so the wires from its outputs stay where they were.

{% hint style="info" %}
Deconstruct is the answer to most *"how do I get at…"* questions. Plug in a section and you
will find `Area`, `Izz`, `Iyy` and `J` already computed; plug in an assembled model and you
can walk its elements, nodes and supports.
{% endhint %}

The [Deconstruct Anything](https://alpaca4d.github.io/examples/deconstruct-anything/) example
opens a cantilever piece by piece: the beam, its section and material, the load, the assembled
model and its nodes.
