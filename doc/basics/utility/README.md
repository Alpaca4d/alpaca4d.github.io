# 🧰 Utility

The utility components are not part of the structural calculation. They help you build,
debug, exchange and extend a model.

## Components in this tab

| Component | Nickname | Does |
| --- | --- | --- |
| [Deconstruct](deconstruct.md) | `Deconstruct` | Explodes any Alpaca4d object into its fields. |
| [Serialize](serialize.md) | `Serialize` | Writes the model out as an OpenSees `.tcl` deck, or as Alpaca4d's `.json` model file with its results. |
| [Deserialize](deserialize.md) | `Deserialize` | Reads a `.tcl` deck or a `.json` model file back into an Alpaca4d model. |
| [Alpaca4D to FEM-Design](alpaca4d-to-femdesign.md) | `A4D_FD` | Writes the model as a FEM-Design `.struxml` file. |
| [Karamba3D to Alpaca4D](karamba3d-to-alpaca4d.md) | `K3D_A4D` | Turns a Karamba3D model into elements, supports and load patterns. |
| [Custom Code](custom-code.md) | `Custom Code` | Appends raw OpenSees commands to the deck. |
| [Mesh Brep](mesh-brep.md) | `Mesh Brep` | Meshes surfaces into quads for shells, joined where they meet, with a node at given points. |
| [Mesh Loft](mesh-loft.md) | `Mesh Loft` | Lofts a series of polylines into a mesh. |
| [Mesh Series to Brick](mesh-series-to-brick.md) | `Mesh Series to Brick` | Turns a stack of meshes into hexahedra for brick elements. |
| [Mesh Surface](mesh-surface.md) | `Mesh Surface` | Meshes surfaces for shells with gmsh, finer where asked, with nodes at given points and along given curves. |
| [Mesh Solid](mesh-solid.md) | `Mesh Solid` | Fills closed Breps and meshes with tetrahedra with gmsh, finer where asked, with nodes at given points. |
| [Mesh Refinement](mesh-refinement.md) | `Mesh Refinement` | Where Mesh Surface and Mesh Solid make smaller elements: near a point, a curve or a surface. |
| [Counter](counter.md) | `Counter` | A self-advancing integer, for animations. |

## What they are for

**Understanding the model.** [Deconstruct](deconstruct.md) is the fastest way to find out
what a component actually produced, and what properties an object carries.

**Getting geometry in.** [Mesh Brep](mesh-brep.md) meshes surfaces for shells, joining walls to
slabs and putting a node at each support and load. [Mesh Surface](mesh-surface.md) and
[Mesh Solid](mesh-solid.md) mesh surfaces and solids with gmsh, with smaller elements where a
[Mesh Refinement](mesh-refinement.md) asks: the
[Slab with Openings](https://alpaca4d.github.io/examples/slab-with-openings/) and
[Free-form Canopy](https://alpaca4d.github.io/examples/free-form-canopy/) examples show how for
surfaces, the [Pile Cap](https://alpaca4d.github.io/examples/pile-cap/) for solids made of Breps.
[Mesh Loft](mesh-loft.md) and
[Mesh Series to Brick](mesh-series-to-brick.md) exist because hexahedral meshing is the hard
part of using [SSP Brick](../elements/brick.md).

**Getting the model in and out.** [Serialize](serialize.md) and
[Deserialize](deserialize.md) are two round trips. A `.json` model file goes between Grasshopper
and a program that uses Alpaca4d, or another definition, results and all. A `.tcl` deck goes
between Grasshopper and plain OpenSees — hand it to a collaborator who does not use Rhino, or
bring an existing model in.
[Alpaca4D to FEM-Design](alpaca4d-to-femdesign.md) takes the model on to FEM-Design, to be
designed there, and [Karamba3D to Alpaca4D](karamba3d-to-alpaca4d.md) brings a Karamba3D model
in, for the analyses Karamba does not do.

**Going past what the components cover.** [Custom Code](custom-code.md) appends anything
OpenSees understands. It bypasses Alpaca4d's checks, so it is powerful in both directions.
