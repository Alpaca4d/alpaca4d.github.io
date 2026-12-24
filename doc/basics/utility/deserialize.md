# Deserialize

Reads a model back: an OpenSees `.tcl` deck, or a `.json` model file from
[Serialize](serialize.md), which brings the model's results with it. The result behaves like a
model from [Assemble](../assemble.md): preview it, analyse it, read results off it.

## 🔧 Grasshopper component

`Deserialize (Alpaca4d)` — **Alpaca4d ▸ 10_Utility**

<figure><img src="../../.gitbook/assets/components/deserialize.png" alt="Deserialize component" width="438"><figcaption></figcaption></figure>

`Deserialise (Alpaca4d)` — **Alpaca4d ▸ 10_Utility** is its name up to 0.12, spelt with an s.
Definitions saved then open with this component, their wires kept.

### Inputs

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| FilePath | `FilePath` | Text | *(empty)* | Path of the file to read: a `.tcl`, or a `.json` model file from Serialize. |
| Text | `Text` | Text (list) | *(empty)* | The content of a `.tcl` or a `.json` file, as text. Used when no **FilePath** is given. A text whose first line starts with `{` is read as JSON. |
| Tolerance | `Tolerance` | Number | `0.01` | Distance below which two node positions of a `.tcl` are the same node, in `m`. Same meaning as on [Assemble](../assemble.md). A `.json` keeps its own. |

### Outputs

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| AlpacaModel | `AlpacaModel` | Model | The assembled model, analysed if it was saved so. Plug it into [Model View](../visualisation/model-view.md), a result component or an analysis such as [Run Analysis](../analysis/run-analysis.md). |

## 💡 Reading a `.json`

The model is assembled again from its parts, as [Assemble](../assemble.md) would, so its nodes
and elements are numbered as they were. A model that was analysed comes back analysed: its
results files are written to `AlpacaResults/<file>_<code>` beside the definition (in the
temporary folder until the definition is saved), and the result components read them from there.
The code is the file's own, so a file read twice is written out once.

It may say:

- **The file is of a later version** of the format, written by a newer Alpaca4d: an error. Update
  Alpaca4d to read it.
- **The file is in other units** than Alpaca4d works in here: a warning. Its numbers are read as
  they are, not converted.
- **The model assembled into other nodes or elements** than it had when it was saved, which
  another version of Alpaca4d may do: a warning. It comes without its results: analyse it again.

## 💡 What it understands, in a `.tcl`

| Category | Commands |
| --- | --- |
| Model | `model`, `node`, `fix`, `mass` |
| Materials | `uniaxialMaterial Elastic`, `nDMaterial ElasticIsotropic`, `nDMaterial ElasticOrthotropic` |
| Sections | `section Elastic`, `section PlateFiber` |
| Elements | `element forceBeamColumn`, `ASDShellQ4`, `ASDShellT3`, `ShellDKGT`, `ShellNLDKGT`, `SSPbrick`, `FourNodeTetrahedron` |
| Transformations | `geomTransf` |
| Time series | `timeSeries Constant`, `Linear`, `Trig`, `Triangle`, `Path` |
| Constraints | `equalDOF`, `rigidDiaphragm`, `rigidLink` |
| Loads | `pattern` and its contents |

Anything else in the file is left out of the model, and the component says so in a warning. A
deck using a material or element Alpaca4d does not model comes back without those parts: check
the result in [Model View](../visualisation/model-view.md) before trusting it.

## 📈 When to use it

**Use it when**

- Someone hands you an OpenSees model and you want to see it, or re-use its geometry.
- You have an older deck and want it back inside the parametric workflow.
- You edited a deck by hand and want to check what you actually changed.
- You want a model, analysed or not, from another definition, another computer, or a program that
  uses Alpaca4d: read the `.json` that [Serialize](serialize.md), or the program, wrote.

**Do not use it when**

- You want a model built in Grasshopper back as it was from a `.tcl`: a round trip through Tcl
  loses what the deck does not carry. A `.json` loses nothing.

{% hint style="info" %}
**Ties on solids' nodes.** A tie a user drew between solids' nodes, or a bar link ending on one,
is read back. The ties and stiff elements Assemble itself writes where a beam or a shell meets a
solid are left out, as Assemble writes them again. `equalDOF` is read back as an
[Equal DOF](../constraints/equal-dof.md). `twoNodeLink` is not read back: a model with
[Spring Links](../elements/spring-link.md) comes back without them, with a warning.
{% endhint %}
