# Ant Farmer: Developer Overview

A top-down 2D ant colony strategy game in Godot 4.7.2 .NET (C#). Two AI colonies, red and blue, gather food to build seven types of ants under fog of war and compete to destroy the enemy nest. See the [README](../README.md) for setup, [GAME_DESIGN.md](GAME_DESIGN.md) for rules, [ANTS.md](ANTS.md) for unit stats, and [AI.md](AI.md) for the AI scoring formulas.

## Project layout

```
maps/                   Text maps (arena.txt, arena_large.txt)
scenes/Main.tscn        Main scene
scripts/GameRunner.cs   Starts a match, steps it on a fixed clock, connects the views
scripts/Sim/            Game logic (plain C#, no drawing)
scripts/Sim/Ai/         Team controllers, WorldSnapshot, and the learning Commander
scripts/View/           Drawing, camera, fog overlay, and interactive HUD/inspector
scripts/Tools/          Batch runner, learning series, generated map loader, and map validator/metrics
tools/                  Standalone map generator CLI/core and evaluation/plot scripts
```

## How it fits together

- **Logic and drawing are separate.** `Simulation` holds the whole match and advances it 10 times a second. It never reads frame time, so a match plays the same in the editor, sped up, or headless.
- **Everything works on the grid.** Only `MapView.GridToWorld` converts grid cells to screen coordinates.
- **Maps are data.** `MapLoader.Parse(text)` builds a map from text, so map files and procedurally generated maps load identically.
- **Multi-tier AI under fog of war** (Millington, *AI for Games*, §6.4.1, §11.4):

```
Commander (every 0.5 s)       decides what to BUILD (utility) and sets the colony STANCE (dynamic scripting)
Blackboard (every tick)       summarizes what the colony knows from ColonyKnowledge (fog of war)
AntBrain (every 0.5 s/ant)    scores allowed roles using utility × stance bias + hysteresis
Role behaviors (every tick)   execute movement, gathering, combat, raiding, pushing, and watching
Pathfinder                    plain C# A* + lazy backward Dijkstra cost maps (O(1) octile for flyers)
```

### Game logic: `scripts/Sim/`

| File | What it does |
|---|---|
| `Simulation.cs` | Full match state: ants, food, nests, build queues, comeback spawns, fog/blackboard updates, simultaneous combat resolution, attack flashes, win check |
| `MatchSettings.cs` | All tunable numbers (unit stats, ranges, timers, AI switches) |
| `MapData.cs`, `MapLoader.cs` | Static map grid, nests, food piles, and parser |
| `Pathfinder.cs` | Plain C# A* and cached backward Dijkstra cost maps; exact O(1) octile cost and straight-line paths for flyers |
| `ColonyKnowledge.cs` | Per-team fog of war: explored cells, seen-now cells, known piles, enemy nest knowledge, and remembered enemy sightings |
| `Blackboard.cs` | Per-tick colony summary derived strictly from `ColonyKnowledge` and own ants |
| `Ant.cs`, `AntType.cs`, `Role.cs`, `Stance.cs` | Ant state, seven unit types and their stats records, roles/orders, and colony stances |
| `AntBrain.cs` | Per-ant utility AI with stance multipliers, hysteresis, and structured decision scores |
| `*Behavior.cs`, `Combat.cs` | Per-role execution (`Gather`, `Defend`, `Intercept`, `AttackNest`, `Rally`, `Explore`, `Raid`, `StopPush`, `Watch`; Flee reuses `Rally` to run home) and target-priority/combat helpers |

### Team AI: `scripts/Sim/Ai/`

| File | What it does |
|---|---|
| `WorldSnapshot.cs` | Read-only fog-of-war snapshot passed to controllers each decision tick |
| `ITeamController.cs`, `Controllers.cs` | Controller interface and factory (`Commander`, `Baseline`, `Rush`, `Economy`, `Turtle`, `Raider`, `Manual`) |
| `Commander/` | `CommanderController` (dynamic scripting stances + emergency dual utility), `StanceWeights` (can be passed from one match's Commander to the next to keep learning), and `BuildUtility` |
| `ScriptedController.cs` | Five fixed scripted opponents (`Baseline`, `Rush`, `Economy`, `Turtle`, `Raider`) using the same ant AI, fog and emergency Defend; they stage Breakers at the rally point, then push until the push is over |
| `ManualController.cs` | Fixed stance and repeating build pattern for manual testing |

### Drawing & UI: `scripts/View/`

| File | What it does |
|---|---|
| `MapView.cs` | Terrain texture, grid/rock/contour lines, nests, defender leash rings, and separate food layer |
| `AntView.cs`, `AntShapes.cs` | Seven unit shapes, health bars, selection/hover/sight rings, fading death marks, attack tracers/flashes |
| `FogView.cs` | Per-team fog texture (unexplored, explored out of sight, visible) and fading remembered enemy outlines |
| `MapCamera.cs` | Cursor-anchored zoom, click-vs-drag panning, ant following, and inspector inset clamping |
| `Hud.cs`, `HudTopBar.cs`, `HudToolbar.cs`, `HudPanels.cs`, `HudInspector.cs`, `HudCommander.cs` | End-of-match banner, top bar (per colony: name and AI, nest health bar, stance badge, ants, food, explored, build progress; the clock in the middle), bottom controls toolbar, legend panel, and live colony/ant score inspector (with the commander's stance chances, learned weights, recent rounds, build scores and army balance drawn as bars and chips) |

## Game rules summary

- **Win:** Reduce the enemy nest from 100 HP to 0. If the 600 s clock expires, tiebreakers are nest HP, living army value, then food delivered.
- **Economy & building:** Starting state is 10 food and 4 Generalists per side (cap 50 living + queued). Delivered food funds one queued ant at a time. Below 3 living ants, the nest spawns a free Generalist every 20 s.
- **Seven ant types:** `Worker` (1), `Generalist` (3), `Autonomous` (3, a Generalist that ignores the stance), `Bomber` (3, explodes on clumps of ground enemies), `Soldier` (6, ranged), `Flyer` (7, flying, ranged), `Breaker` (10, slow siege unit). Only ranged attacks hit flyers; hitting a nest deals 1 recoil damage to the attacker.
- **Fairness & determinism:** All randomness comes from the match seed. Ants sense start-of-tick positions, update order alternates every tick, all attacks resolve simultaneously, and both sides play under identical fog of war. Always test seeds from both sides.
