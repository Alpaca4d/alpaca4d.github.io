---
description: Connect Claude, Codex, VS Code or another AI assistant to Alpaca4d through its MCP server, with Rhino or without it.
---

# 🤖 AI assistants

Alpaca4d comes with an **MCP server**. It is a small program that lets an AI assistant build a
structural model with Alpaca4d, solve it with OpenSees on your computer and read the results.
The assistant can be Claude, Codex, GitHub Copilot in VS Code, or any app that speaks the
[Model Context Protocol](https://modelcontextprotocol.io). You describe the structure in words;
the assistant builds it a step at a time and tells you what it found.

The server needs no Rhino. It runs Alpaca4d's components as functions, with the same names, inputs
and defaults as on the canvas. How you get it depends on whether you have Rhino:

|                | With Rhino and Grasshopper                       | Without Rhino                               |
| -------------- | ------------------------------------------------ | ------------------------------------------- |
| **The server** | Comes with Alpaca4d, from the Package Manager    | One command installs it                     |
| **.NET**       | Rhino 8 and Rhino 9 bring it                     | You install the .NET SDK                    |
| **OpenSees**   | The one you set in Grasshopper                   | Yours, named in the app's settings          |
| **Licence**    | The one you activated in Grasshopper             | The licence file, in Alpaca4d's folder      |

## You need

- An AI app that runs MCP servers on your computer: Claude Desktop, Claude Code, Codex, VS Code
  with GitHub Copilot, Cursor and others.
- OpenSees, which you download yourself: see [Setup](setup.md#step-1-download-opensees). For
  meshing, gmsh too.
- For models of more than 50 elements, a [licence](references/license.md). Without one, the
  server has the same limits as Grasshopper.

## With Rhino and Grasshopper

1. **Install Alpaca4d 0.13 or later** from the Package Manager ([Installation](installation.md)),
   or update it.
2. **Open Grasshopper once.** When Grasshopper loads Alpaca4d, it copies the server into
   Alpaca4d's own folder. Each update refreshes the copy there, so its path never changes:
   - Mac: `/Users/<you>/Library/Application Support/Alpaca4d/mcp/Alpaca4d.Mcp.dll`
   - Windows: `C:\Users\<you>\AppData\Roaming\Alpaca4d\mcp\Alpaca4d.Mcp.dll`

   Here `<you>` is your user name.
3. **Point Grasshopper at OpenSees**, if you have not already: **Alpaca4d → Settings → Set
   OpenSees Executable...** ([Setup](setup.md)). The server reads that setting, the gmsh one and
   your licence, so there is nothing more to set.
4. **Add the server to your app** ([below](#add-the-server-to-your-app)) with this command and
   argument.

   On a Mac, the command is the .NET inside Rhino, so there is nothing to install:

   ```text
   /Applications/Rhino 8.app/Contents/Frameworks/RhCore.framework/Versions/A/Resources/dotnet/arm64/dotnet
   ```

   On an Intel Mac, write `x86_64` in place of `arm64`. With Rhino 9, write `Rhino 9.app` in place
   of `Rhino 8.app`. The argument is the server:

   ```text
   /Users/<you>/Library/Application Support/Alpaca4d/mcp/Alpaca4d.Mcp.dll
   ```

   On Windows, the command is:

   ```text
   C:\Program Files\dotnet\dotnet.exe
   ```

   Rhino 8.20 and later install .NET 8 there. To check, run `dotnet --list-runtimes` in a Command
   Prompt: one line must start with `Microsoft.NETCore.App 8` or a higher number. If none does,
   install the [.NET 8 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0). The argument is
   the server:

   ```text
   C:\Users\<you>\AppData\Roaming\Alpaca4d\mcp\Alpaca4d.Mcp.dll
   ```

   **Rhino 7** brings no .NET 8. Install the [.NET 8 Runtime](https://dotnet.microsoft.com/download/dotnet/8.0),
   then use `/usr/local/share/dotnet/dotnet` as the command on a Mac, or the one above on Windows.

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
   looks for gmsh where Homebrew and the downloads put it, and on the PATH.
4. **Add your licence**, if you have one. Save the licence file we emailed you as `license.bin` in
   Alpaca4d's folder, and make the folder if it is not there:
   - Mac: `/Users/<you>/Library/Application Support/Alpaca4d/`
   - Windows: `C:\Users\<you>\AppData\Roaming\Alpaca4d\`

   It is the same file Grasshopper users add with **Alpaca4d → License → Activate License**.
   Without it, models of up to 50 elements still solve.
5. **Add the server to your app** ([below](#add-the-server-to-your-app)) with this command and
   arguments:

   |         | Command                                         | Arguments                                                                    |
   | ------- | ----------------------------------------------- | ---------------------------------------------------------------------------- |
   | Mac     | `/Users/<you>/.dotnet/tools/alpaca4d-mcp`       | `--opensees`, then OpenSees' path, e.g. `/Users/<you>/OpenSees/bin/OpenSees` |
   | Windows | `C:\Users\<you>\.dotnet\tools\alpaca4d-mcp.exe` | `--opensees`, then OpenSees' path, e.g. `C:\OpenSees\bin\OpenSees.exe`       |

## Add the server to your app

Write the paths in full. An app started from the Dock or the Start menu does not see your
terminal's PATH, and it does not expand `~`. Below, `COMMAND` and `ARGUMENT` stand for the ones in
your table above.

### Claude Desktop

In Claude, open **Settings → Developer → Edit Config**. It opens `claude_desktop_config.json`. Add
`alpaca4d` under `mcpServers`, beside any servers already there. With Rhino, on a Mac:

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

Without Rhino, on Windows:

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

In JSON, each backslash is written twice. Quit Claude completely and start it again. Alpaca4d's
tools then show in the tools menu of a chat.

### Claude Code

In a terminal:

```sh
claude mcp add --scope user alpaca4d -- "COMMAND" "ARGUMENT"
```

With Rhino, on a Mac:

```sh
claude mcp add --scope user alpaca4d -- "/Applications/Rhino 8.app/Contents/Frameworks/RhCore.framework/Versions/A/Resources/dotnet/arm64/dotnet" "$HOME/Library/Application Support/Alpaca4d/mcp/Alpaca4d.Mcp.dll"
```

`/mcp` in Claude Code lists it. To give a long analysis ten minutes, start Claude Code with
`MCP_TOOL_TIMEOUT=600000` in its environment.

### Codex

In a terminal:

```sh
codex mcp add alpaca4d -- "COMMAND" "ARGUMENT"
```

The Codex app and the Codex CLI share it. To give a long analysis ten minutes, open
`~/.codex/config.toml` (`%USERPROFILE%\.codex\config.toml` on Windows) and add this line under
`[mcp_servers.alpaca4d]`:

```toml
tool_timeout_sec = 600
```

### VS Code

Alpaca4d works in GitHub Copilot's agent mode. Run **MCP: Open User Configuration** from the
Command Palette and add:

```json
{
  "servers": {
    "alpaca4d": {
      "type": "stdio",
      "command": "COMMAND",
      "args": ["ARGUMENT"]
    }
  }
}
```

Then pick **Agent** in the Chat view. Alpaca4d's tools are in its list of tools.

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
same guide Rhino's AI panel reads.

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
- **Settings for the server.** `OPENSEES`, `ALPACA4D_LICENSE` (a licence file kept somewhere else)
  and `ALPACA4D_MCP_FOLDER` go in the server's `env` in the app's settings, for example
  `"env": { "ALPACA4D_LICENSE": "/Users/<you>/Documents/license.bin" }` in Claude Desktop's file.
- **A licence is for one computer**, the same as in Grasshopper. The free limits are the same too:
  50 elements, or 500 for a topology optimisation.
- **.NET somewhere unusual.** If `alpaca4d-mcp` says it cannot find .NET, for example because
  .NET came from Homebrew, add `DOTNET_ROOT` to the server's `env`, set to the folder that holds
  the `dotnet` program.
- **After an update.** With Rhino, update Alpaca4d in the Package Manager and open Grasshopper
  once. Without Rhino, run `dotnet tool update --global Alpaca4d.Mcp`. Then start the AI app again.
- **At work.** An organisation can allow only the MCP servers its administrators approve. If the
  server does not start, ask them to add it.

## See also

- [Setup](setup.md) — OpenSees and gmsh
- [License](references/license.md) — what a licence unlocks, and the limits without one
- [API reference](https://alpaca4d.github.io/api/) — the same functions, for your own .NET programs
