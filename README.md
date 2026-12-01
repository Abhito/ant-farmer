# Ant Farmer

An ant colony strategy game written in C# for the Godot engine.

**Engine version: Godot 4.7.2-stable, .NET build** (the C# build, sometimes called "mono"), with **.NET SDK 8**. The project was built and tested with exactly these versions (`Ant Farmer.csproj` pins `Godot.NET.Sdk/4.7.2`, target `net8.0`; tested with .NET SDK 8.0.303).

**How to apply the code:** this folder is a complete Godot project. There is nothing to copy into the engine, no engine modifications, and no plugins. Install the two requirements below, then open `project.godot` in Godot.

## Requirements

1. **Godot 4.7.2 .NET**
   - Download **Godot Engine – .NET**, version **4.7.2-stable**, from [https://godotengine.org/download](https://godotengine.org/download) (older versions: [https://godotengine.org/download/archive](https://godotengine.org/download/archive)).
   - The file name includes `mono`: `Godot_v4.7.2-stable_mono_win64.zip` on Windows, `Godot_v4.7.2-stable_mono_macos.universal.zip` on macOS.
   - Do **not** use the standard (non-.NET) download. It can't run C# and won't open this project correctly.
   - Godot is self-contained: extract the zip and run it. No installer.
2. **.NET SDK 8 or later**
   - Godot's .NET build doesn't include the C# compiler. Install the SDK from [https://dotnet.microsoft.com/download](https://dotnet.microsoft.com/download).
   - Use the 64-bit SDK with the 64-bit editor (on Apple Silicon Macs, the Arm64 SDK).

## Import and open the project

1. Unzip the submission (or clone the repository) to a local folder.
2. Launch the **Godot .NET** editor. The Project Manager window opens first.
3. Click **Import**.
4. Browse to this repository and select `project.godot`, then click **Import & Edit** (or **Open**).
5. Godot will import assets and open the **Ant Farmer** editor.

After the first import, the project appears in the Project Manager list. Double-click it (or select it and click **Edit**) to open it again.

If Godot asks you to choose an editor version, pick **4.7 .NET**. Opening the project with a standard (non-.NET) editor will fail or disable C# features.

**If the C# code doesn't build on first open** (errors about missing scripts or assemblies): click **Build** (the hammer icon, top right of the editor), or run `dotnet build` in the project folder, then run the project again.

## Run a match

1. Click **Run Project** (or press **F5**). The main scene is `scenes/Main.tscn`.
2. Two AI colonies, red and blue, play against each other. Each colony gathers food, spends it on ants, and wins by destroying the enemy nest; after 10 minutes, the side with more nest HP left wins. In the main scene red is the learning Commander and blue the scripted Baseline opponent (change them on the **GameRunner** node). The rules, ant types and AI are described in [docs/GAME_DESIGN.md](docs/GAME_DESIGN.md), [docs/ANTS.md](docs/ANTS.md) and [docs/AI.md](docs/AI.md). The main scene plays seed 1 on `maps/arena.txt`; turn on **Randomize Seed** to get a new seed each run. The same seed replays the same match (unless **Keep learning** is on, since the Commander then starts with the weights it learned before).

Controls (everything is on screen; keys are optional shortcuts):

| Mouse | Action |
|---|---|
| **Scroll wheel** | Zoom in and out, toward the cursor |
| **Drag** (any button) | Move around the map |
| **Click a nest** | Open that colony: nest, food, what it's building, a list of all its ants grouped by type, and what its commander is doing and why |
| **Click an ant** (on the map or in the list) | Show what it's doing, its stats, and how it scored each option. **Follow** keeps the camera on it; **‹** goes back to its colony |
| **Toolbar** (bottom) | Pause, restart, speed (0.5× to 8×), fog of war view (off, red's, blue's), map choice and **New map**, **Fit view**, the **Legend**, and **Keep learning** (off by default: when on, each side's Commander keeps the stance weights it learned when you restart or start a new map, instead of starting over) |

| Key | Same as |
|---|---|
| **Space** / **R** | Pause / restart |
| **F** | Cycle the fog of war view |
| **L** | Legend |
| **Esc** | Close the inspector |
| **N** / **1-4** | New map / generate with the Open, Caves, Highlands or Contested preset |

## Play on generated maps

The map generator (`tools/MapGenerator.Core`) is plain C# and is built into the game. On the **GameRunner** node, under **Map**, set **Map Source** to **Generated**, then pick a **Map Preset**, **Map Seed**, and whether to **Repair** the map. Or pick a preset from the toolbar's map list (or press **1-4**), and press **New map** (**N**) for the next seed, while the game runs.

Every generated map goes through the validity checker before the match starts. A map that fails is rejected, and the next seed is tried; the console says why. The toolbar shows which map is playing, e.g. `map Caves 7`.

From the command line, add options after `--`:

```
Godot_v4.7.2-stable_mono_win64_console.exe --headless --path . --fixed-fps 60 --quit-after 12000 res://scenes/Main.tscn -- map=Caves:7 sim_speed=3
```

| Option | Meaning |
|---|---|
| `map=Caves:7` | Generated map: preset and seed |
| `raw` | Skip the generator's repair step |
| `map_file=res://maps/arena_large.txt` | Play a map file |
| `seed=12` | Match seed |
| `red=Commander blue=Turtle` | Controller for each side |
| `red_stance=assault` | Make that side Manual, holding this stance (`blue_stance` for blue) |
| `ants=generalist:4,flyer:1` | Starting ants per side, by type |
| `sim_speed=4` | Game seconds per real second |
| `keep_learning` | Start with **Keep learning** on |
| `fog=red`, `legend`, `select=3`, `zoom=3` | Start with that fog view, the legend shown, something selected (an ant id, a colony such as `red`, or its first ant of a type such as `red:flyer`), or zoomed in |
| `shot=out.png shot_at=35` | Save a screenshot at 35 s of game time, then quit (needs a window, so leave out `--headless`) |

## Generate and analyze maps

The generator, its parameters and presets are described in [docs/MAP_GENERATION.md](docs/MAP_GENERATION.md) and [docs/PERLIN_ROCK_GENERATION_GUIDE.md](docs/PERLIN_ROCK_GENERATION_GUIDE.md).

1. **Batch:** generate, check and measure 800 preset maps (4 presets × 100 seeds, raw and repaired) and 570 parameter-sweep maps (about 5 minutes):
   ```
   Godot_v4.7.2-stable_mono_win64_console.exe --headless --path . res://scenes/MapBatch.tscn -- 100 30
   ```
   This writes `results/maps/maps.csv` (one row per map: validity, failed rules, measurements) and the map files to `results/maps/generated/`.
2. **Plots and tables:** needs Python 3 with matplotlib (`pip install matplotlib`):
   ```
   python tools/plot_maps.py
   ```
   This writes `results/maps/summary.md` (validity rates, medians), `distributions.png`, `expressive_range.png` and `sweeps.png`.
3. **Check map files:** `res://scenes/MapCheck.tscn -- <file or folder>` prints each map's problems and measurements. `-- selftest` breaks a good map in 12 ways and confirms the checker catches each one, and confirms its path costs match the game's A*.
4. **Generator on its own (no Godot):** `dotnet run --project tools/MapGenerator.Cli -- Caves 1234` saves `maps/Caves_1234.txt`. See `tools/MapGenerator.Cli/README.md`.

Screenshots of generated maps in play, and two failed maps, are in `results/maps/screenshots/`.

## Change the match settings

Select the **GameRunner** node in `scenes/Main.tscn` and edit its properties in the Inspector:

- **Match**: seed (or **Randomize Seed**), time limit, starting food, starting ant counts by type, ant speed, and **Sim Speed** (game seconds per real second, e.g. 2 = double speed).
- **AI**: which controller runs each side (**Commander**, **Baseline**, **Rush**, **Economy**, **Turtle**, **Raider**, or **Manual**), the manual stances, **Log Role Changes**, which prints role switches, stance changes, and builds to the Output panel, and **Keep Learning** (same as the toolbar toggle).

## Run headless (no window)

A full match can be played from the terminal in under a second. Results print to the console. Run this from the repository folder, using your own path to the Godot .NET **console** executable:

```
Godot_v4.7.2-stable_mono_win64_console.exe --headless --path . --fixed-fps 60 --quit-after 12000 res://scenes/Main.tscn -- sim_speed=3
```

On macOS the executable is inside the app: `Godot_mono.app/Contents/MacOS/Godot` (use the path of your downloaded app).

`--quit-after 12000` stops after 12,000 frames, which is 200 seconds at 60 frames per second; `sim_speed=3` runs the game three times faster, so that covers a full 600 s match. Add other options after `--`, for example `-- sim_speed=3 seed=12 blue=Turtle`.

## Run the evaluation (1,360 matches)

Needs Python 3 and the .NET SDK. Close the Godot editor first (or run from a copy of the project folder), then from the repository folder:

```
python tools/run_evaluation.py --godot PATH/TO/Godot_v4.7.2-stable_mono_win64_console.exe
```

It builds the project, plays the matches in parallel headless processes (about 3 minutes with 14 processes), and writes:

- `results/results.csv`: one row per match (map and its measured geometry, winner, each side's nest HP left, food delivered and kills, ants built by type, time in each Commander stance, Breaker nest hits, length, end reason, ...)
- `results/summary.md`: the tables (win rates with 95% confidence intervals, average nest HP margin, results by map type, pile-size breakdown, ablations, side check)

The matches play on 40 generated test maps, ten each of Open, Caves, Highlands and Contested, and every opponent meets every map from both sides. What the results show: [docs/EVALUATION.md](docs/EVALUATION.md), with the full analysis in [results/map-type-analysis.md](results/map-type-analysis.md). To redo the tables from an existing CSV: `python tools/summarize_results.py results/results.csv`. The list of matches is in `scripts/Tools/BatchRunner.cs`.

## Run a learning series

The Commander's stance weights can carry over from one match to the next, so it keeps learning against the same opponent. `scenes/LearningSeries.tscn` plays a series against one opponent and writes each match's result and the weights after it to a CSV:

```
Godot_v4.7.2-stable_mono_win64_console.exe --headless --path . res://scenes/LearningSeries.tscn -- opponent=Turtle matches=20
```

| Option | Meaning |
|---|---|
| `opponent=Turtle` | Opponent (default Turtle) |
| `matches=20` | Number of matches (default 20) |
| `carry=off` | Start every match with fresh weights, for comparison (default: learning carries over) |
| `out=path.csv` | Output file (default `results/learning_series_<opponent>_<carry or fresh>.csv`) |

The Commander alternates between red and blue, and the matches rotate through the 40 test maps. For example, over 20 matches against Turtle the Commander won 11 with learning carried over and 13 starting fresh each time: 20 matches is too few to show a difference either way, so use longer or repeated series to measure it.

## Attribution

- **Engine (Godot 4.7.2, MIT license):** the engine itself and its C# bindings (`Godot.NET.Sdk`). Rendering uses Godot's built-in 2D drawing calls.
- **Our code:** everything in `scenes/`, `scripts/`, `maps/` and `tools/`: the simulation, plain C# grid pathfinder (A* and lazy backward Dijkstra cost maps), fog of war and colony blackboard, per-ant utility AI and behaviors, learning Commander (utility building + dynamic scripting stances), scripted opponents, interactive HUD/inspector/camera, evaluation runner and scripts, map generator (Perlin noise, cellular automata, Poisson disk food placement, repair), validity checker, map measurements and plots. The generator does not use Godot's `FastNoiseLite` or any generation library. Claude Code with Sonnet 5.5 was used to generate scripts for testing, boilerplate code, and to find documentation or generate guides. GitHub Copilot was used to assist with map generation. 
- **Others:** the cave generator is adapted from RogueBasin's example code (see below). No other third-party code, assets or libraries.
- **Design references:** Millington, *AI for Games*, 3rd ed. (CRC Press, 2019): coordinated movement (§3.7), Dijkstra and A* (§4.2–§4.3), utility AI (§5.7), blackboard architectures (§5.9), tactical locations (§6.1.1), multi-tier AI (§6.4.1), hysteresis (§6.4.2), sense management and region sensing (§11.4, §11.4.4); Perlin noise (§8.3.3), Poisson disk (§8.1.4), generate and test (§8.4.4). Graham, "An Introduction to Utility Theory" (*Game AI Pro*, 2013). Spronck et al., "Adaptive game AI with dynamic scripting" (*Machine Learning* 63, 2006).
- **Map generation references:** the cave generator (`tools/MapGenerator.Core/CellularAutomata.cs`) is adapted from the C# example code in the RogueBasin article "Cellular Automata Method for Generating Random Cave-Like Levels" (https://www.roguebasin.com/index.php/Cellular_Automata_Method_for_Generating_Random_Cave-Like_Levels). Weighted food placement uses the sampling key from Efraimidis & Spirakis, "Weighted random sampling with a reservoir" (2006). The map analysis follows Smith & Whitehead, "Analyzing the expressive range of a level generator" (2010).
