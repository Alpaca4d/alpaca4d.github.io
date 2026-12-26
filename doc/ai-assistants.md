---
description: Connect Claude, Codex, VS Code or another AI assistant to Alpaca4d through its MCP server, with Rhino or without it, or build Alpaca4d definitions with Rhino's own AI panel.
---

# 🤖 AI assistants

Alpaca4d comes with an **MCP server**. It is a small program that lets an AI assistant build a
structural model with Alpaca4d, solve it with OpenSees on your computer and read the results.
The assistant can be Claude, Codex, GitHub Copilot in VS Code, or any app that speaks the
[Model Context Protocol](https://modelcontextprotocol.io). You describe the structure in words;
the assistant builds it a step at a time and tells you what it found.

In Rhino 9 there is also a way with nothing to connect: Rhino's own AI panel builds Alpaca4d
definitions on the Grasshopper canvas. See [In the Rhino AI panel](#in-the-rhino-ai-panel).

The server needs no Rhino. It runs Alpaca4d's components as functions, with the same names, inputs
and defaults as on the canvas. How you get it depends on whether you have Rhino:

|                | With Rhino and Grasshopper                       | Without Rhino                               |
| -------------- | ------------------------------------------------ | ------------------------------------------- |
| **The server** | Comes with Alpaca4d, from the Package Manager    | One command installs it                     |
| **.NET**       | Rhino 8 and Rhino 9 bring it                     | You install the .NET SDK                    |
| **OpenSees**   | The one you set in Grasshopper                   | Yours, named in the app's settings          |
| **Licence**    | The one you activated in Grasshopper             | The licence file, in Alpaca4d's folder      |

In the paths on this page, `<you>` is your user name, the name of your home folder: write yours in
its place.

## In the Rhino AI panel

Rhino 9 has an AI panel of its own, and Rhino 8.19 and later can add it from the Package Manager
(Rhino-MCP-Platform). Its assistant builds a Grasshopper definition on the canvas: it places
Alpaca4d's components, wires them, solves them and reads what they report. You see the definition
as it grows, and you can change it by hand afterwards. The panel needs no MCP server and no
settings.

Each time Grasshopper loads Alpaca4d, Alpaca4d gives the panel its guides: what the assistant needs
to know to build a model, run an analysis and read the results. They are the guides the MCP server
reads. Which of the panel's assistants reads them depends on the Rhino:

- **Rhino 9.2 and earlier, and Rhino 8:** Codex. Alpaca4d copies the guides into the folder the
  panel's Codex reads.
- **Later Rhino 9 releases**, whose panel hands plugins' guides to its assistants: every
  assistant of the panel, Codex, Claude and the others.

1. **Install Alpaca4d 0.13.0-beta.2 or later** from the Package Manager
   ([Installation](installation.md)), with OpenSees set in Grasshopper ([Setup](setup.md)).
2. **Open Grasshopper before you start the conversation.** The panel gives the guides to a
   conversation when it starts. Start a new one if Grasshopper was not open.
3. **Ask for Grasshopper 1.** Alpaca4d is a Grasshopper 1 plugin, and up to Rhino 9.2 the panel
   tells its assistant about Grasshopper 2 only. Name Grasshopper 1 in your request, or write this
   once in the assistant's Prompt, in the panel's AI Settings:

   > Grasshopper 1 is the default here: build definitions with the g1_ tools (g1_start,
   > g1_get_canvas_graph, g1_apply_graph, g1_solve_graph). Use the g2_ tools only when I ask for
   > Grasshopper 2. Alpaca4d is a Grasshopper 1 plugin.

Then give it a first structure:

> In Grasshopper 1, model a simply supported steel beam with Alpaca4d, 6 m long, an IPE 300 in
> S355, with 10 kN/m downwards along it. Solve it, and give me the deflection at midspan and the
> reactions.

It should find a reaction of 30 kN at each support and a deflection of 10.3 mm at midspan.
Alpaca4d reads Rhino's coordinates as metres, and the guides tell the assistant so: it sets an
empty document to metres, and asks you first when the document already holds geometry in other
units.

## You need

The rest of this page is about the MCP server, for an AI app outside Rhino.

- An AI app that runs MCP servers on your computer: Claude Desktop, Claude Code, Codex, VS Code
  with GitHub Copilot, Cursor and others.
- OpenSees, which you download yourself: see [Setup](setup.md#step-1-download-opensees). For
  meshing, gmsh too.
- For models of more than 50 elements, a [licence](references/license.md). Without one, the
  server has the same limits as Grasshopper.

## With Rhino and Grasshopper

1. **Install Alpaca4d 0.13.0-beta.2 or later** from the Package Manager
   ([Installation](installation.md)), or update it.
2. **Open Grasshopper once.** When Grasshopper loads Alpaca4d, it copies the server into
   Alpaca4d's own folder. Each update refreshes the copy there, so its path never changes:
   - Mac: `/Users/<you>/Library/Application Support/Alpaca4d/mcp/Alpaca4d.Mcp.dll`
   - Windows: `C:\Users\<you>\AppData\Roaming\Alpaca4d\mcp\Alpaca4d.Mcp.dll`
3. **Point Grasshopper at OpenSees**, if you have not already: **Alpaca4d → Settings → Set
   OpenSees Executable...** ([Setup](setup.md)). The server reads that setting, the gmsh one and
   your licence, so there is nothing more to set.
4. **Add the server to your app** ([below](#add-the-server-to-your-app)) with the command and
   argument for your computer. Both go into your app's settings as they are; neither is a line to
   type in a terminal:

{% tabs %}
{% tab title="Mac, Apple chip" %}
The command is the .NET inside Rhino, so there is nothing to install:

```text
/Applications/Rhino 8.app/Contents/Frameworks/RhCore.framework/Versions/A/Resources/dotnet/arm64/dotnet
```

The argument is the server:

```text
/Users/<you>/Library/Application Support/Alpaca4d/mcp/Alpaca4d.Mcp.dll
```

To check the command in a terminal, put it in quotes, as `Rhino 8.app` has a space in it:

```sh
"/Applications/Rhino 8.app/Contents/Frameworks/RhCore.framework/Versions/A/Resources/dotnet/arm64/dotnet" --list-runtimes
```

One line must start with `Microsoft.NETCore.App 8` or a higher number.

With Rhino 9, write `Rhino 9.app` in place of `Rhino 8.app`. Rhino 7 has no .NET 8 inside: install
the [.NET 8 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0), then use
`/usr/local/share/dotnet/dotnet` as the command.
{% endtab %}
{% tab title="Mac, Intel" %}
The command is the .NET inside Rhino, so there is nothing to install:

```text
/Applications/Rhino 8.app/Contents/Frameworks/RhCore.framework/Versions/A/Resources/dotnet/x86_64/dotnet
```

The argument is the server:

```text
/Users/<you>/Library/Application Support/Alpaca4d/mcp/Alpaca4d.Mcp.dll
```

To check the command in a terminal, put it in quotes, as `Rhino 8.app` has a space in it:

```sh
"/Applications/Rhino 8.app/Contents/Frameworks/RhCore.framework/Versions/A/Resources/dotnet/x86_64/dotnet" --list-runtimes
```

One line must start with `Microsoft.NETCore.App 8` or a higher number.

With Rhino 9, write `Rhino 9.app` in place of `Rhino 8.app`. Rhino 7 has no .NET 8 inside: install
the [.NET 8 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0), then use
`/usr/local/share/dotnet/dotnet` as the command.
{% endtab %}
{% tab title="Windows" %}
The command is the .NET that Rhino 8.20 and later install:

```text
C:\Program Files\dotnet\dotnet.exe
```

The argument is the server:

```text
C:\Users\<you>\AppData\Roaming\Alpaca4d\mcp\Alpaca4d.Mcp.dll
```

To check that .NET 8 is there, run `dotnet --list-runtimes` in a Command Prompt: one line must start
with `Microsoft.NETCore.App 8` or a higher number. If none does, or with Rhino 7, install the
[.NET 8 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0).
{% endtab %}
{% endtabs %}

## Without Rhino

1. **Install the .NET SDK**, version 8 or later, from
   [dotnet.microsoft.com](https://dotnet.microsoft.com/download). In a terminal, `dotnet --version`
   should then print 8.0 or a higher number.
2. **Install the server:**

   ```sh
   dotnet tool install --global Alpaca4d.Mcp
   ```

   It installs a program, `alpaca4d-mcp`, in the `.dotnet/tools` folder of your home folder.
3. **Download OpenSees** ([Setup, step 1](setup.md#step-1-download-opensees)) and note where you
   saved it. For meshing, install gmsh as [Setup](setup.md#meshing-with-gmsh) says. The server
   looks for gmsh where Homebrew and the downloads put it, and on the PATH; for one elsewhere,
   add `--gmsh` and its path to the arguments.
4. **Add your licence**, if you have one. Save the licence file we emailed you as `license.bin` in
   Alpaca4d's folder, and make the folder if it is not there:
   - Mac: `/Users/<you>/Library/Application Support/Alpaca4d/`
   - Windows: `C:\Users\<you>\AppData\Roaming\Alpaca4d\`

   It is the same file Grasshopper users add with **Alpaca4d → License → Activate License**.
   Without it, models of up to 50 elements still solve.
5. **Add the server to your app** ([below](#add-the-server-to-your-app)) with the command and
   arguments for your computer:

{% tabs %}
{% tab title="Mac" %}
The command is the server:

```text
/Users/<you>/.dotnet/tools/alpaca4d-mcp
```

The arguments are two: `--opensees`, then where your OpenSees is, for example:

```text
--opensees
/Users/<you>/OpenSees/bin/OpenSees
```
{% endtab %}
{% tab title="Windows" %}
The command is the server:

```text
C:\Users\<you>\.dotnet\tools\alpaca4d-mcp.exe
```

The arguments are two: `--opensees`, then where your OpenSees is, for example:

```text
--opensees
C:\OpenSees\bin\OpenSees.exe
```
{% endtab %}
{% endtabs %}

## Add the server to your app

Pick your computer, and whether you use Rhino, at the top of each block. Write the paths in full,
as there: an app started from the Dock or the Start menu does not see your terminal's PATH, and it
does not expand `~`.

### Claude Desktop

In Claude, open **Settings → Developer → Edit Config**. It opens `claude_desktop_config.json`. Add
`alpaca4d` under `mcpServers`:

{% tabs %}
{% tab title="Mac, Apple chip · With Rhino" %}
```json
{
  "mcpServers": {
    "alpaca4d": {
      "command": "/Applications/Rhino 8.app/Contents/Frameworks/RhCore.framework/Versions/A/Resources/dotnet/arm64/dotnet",
      "args": ["/Users/<you>/Library/Application Support/Alpaca4d/mcp/Alpaca4d.Mcp.dll"]
    }
  }
}
```
{% endtab %}
{% tab title="Mac, Intel · With Rhino" %}
```json
{
  "mcpServers": {
    "alpaca4d": {
      "command": "/Applications/Rhino 8.app/Contents/Frameworks/RhCore.framework/Versions/A/Resources/dotnet/x86_64/dotnet",
      "args": ["/Users/<you>/Library/Application Support/Alpaca4d/mcp/Alpaca4d.Mcp.dll"]
    }
  }
}
```
{% endtab %}
{% tab title="Windows · With Rhino" %}
```json
{
  "mcpServers": {
    "alpaca4d": {
      "command": "C:\\Program Files\\dotnet\\dotnet.exe",
      "args": ["C:\\Users\\<you>\\AppData\\Roaming\\Alpaca4d\\mcp\\Alpaca4d.Mcp.dll"]
    }
  }
}
```
{% endtab %}
{% tab title="Mac · Without Rhino" %}
```json
{
  "mcpServers": {
    "alpaca4d": {
      "command": "/Users/<you>/.dotnet/tools/alpaca4d-mcp",
      "args": ["--opensees", "/Users/<you>/OpenSees/bin/OpenSees"]
    }
  }
}
```
{% endtab %}
{% tab title="Windows · Without Rhino" %}
```json
{
  "mcpServers": {
    "alpaca4d": {
      "command": "C:\\Users\\<you>\\.dotnet\\tools\\alpaca4d-mcp.exe",
      "args": ["--opensees", "C:\\OpenSees\\bin\\OpenSees.exe"]
    }
  }
}
```
{% endtab %}
{% endtabs %}

If the file has servers already, add the `"alpaca4d": { … }` part beside them, with a comma after
the `}` of the one before it. In JSON, each backslash is written twice. Quit Claude completely and
start it again. Alpaca4d's tools then show in the tools menu of a chat.

### Claude Code

In a terminal:

{% tabs %}
{% tab title="Mac, Apple chip · With Rhino" %}
```sh
claude mcp add --scope user alpaca4d -- "/Applications/Rhino 8.app/Contents/Frameworks/RhCore.framework/Versions/A/Resources/dotnet/arm64/dotnet" "/Users/<you>/Library/Application Support/Alpaca4d/mcp/Alpaca4d.Mcp.dll"
```

To give a long analysis ten minutes, start Claude Code with `MCP_TOOL_TIMEOUT=600000 claude`.
{% endtab %}
{% tab title="Mac, Intel · With Rhino" %}
```sh
claude mcp add --scope user alpaca4d -- "/Applications/Rhino 8.app/Contents/Frameworks/RhCore.framework/Versions/A/Resources/dotnet/x86_64/dotnet" "/Users/<you>/Library/Application Support/Alpaca4d/mcp/Alpaca4d.Mcp.dll"
```

To give a long analysis ten minutes, start Claude Code with `MCP_TOOL_TIMEOUT=600000 claude`.
{% endtab %}
{% tab title="Windows · With Rhino" %}
```sh
claude mcp add --scope user alpaca4d -- "C:\Program Files\dotnet\dotnet.exe" "C:\Users\<you>\AppData\Roaming\Alpaca4d\mcp\Alpaca4d.Mcp.dll"
```

To give a long analysis ten minutes, start Claude Code with `$env:MCP_TOOL_TIMEOUT=600000; claude` in PowerShell.
{% endtab %}
{% tab title="Mac · Without Rhino" %}
```sh
claude mcp add --scope user alpaca4d -- "/Users/<you>/.dotnet/tools/alpaca4d-mcp" --opensees "/Users/<you>/OpenSees/bin/OpenSees"
```

To give a long analysis ten minutes, start Claude Code with `MCP_TOOL_TIMEOUT=600000 claude`.
{% endtab %}
{% tab title="Windows · Without Rhino" %}
```sh
claude mcp add --scope user alpaca4d -- "C:\Users\<you>\.dotnet\tools\alpaca4d-mcp.exe" --opensees "C:\OpenSees\bin\OpenSees.exe"
```

To give a long analysis ten minutes, start Claude Code with `$env:MCP_TOOL_TIMEOUT=600000; claude` in PowerShell.
{% endtab %}
{% endtabs %}

`/mcp` in Claude Code lists the server.

### Codex

In a terminal:

{% tabs %}
{% tab title="Mac, Apple chip · With Rhino" %}
```sh
codex mcp add alpaca4d -- "/Applications/Rhino 8.app/Contents/Frameworks/RhCore.framework/Versions/A/Resources/dotnet/arm64/dotnet" "/Users/<you>/Library/Application Support/Alpaca4d/mcp/Alpaca4d.Mcp.dll"
```
{% endtab %}
{% tab title="Mac, Intel · With Rhino" %}
```sh
codex mcp add alpaca4d -- "/Applications/Rhino 8.app/Contents/Frameworks/RhCore.framework/Versions/A/Resources/dotnet/x86_64/dotnet" "/Users/<you>/Library/Application Support/Alpaca4d/mcp/Alpaca4d.Mcp.dll"
```
{% endtab %}
{% tab title="Windows · With Rhino" %}
```sh
codex mcp add alpaca4d -- "C:\Program Files\dotnet\dotnet.exe" "C:\Users\<you>\AppData\Roaming\Alpaca4d\mcp\Alpaca4d.Mcp.dll"
```
{% endtab %}
{% tab title="Mac · Without Rhino" %}
```sh
codex mcp add alpaca4d -- "/Users/<you>/.dotnet/tools/alpaca4d-mcp" --opensees "/Users/<you>/OpenSees/bin/OpenSees"
```
{% endtab %}
{% tab title="Windows · Without Rhino" %}
```sh
codex mcp add alpaca4d -- "C:\Users\<you>\.dotnet\tools\alpaca4d-mcp.exe" --opensees "C:\OpenSees\bin\OpenSees.exe"
```
{% endtab %}
{% endtabs %}

The Codex app and the Codex CLI share it. The command writes a section `[mcp_servers.alpaca4d]`
in Codex's settings, `config.toml` in the `.codex` folder of your home folder. To give a long
analysis ten minutes, add this line under that section:

```toml
tool_timeout_sec = 600
```

### VS Code

Alpaca4d works in GitHub Copilot's agent mode. Run **MCP: Open User Configuration** from the
Command Palette and add:

{% tabs %}
{% tab title="Mac, Apple chip · With Rhino" %}
```json
{
  "servers": {
    "alpaca4d": {
      "type": "stdio",
      "command": "/Applications/Rhino 8.app/Contents/Frameworks/RhCore.framework/Versions/A/Resources/dotnet/arm64/dotnet",
      "args": ["/Users/<you>/Library/Application Support/Alpaca4d/mcp/Alpaca4d.Mcp.dll"]
    }
  }
}
```
{% endtab %}
{% tab title="Mac, Intel · With Rhino" %}
```json
{
  "servers": {
    "alpaca4d": {
      "type": "stdio",
      "command": "/Applications/Rhino 8.app/Contents/Frameworks/RhCore.framework/Versions/A/Resources/dotnet/x86_64/dotnet",
      "args": ["/Users/<you>/Library/Application Support/Alpaca4d/mcp/Alpaca4d.Mcp.dll"]
    }
  }
}
```
{% endtab %}
{% tab title="Windows · With Rhino" %}
```json
{
  "servers": {
    "alpaca4d": {
      "type": "stdio",
      "command": "C:\\Program Files\\dotnet\\dotnet.exe",
      "args": ["C:\\Users\\<you>\\AppData\\Roaming\\Alpaca4d\\mcp\\Alpaca4d.Mcp.dll"]
    }
  }
}
```
{% endtab %}
{% tab title="Mac · Without Rhino" %}
```json
{
  "servers": {
    "alpaca4d": {
      "type": "stdio",
      "command": "/Users/<you>/.dotnet/tools/alpaca4d-mcp",
      "args": ["--opensees", "/Users/<you>/OpenSees/bin/OpenSees"]
    }
  }
}
```
{% endtab %}
{% tab title="Windows · Without Rhino" %}
```json
{
  "servers": {
    "alpaca4d": {
      "type": "stdio",
      "command": "C:\\Users\\<you>\\.dotnet\\tools\\alpaca4d-mcp.exe",
      "args": ["--opensees", "C:\\OpenSees\\bin\\OpenSees.exe"]
    }
  }
}
```
{% endtab %}
{% endtabs %}

If the file has servers already, add the `"alpaca4d": { … }` part beside them, with a comma after
the `}` of the one before it. Then pick **Agent** in the Chat view. Alpaca4d's tools are in its
list of tools.

### Other apps

Cursor and the other apps that run MCP servers on your computer take the same command and
arguments in their MCP settings. Most use a JSON file with `mcpServers`, like Claude Desktop's.

## Check

Ask the assistant: *What does Alpaca4d's status say?* It calls the server's `status` tool, then
tells you the version, where OpenSees is, whether there is a licence, and the folder its files go
to. If OpenSees is not found, see [Good to know](#good-to-know).

Then give it a first structure:

> Model a simply supported steel beam, 6 m long, an IPE 300 in S355, with 10 kN/m downwards along
> it. Solve it, and give me the deflection at midspan and the reactions.

It should find a reaction of 30 kN at each support, half the load, and a deflection of 10.3 mm at
midspan.

## What it can do

The assistant has every component as a function: materials and sections, beams, shells and solids,
supports, constraints, loads and combinations. It also has the analyses (static, natural
vibration, buckling, time history, pushover, footfall), the results, the steel, timber and concrete
checks, section sizing, topology optimisation, embodied carbon and reports. It meshes outlines,
and STEP and IGES files, with gmsh. It writes [Model View](basics/visualisation/model-view.md)
pages that you open in a browser. Before each kind of work, it reads Alpaca4d's guide to it: the
same guide [Rhino's AI panel](#in-the-rhino-ai-panel) reads.

It does not take Rhino geometry such as Breps and NURBS surfaces. It takes points, lines, meshes,
flat outlines and CAD files instead. Design studies with the [Explorer](basics/optimisation/explorer-inputs.md)
stay in Grasshopper.

## Good to know

- **What the assistant reads goes to the company behind your app.** The server runs on your
  computer and sends nothing anywhere. But the assistant reads the server's answers, and they go
  to the AI company, as everything you type in the chat does.
- **Its files.** Each session has a folder under `Alpaca4d.Mcp` in your system's temporary folder,
  and `status` gives its path. In it, `runs` holds OpenSees' input and results, `views` holds the
  Model View pages and chart pictures, and `calls.json` holds every call made. The assistant can
  replay the calls in a later session. To keep the files elsewhere, set `ALPACA4D_MCP_FOLDER` in
  the server's settings, as below.
- **OpenSees not found.** The server takes the path after `--opensees` first, then the
  `OPENSEES` setting, then an OpenSees on the PATH, then the one Grasshopper uses. Give
  `--opensees` and the path, and start the app again.
- **gmsh not found.** Only meshing needs gmsh. The server takes the path after `--gmsh` first,
  then the `GMSH` setting, then the one Grasshopper uses, and otherwise looks where Homebrew and
  the downloads put it, and on the PATH. `status` says which it found, or why it found none.
- **Settings for the server.** `OPENSEES`, `GMSH`, `ALPACA4D_LICENSE` (a licence file kept somewhere else)
  and `ALPACA4D_MCP_FOLDER` go in the server's `env` in the app's settings, for example
  `"env": { "ALPACA4D_LICENSE": "/Users/<you>/Documents/license.bin" }` in Claude Desktop's file.
- **A licence is for one computer**, the same as in Grasshopper. The free limits are the same too:
  50 elements, or 500 for a topology optimisation.
- **.NET somewhere unusual.** If `alpaca4d-mcp` says it cannot find .NET, for example because
  .NET came from Homebrew, add `DOTNET_ROOT` to the server's `env`, set to the folder that holds
  the `dotnet` program.
- **After an update.** With Rhino, update Alpaca4d in the Package Manager and open Grasshopper
  once. On Windows, close the AI app first: a running server keeps its files, and the copy is
  refreshed the next time Grasshopper loads Alpaca4d with it closed. Without Rhino, run
  `dotnet tool update --global Alpaca4d.Mcp`. Then start the AI app again.
- **At work.** An organisation can allow only the MCP servers its administrators approve. If the
  server does not start, ask them to add it.

## See also

- [Setup](setup.md) — OpenSees and gmsh
- [License](references/license.md) — what a licence unlocks, and the limits without one
- [API reference](https://alpaca4d.github.io/api/) — the same functions, for your own .NET programs
