# ⚙️ Setup

Alpaca4d uses [OpenSees](https://opensees.berkeley.edu/) as its analysis engine. OpenSees is a free, open-source software developed at UC Berkeley — you need to download and install it separately, then tell Alpaca4d where to find it.

## Step 1 — Download OpenSees

Go to the official OpenSees download page and download the file for your computer:

👉 [https://opensees.berkeley.edu/OpenSees/user/download.php](https://opensees.berkeley.edu/OpenSees/user/download.php)

You can also reach this page directly from Grasshopper via **Alpaca4d → Settings → Download OpenSees...**.

{% tabs %}
{% tab title="Mac, Apple chip" %}
Download the Mac file whose name ends in `-ARM.tar.gz`, and double-click it to unpack it. You get a folder with two folders in it: `bin`, which holds OpenSees, and `lib`, which OpenSees needs beside it.

Move the whole folder somewhere permanent, Applications for example, and keep `bin` and `lib` together. OpenSees is then, for example, `/Applications/OpenSees3.8.0/bin/OpenSees`.

macOS flags a downloaded program and will not run it. **Set OpenSees Executable...**, in step 2, clears that flag; if it cannot, it says so, with the command that does.
{% endtab %}
{% tab title="Mac, Intel" %}
Download the Mac file whose name ends in `-x86.tar.gz`, and double-click it to unpack it. You get a folder with two folders in it: `bin`, which holds OpenSees, and `lib`, which OpenSees needs beside it.

Move the whole folder somewhere permanent, Applications for example, and keep `bin` and `lib` together. OpenSees is then, for example, `/Applications/OpenSees3.8.0/bin/OpenSees`.

macOS flags a downloaded program and will not run it. **Set OpenSees Executable...**, in step 2, clears that flag; if it cannot, it says so, with the command that does.
{% endtab %}
{% tab title="Windows" %}
Download the Windows 64 bit file, whose name ends in `-x64.exe`, and run it: it unpacks a folder with two folders in it, `bin`, which holds `OpenSees.exe`, and `lib`, which OpenSees needs beside it.

Move the whole folder somewhere permanent, and keep `bin` and `lib` together. OpenSees is then, for example, `C:\OpenSees\bin\OpenSees.exe`.
{% endtab %}
{% endtabs %}

An OpenSees built with Mumps solves large models on every core of the machine, and Alpaca4d uses it when it finds it: see [Solving on several cores](#solving-on-several-cores).

{% hint style="info" %}
The [Ten Node Tetrahedron](basics/elements/ten-node-tetrahedron.md) needs an OpenSees built from the master branch since 16 October 2026. OpenSees 3.8.0 and the releases before it do not have the element's fixes, and Run Analysis says so rather than solve with it. Every other element runs on 3.8.0.
{% endhint %}

## Step 2 — Set the OpenSees Executable in Alpaca4d

Once OpenSees is downloaded:

1. Open Rhino3D and launch Grasshopper.
2. In the Grasshopper menu bar, click **Alpaca4d → Settings → Set OpenSees Executable...**
3. A file browser opens — navigate to and select the OpenSees executable you downloaded.
4. A confirmation message will appear: `OpenSees path set to: ...`

The path is saved automatically and persists across sessions — you only need to do this once.

## Step 3 — Run an Analysis

With the executable set, any Alpaca4d analysis component (Run Analysis, Natural Vibration, Moment Curvature, etc.) will find and launch OpenSees automatically.

If the path is not configured, the component will show a red error:

> *OpenSees executable path is not configured. Use Alpaca4d → Settings → Set OpenSees Executable in the Grasshopper menu.*

## Meshing with gmsh

[Mesh Solid](basics/utility/mesh-solid.md) and [Mesh Surface](basics/utility/mesh-surface.md) mesh with [gmsh](https://gmsh.info), a free mesher by Christophe Geuzaine and Jean-François Remacle. Like OpenSees, you install it yourself: Alpaca4d does not include it.

{% tabs %}
{% tab title="Mac" %}
In Terminal, `brew install gmsh` ([Homebrew](https://brew.sh)), or download it from [gmsh.info](https://gmsh.info/#Download) and drag Gmsh into Applications.

If macOS stops gmsh from running, the component says so, with the command that clears it: `xattr -dr com.apple.quarantine` on the folder gmsh is in.
{% endtab %}
{% tab title="Windows" %}
Download it from [gmsh.info](https://gmsh.info/#Download) and unzip it, into Program Files or anywhere else.
{% endtab %}
{% endtabs %}

Alpaca4d looks for gmsh where Homebrew and the downloads put it, and on the PATH. If it is somewhere else, point Alpaca4d at it with **Alpaca4d → Settings → Set gmsh Executable...**: on a Mac, pick Gmsh.app or the `gmsh` program inside it. **Clear gmsh Path** goes back to looking for it. **Download gmsh...** opens its download page. Alpaca4d needs gmsh 4.11 or later.

## Resetting the Path

To clear a previously saved path, go to **Alpaca4d → Settings → Clear OpenSees Path**. You can then set a new one with "Set OpenSees Executable...".

**Alpaca4d → Settings → Display...** sets the colours [Model View](basics/visualisation/model-view.md) draws node ids, element ids, section names, loads, gravity, masses, result values, the elements' edges and the bars and stirrups of a Concrete Section in. They are kept in the same settings file as the OpenSees path.

## Solving on several cores

The OpenSees downloaded from UC Berkeley solves on one core. An OpenSees built with **Mumps**
factorises on every core of the machine. On a large model that makes an analysis 2 to 18 times
quicker, and it needs less memory. On a small one it makes no difference.
[Analysis Settings](basics/analysis/analysis-settings.md#solving-on-several-cores) has the timings.

Alpaca4d works with either OpenSees, and nothing in a definition has to change. The default System,
`Auto`, uses Mumps when the OpenSees has it, and `BandSPD` on one core when it does not. To use an
OpenSees built with Mumps, point Alpaca4d at it like any other, with **Alpaca4d → Settings → Set
OpenSees Executable...**.

Every analysis then solves on all the cores. To use fewer, right-click
[Analysis Settings](basics/analysis/analysis-settings.md#right-click-menu) and pick a number under
**Cores for Mumps**. [Natural Vibration](basics/analysis/natural-vibration.md) always uses every
core, and so does [Linear Buckling](basics/analysis/linear-buckling.md) on an OpenSees newer than
3.8.0.
