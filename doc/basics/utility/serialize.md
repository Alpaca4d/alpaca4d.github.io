# Serialize

Writes the model to a file: an OpenSees `.tcl` deck, or Alpaca4d's `.json` model file, which
keeps the model's results.

## 🔧 Grasshopper component

`Serialize (Alpaca4d)` — **Alpaca4d ▸ 10_Utility**

<figure><img src="../../.gitbook/assets/components/serialize.png" alt="Serialize component" width="348"><figcaption></figcaption></figure>

Up to 0.12 its output was **Tcl**, and a `.tcl` all it wrote. A wire from that output in a
definition saved then stays, on **Text**.

### Inputs

| Name | Nick | Type | Default | Description |
| --- | --- | --- | --- | --- |
| AlpacaModel | `AlpacaModel` | Model | — | The model to write: assembled, from [Assemble](../assemble.md), or analysed to keep its results. With none, the component warns. |
| FilePath | `FilePath` | Text | *(empty)* | The file to write: `.tcl` for OpenSees, `.json` for Alpaca4d. Empty: a `.tcl` next to the definition, named after it, once the definition is saved. |
| Save | `Save` | Boolean | `false` | Write it. Leave `false` and the file is produced as text only. |

### Outputs

| Name | Nick | Type | Description |
| --- | --- | --- | --- |
| Text | `Text` | Text (list) | What goes into the file: the OpenSees Tcl, an item per line, or the JSON, a line per item. Plug it into a Panel to read it. |

## 📈 When to use it

**Use it when**

- You want to see exactly what Alpaca4d is sending to OpenSees. This is the single most
  useful thing you can do when a result looks wrong.
- You are handing the model to someone who runs OpenSees directly.
- You want to run the analysis outside Grasshopper — on a cluster, in a batch, under a
  script.
- You want to check a [Custom Code](custom-code.md) block landed where you meant.
- You want to take a model, analysed or not, to another definition, another computer, or a
  program that uses Alpaca4d, and back: write a `.json`, and read it with
  [Deserialize](deserialize.md).

**Do not use it when**

- You just want to run the analysis → [Run Analysis](../analysis/run-analysis.md) writes its
  own deck into the `AlpacaResults` folder beside the Grasshopper file, which you can open
  afterwards.

{% hint style="info" %}
A `.json` holds every part of the model — its geometry, sections, materials, loads, supports,
constraints, load combinations — and, for a model that was analysed, what the analysis found:
its results files (inside the file, compressed, so it travels alone), its modes, buckling
factors, pushover curve and hinges, footfall response, and each load combination's run. A deck
holds only what OpenSees reads.
{% endhint %}

{% hint style="info" %}
A `.tcl` deck is the **model** — nodes, elements, materials, sections, loads, constraints. It
does not include the analysis block; that comes from
[Analysis Settings](../analysis/analysis-settings.md) and is added by
[Run Analysis](../analysis/run-analysis.md). To run the file standalone, append your own
`analysis` commands, or copy them from the deck Run Analysis wrote.
{% endhint %}
