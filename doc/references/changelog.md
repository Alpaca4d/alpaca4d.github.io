---
description: What each version of Alpaca4d brings, newest first
---

# 📝 Changelog

What each version of Alpaca4d brings, newest first. Every version comes through Rhino's Package
Manager: search for **Alpaca4d** (see [Installation](../installation.md)); for a beta, tick
**Include pre-releases**.

{% hint style="info" %}
**Opening a definition saved with an earlier version.** If Grasshopper says *IO generated n
messages* as it opens, a component in it has gained an input since: its wires and values are kept,
and the new input is empty. Save the definition again and the message goes. A component drawn as
**OLD** has been replaced: Grasshopper's **Upgrade Components…** swaps it for the new one, with its
wires.
{% endhint %}

## 0.13.0-beta.2 — 26 December 2026

AI assistants in Rhino: Rhino's own AI panel builds Alpaca4d definitions, and the MCP server comes
with the plug-in.

- **Rhino's AI panel.** When Grasshopper loads Alpaca4d, Alpaca4d gives Rhino's AI panel its
  guides, so that the panel's assistant builds Alpaca4d definitions on the Grasshopper canvas: it
  places and wires the components, sets their menus, solves them and reads what they report. In
  Rhino 9.2 and earlier, and in Rhino 8 with the panel from the Package Manager, the panel's Codex
  reads them; later Rhino 9 releases give them to every assistant of the panel.
  [In the Rhino AI panel](../ai-assistants.md#in-the-rhino-ai-panel) says how to start, and to ask
  for Grasshopper 1.
- **Reports from a prompt.** A new guide teaches an assistant to write a calculation report of
  your model with the [Report](../basics/report/report.md) components: a title page with the
  revisions and the contents, a chapter for each analysis, the tables Alpaca4d makes, pictures of
  the results, and text that quotes them. The AI panel and the MCP server both read it.
- **The MCP server in the plug-in.** The package now carries the MCP server, and Grasshopper copies
  it into Alpaca4d's own folder when it loads Alpaca4d, where it keeps its path across updates and
  Rhino's own .NET runs it: [With Rhino and Grasshopper](../ai-assistants.md#with-rhino-and-grasshopper)
  says how to connect an AI app to it. Without Rhino, update the server with
  `dotnet tool update --global Alpaca4d.Mcp`.

No component changed: definitions saved with 0.13.0-beta.1 open as they were.

## 0.13.0-beta.1 — 24 December 2026

Alpaca4d without Rhino: the library on NuGet, a server for AI assistants, and fixes that change
results.

- **Alpaca4d in a program.** Every component is also a function of the same name, with the same
  inputs and defaults, in **Alpaca4d.Core**, a library on NuGet for C# and the other .NET
  languages, on .NET 8 and later or .NET Framework 4.8, with no Rhino: `dotnet add package
  Alpaca4d.Core`. OpenSees is installed as for the plug-in. The
  [API reference](https://alpaca4d.github.io/api/) shows every function and type, each with an
  example.
- **AI assistants.** **Alpaca4d.Mcp**, a server on NuGet, lets an AI app that speaks MCP build,
  solve and read Alpaca4d models with those functions: `dotnet tool install --global Alpaca4d.Mcp`,
  then [AI assistants](../ai-assistants.md) says how to connect it.
- **Section results in a report.** [Report](../basics/report/report.md)'s Content takes the Result
  of [Moment Curvature](../basics/moment-curvature/moment-curvature.md), the Domain of
  [Interaction Domain](../basics/moment-curvature/interaction-domain.md) and the Checks of
  [Domain Check](../basics/moment-curvature/domain-check.md), drawn as charts with their tables.
  AlpacaModel can be empty, for a section on its own.
- **[Fiber Section from Concrete](../basics/moment-curvature/fiber-section-from-concrete.md)**, new
  on the MomentCurvature tab, turns a Reinforced Concrete Section into a fibre section, at design,
  characteristic or mean strengths. Interaction Domain and Moment Curvature take its εud when theirs
  is left empty.
- **A model file.** [Serialize](../basics/utility/serialize.md) writes Alpaca4d's `.json` model
  file, which keeps the results, and [Deserialize](../basics/utility/deserialize.md) reads it back;
  `.tcl` works as before.
- **One spelling.** Deserialise is Deserialize, Colors is [Colours](../basics/visualisation/colours.md),
  and so are the Colours of Model View and Legend; Natural Vibration's CenterOfMass is CentreOfMass,
  and Rigid Diaphragm's SlavePoints and MasterPoint are ConstrainedPoints and RetainedPoint. Saved
  definitions keep their wires.
- **Fixes that change results:**
  - [Uniaxial Elastic](../basics/materials/Uniaxial.md) with Eneg empty takes E, as OpenSees does.
    It took 210 GPa, so a fibre section or a spring of a softer elastic material was as stiff as
    steel in compression.
  - Tubes and boxes have their own shear areas, not a solid bar's 0.9: a tube deflects a little
    more, about 2 % on a 1 m cantilever. The steel check is unchanged.
  - [Equal DOF](../basics/constraints/equal-dof.md), [Rigid Link](../basics/constraints/rigid-link.md)
    and [Rigid Diaphragm](../basics/constraints/diaphragm.md) work on solids' nodes, where the
    analysis failed or solved wrong. A link drawn from the end of another is solved by penalty, with
    a remark. A Rigid Diaphragm with no retained point solves where no column stands at its centre.
  - The buckling lengths of [Utilisation](../basics/results/utilisation.md) take a purlin as held by
    the arch or the built-in column it rests on: the
    [Wave Roof Hall](https://alpaca4d.github.io/examples/wave-roof-hall/)'s purlins get 5 to 5.5 m, not
    the hall's 60.
  - A Uniform [Design Group](../basics/optimisation/design-group.md) takes a section some of its
    beams cannot be checked with, and names them, where the whole group kept a section too small.
  - [Natural Vibration](../basics/analysis/natural-vibration.md) asked for one mode of a tower whose
    first two modes have the same frequency no longer gives 0 Hz.
  - A beam's line must be straight: a curve is an error, where its chord was taken without a word.
  - [Integrator](../basics/analysis/integrator.md) Load Control with one or two of NumIter,
    MinLambda and MaxLambda is an error, where they were dropped without a word.
- **Faster:** a time history of a linear model factorises its matrix once, not at every step (see
  [Analysis Settings](../basics/analysis/analysis-settings.md)): minutes where it took hours.
- [Model View](../basics/visualisation/model-view.md) writes the ids and section names, and draws the
  local axes and end releases, on the deformed shape.
- Two analyses in one definition each write their own results file, and two Linear Buckling
  components their own decks.
- [Mesh Solid](../basics/utility/mesh-solid.md) works with gmsh 4.15.2.
- Path Time Series and Read Time History plot their Graph times LoadFactor, and Trigonometric Time
  Series' Shift is a phase in radians, as in OpenSees.

## 0.12.0 — 13 December 2026

The stable 0.12.0: everything the six betas below brought, now offered without **Include
pre-releases**, and since beta.6 reinforced concrete, embodied carbon, and fixes that change results.

- **Reinforced concrete to EN 1992-1-1.** [Reinforced Concrete Section](../basics/sections/concrete-section.md)
  is a rectangle, a circle or a T, its bars and stirrups written as callouts: `3Ø16`, `Ø8/200`.
  [Utilisation](../basics/results/utilisation.md) checks it on its Concrete type: the N-My-Mz domain,
  columns by nominal curvature, and shear, with the stirrups needed.
  [Section Optimiser](../basics/optimisation/section-optimiser.md) sizes the bars, and
  [Model View](../basics/visualisation/model-view.md) draws them. Material Library Elastic has the
  reinforcing steels, and its concretes now have Table 3.1's $$E_{cm}$$ (C30/37: 33 GPa) and every
  class of the table. Example: the [Concrete Frame](https://alpaca4d.github.io/examples/concrete-frame/).
- **[Embodied Carbon](../basics/results/embodied-carbon.md)** of a model, in kgCO₂e: modules A1–A3,
  A4 and A5 from Boverket's climate database, by material and section type, or from your own EPD
  values. Free at any size.
- **Units on the result components.** Right-click ▸ Units picks the unit of each quantity a result
  component gives (see [Units](../concepts/units.md)).
- **Loads in local axes.** [Linear Load](../basics/loads/beam-load.md) and
  [Mesh Load](../basics/loads/shell-load.md) have an Axes input, Global or Local: a local load follows
  the axes of each element it goes on, in Model View,
  [Mass from Loads](../basics/loads/mass-from-loads.md), the Report and the FEM-Design export.
- **Model View** draws the masses as spheres (Show Masses, Mass Scale), writes a beam's forces at
  every section where there is room, and keeps node and element ids on screen as you zoom and turn.
- **[Deconstruct](../basics/utility/deconstruct.md)** shows the members of a model, a support, an
  element, a load or a material that are worth having; right-click ▸ Every member shows them all.
- **Help…** on every component's right-click menu opens its page in these docs.
- **Load combinations** take a minus, `1.35 G + 1.5 Q - 0.9 W`.
  [Karamba3D to Alpaca4D](../basics/utility/karamba3d-to-alpaca4d.md) brings Karamba3D's combinations
  and load durations, and the FEM-Design export writes them.
- **[Rigid Diaphragm](../basics/constraints/diaphragm.md)** takes its direction from the plane of its
  points when Direction is left empty.
- **[Topology Optimisation](../basics/optimisation/topology-optimisation.md)** stops at Iterations:
  a run that reached them could start again from iteration 1. Raise Iterations and it goes on from
  where it stopped. Under the method it shows `Iteration 57 of 200`, while it runs and once it has
  ended, with Converged, Paused or Failed when it ended short of Iterations.
- **Rhino 9.** The Package Manager offers Alpaca4d on Rhino 9, as on Rhino 7 and 8.
- Examples: the [Free-form Canopy](https://alpaca4d.github.io/examples/free-form-canopy/), a shell on
  six columns, and the [Pile Cap](https://alpaca4d.github.io/examples/pile-cap/), six touching Breps
  meshed as one.

**Fixes that change results.** Expect different numbers from a definition made with an earlier
version where these apply:

- **I-sections in torsion.** An [I section](../basics/sections/h-section.md) gave OpenSees
  $$I_y + I_z$$ as its torsion constant, hundreds of times too stiff: it now gives
  $$\sum b\,t^3/3$$ (IPE 300: 15.6 cm⁴, was 8 600). Grillages, curved and skew beams and edge
  beams of I-sections now carry less torque and twist more.
- **Timber in shear.** [Material Library Elastic](../basics/materials/MaterialDatabase.md) gave a
  timber grade a shear modulus of about $$E/3$$ (C24: 3 667 N/mm²). Beams now get the grade's
  $$G_\text{mean}$$ (C24: 690 N/mm²), so short and deep timber beams deflect more. Timber shells
  and solids take $$\nu = 0.35$$, not 0.4999.
- **Steel's shear modulus** is 80 769 N/mm², $$E/2(1+\nu)$$, not 90 760, in Uniaxial Elastic and
  Plate Fiber Section.
- Run Analysis, Section Optimiser and the FEM-Design export, given a model that was already
  analysed, start from the model it was analysed from.

**Opening a definition made with 0.11.0.** Model View, Support and Utilisation are drawn as **OLD**:
Grasshopper's **Upgrade Components…** swaps them for the new ones, with their wires. The result
components, Linear Load and Mesh Load open with the *IO generated n messages* window, for the inputs
they have gained: save the definition again and it goes. A definition made with beta.6 shows the
same window for Linear Load, Mesh Load and Section Optimiser. Utilisation's Max can be higher than 0.11.0
gave, as it now checks lateral-torsional buckling and members in bending and compression (6.3.3).

## 0.12.0-beta.6 — 20 November 2026

Meshing with gmsh, timber design, and buckling lengths worked out from the model.

- **Meshing with gmsh.** [Mesh Solid](../basics/utility/mesh-solid.md) fills closed Breps and
  meshes with tetrahedra, [Mesh Surface](../basics/utility/mesh-surface.md) meshes surfaces into
  shells, and [Mesh Refinement](../basics/utility/mesh-refinement.md) makes the elements smaller
  near a point, a curve or a surface. gmsh is a program of its own: download it and set it from the
  Alpaca4d Settings menu. Examples: the
  [slab with openings](https://alpaca4d.github.io/examples/slab-with-openings/) and the
  [femur](https://alpaca4d.github.io/examples/femur/).
- **Timber to EN 1995-1-1.** [Utilisation](../basics/results/utilisation.md) checks Steel or Timber,
  with the grades C14 to C50, D30 to D70 and GL20 to GL32. [Load Pattern](../basics/loads/load-pattern.md)
  takes a load-duration class for $$k_{mod}$$, in its Duration menu, and
  [Section Optimiser](../basics/optimisation/section-optimiser.md) sizes timber, and sizes over the
  load combinations. Example: the [Wave Roof Hall](https://alpaca4d.github.io/examples/wave-roof-hall/),
  glulam arches on a steel frame.
- **Buckling lengths from the model** (EN 1993-1-1), where you give none: in Utilisation, Section
  Optimiser, the timber check and the Report. [Model View](../basics/visualisation/model-view.md)
  draws them, from its Buckling menu.
- **Load combinations in every result component.** Nodal Displacements, Beam Forces, Beam
  Stresses, Shell Forces, Shell Stresses, Brick Stresses, Reaction Forces, Node Forces and
  Utilisation take a Combination: one by name, or all of them, a branch each.
- Beam and WithHinges take their transformation as a word: Linear, PDelta or Corotational.
- Example: the [silo](https://alpaca4d.github.io/examples/silo-explosion-impact/) under a dust
  explosion and a tractor's impact, two transient analyses.

## 0.12.0-beta.5 — 18 November 2026

Nonlinear analysis, footfall, load combinations, reports, and two more methods of topology
optimisation.

- **One [Model View](../basics/visualisation/model-view.md)** draws the model and any of its
  results, several at once, in place of Model View and View Results, which upgrade to it. It draws
  reactions as dots, plastic hinges, and colours that grow with the deformation as it animates;
  [Legend](../basics/visualisation/legend.md) draws a legend per branch.
- **[Load Combination](../basics/loads/load-combination.md)**: a name, a type, and load patterns
  times factors. Run Analysis solves each combination, and Model View, Linear Buckling and Pushover
  take one by name.
- **[Pushover Analysis](../basics/analysis/pushover.md)** of beams on fibre sections, with plastic
  hinges and the ductility each one reaches. Examples: an
  [irregular building](https://alpaca4d.github.io/examples/irregular-building-pushover/) and a
  [reciprocal plywood vault](https://alpaca4d.github.io/examples/reciprocal-vault-pushover/).
- **Steel that yields:** J2 Plasticity, the last type of the [nD Material](../basics/materials/ND.md)
  component, on solids and shells. Examples: a
  [beam with holes](https://alpaca4d.github.io/examples/beam-with-holes/), a
  [pipe T-joint](https://alpaca4d.github.io/examples/pipe-t-joint/),
  [yield lines](https://alpaca4d.github.io/examples/yield-lines/), a
  [plate with a hole](https://alpaca4d.github.io/examples/plate-with-a-hole/) and a
  [thick pipe](https://alpaca4d.github.io/examples/thick-pipe/).
- **More fibre laws:** Concrete02, Concrete04, Steel02, ElasticPP, Hysteretic and Elastic, in the
  [Concrete](../basics/moment-curvature/concrete.md), [Steel](../basics/moment-curvature/steel.md)
  and [Other Laws](../basics/moment-curvature/other-laws.md) components, which replace the
  one-law components.
- **[Footfall Analysis](../basics/analysis/footfall.md):** SCI P354's response factors of floors and
  stairs, from their modes. [Mass from Loads](../basics/loads/mass-from-loads.md) makes the weight
  of named load patterns into mass. Examples: a
  [U stair](https://alpaca4d.github.io/examples/footfall-stair/), a
  [helical stair](https://alpaca4d.github.io/examples/footfall-helical-stair/) and a
  [straight stair](https://alpaca4d.github.io/examples/footfall-straight-stair/).
- **[Report](../basics/report/report.md):** a calculation report from the model - its loads,
  combinations, results, steel check and views - as a PDF or a Word document, from ready-made
  templates.
- **[Topology Optimisation](../basics/optimisation/topology-optimisation.md)** adds BESO and
  Multi-Material to SIMP, and optimises for each load combination. Examples: a
  [truss node](https://alpaca4d.github.io/examples/truss-node/), a
  [beam-column joint](https://alpaca4d.github.io/examples/beam-column-joint/), the
  [cantilever at penalties 1 to 5](https://alpaca4d.github.io/examples/cantilever-penalties/) and
  the [L-bracket](https://alpaca4d.github.io/examples/l-bracket/).
- Linear Buckling of solids, with the
  [3D printed concrete structures](https://alpaca4d.github.io/examples/3d-printed-structure/)
  checked for buckling as they are printed.
- New examples: conventional structures under snow and wind, towers and bridges shaken by El
  Centro, a [response spectrum](https://alpaca4d.github.io/examples/response-spectrum/), a
  [form-found shell](https://alpaca4d.github.io/examples/compressed-shell/), the
  [moment curvature](https://alpaca4d.github.io/examples/moment-curvature/) of a reinforced concrete
  section, and the ten lessons of [Learn](../learn/01-river.md).

## 0.12.0-beta.4 — 2 November 2026

- [Natural Vibration](../basics/analysis/natural-vibration.md) and
  [Linear Buckling](../basics/analysis/linear-buckling.md) take a model that has already been
  analysed, from Run Analysis or Section Optimiser.

## 0.12.0-beta.3 — 2 November 2026

New elements, topology optimisation and principal stress lines.

- **[Ten Node Tetrahedron](../basics/elements/ten-node-tetrahedron.md)**, in place of the four node
  one, which upgrades to it. Examples: [Spot the cow](https://alpaca4d.github.io/examples/spot-the-cow/),
  the [femur](https://alpaca4d.github.io/examples/femur/) and the
  [Rebellious Slave](https://alpaca4d.github.io/examples/rebellious-slave/).
- **Truss**, a third type of the [beam](../basics/elements/force-beam-column.md) component: axial
  force only, in tension and compression, or in one of them.
- **[Support](../basics/elements/support.md)** is Rigid, Elastic (springs) or Compression Only (with
  a gap); the old Support upgrades to it. Supports that land on one node are made one, with a
  remark.
- **[Topology Optimisation](../basics/optimisation/topology-optimisation.md)** of solids by SIMP, as
  top3d does, with the design handed on as a model to analyse. Free up to 500 elements. Examples:
  [top3d's benchmarks](https://alpaca4d.github.io/examples/topology-benchmarks/) and a
  [bridge](https://alpaca4d.github.io/examples/topology-bridge/).
- **[Principal Stress Lines](../basics/visualisation/principal-stress-lines.md)**, rebuilt over
  shells, and new through solids.
- **[Shell Section](../basics/visualisation/shell-section.md)** cuts across shells and adds up the
  forces through the cut; **[Node Forces](../basics/results/node-forces.md)** gives the forces each
  beam brings into a node, for connection design.
- Beam stresses over the section's surface, results drawn as colour bands, and mode shapes drawn at
  a size fitted to the model.
- [Analysis Settings](../basics/analysis/analysis-settings.md) solves with Mumps, on several cores,
  when the OpenSees in use has it.
- Line and mesh loads on the elements an ElementId names, and end releases drawn in Model View.

## 0.12.0-beta.2 — 21 October 2026

Reinforced concrete sections, and beams sized from lists of sections.

- **[Interaction Domain](../basics/moment-curvature/interaction-domain.md)** (N-My-Mz) of a fibre
  section, with [Domain Check](../basics/moment-curvature/domain-check.md) and its
  [views](../basics/moment-curvature/domain-views.md): 3D, N-M and My-Mz.
- **[Moment Curvature](../basics/moment-curvature/moment-curvature.md)** in any direction, to the
  section's yield and ultimate state, with its diagram.
- **[Section Optimiser](../basics/optimisation/section-optimiser.md)** and
  **[Design Group](../basics/optimisation/design-group.md)** size beams from lists of sections,
  analysing until nothing changes.
- A Colour input on every section and material, and Model View coloured by element, section or
  material.
- View Results shows each result in the unit you choose.

## 0.12.0-beta.1 — 19 October 2026

Steel checks, linear buckling, and exchange with Karamba3D and FEM-Design.

- **Exchange:** [Karamba3D to Alpaca4d](../basics/utility/karamba3d-to-alpaca4d.md), its trusses as
  beams with hinges, and [Alpaca4d to FEM-Design](../basics/utility/alpaca4d-to-femdesign.md).
- **[Linear Buckling Analysis](../basics/analysis/linear-buckling.md):** the lowest buckling modes
  and their load factors.
- **Steel to EN 1993-1-1** in [Utilisation](../basics/results/utilisation.md): lateral-torsional
  buckling (6.3.2), with $$M_{cr}$$ from the moment diagram, bending with compression (6.3.3), and
  buckling lengths per axis.
- **[Explorer](../basics/optimisation/explorer-inputs.md):** a design study through every
  combination of the sliders, value lists and panels wired into it.
- **[Non-Linear Optimisation](../basics/optimisation/non-linear-optimisation.md):** NLopt's
  derivative-free optimisers, as DoDo's NL-Opt has them.
- **[Mesh Brep](../basics/utility/mesh-brep.md):** quad meshes of Breps, kept to their edges.
- Faster assembly of large models.
