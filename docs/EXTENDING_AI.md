# Extending the AI

How the AI layers fit together, and how to add a new controller, stance, role, or ant type. For code layout see [OVERVIEW.md](OVERVIEW.md); for all current formulas see [AI.md](AI.md) and [ANTS.md](ANTS.md).

## How the system works

The team AI never micromanages individual ants. It sets the colony's **stance** and decides **what to build**; each ant runs its own utility AI (`AntBrain`) to pick a role within that stance.

```
1. The game captures a fog-of-war snapshot      WorldSnapshot.Capture
2. Each side's controller decides               ITeamController.Decide   (every 0.5 s)
3. The game applies the stance and build queue  Simulation.SetStance / RequestBuild
4. Each ant scores its allowed roles            AntBrain.Decide          (every 0.5 s, staggered by id)
5. Each ant executes its role                   *Behavior.Update         (every tick)
6. Ants pathfind on the grid                    Pathfinder               (A* / cached cost maps / O(1) air)
```

### What a controller can see

`WorldSnapshot` is a read-only view of what the team knows at the start of the tick:
- Own nest HP, food bank, build queue, population, deliveries, kills, and all own ants (`MyAnts`).
- Fog-of-war knowledge (`EnemyAnts` seen or remembered, `Food` piles found, `EnemyNestKnown`, last-seen `EnemyNestHp`, `ExploredFraction`).
- The colony's `Board` (`Blackboard`), which precomputes army values, threats at home, push tracking, raid losses, and staging points strictly from colony knowledge.

The enemy's food bank, build queue, and unseen ants are never exposed.

### Rules every AI lives with

- **Matches must replay deterministically.** Seed any RNG from `world.Settings.Seed` (and `world.Team`), never from wall-clock time.
- **Respect fog of war.** Read from `WorldSnapshot`, `ColonyKnowledge`, and `Blackboard` — never inspect hidden enemy state directly on `Simulation`.

## Adding a new controller

1. Implement `ITeamController` in `scripts/Sim/Ai/`: provide `Name` and `Decide(WorldSnapshot world)` returning a `TeamOrders` with `Stance`, `StanceReason`, and any `BuildRequest`s.
2. Add it to `ControllerKind` and `Controllers.Create` in `scripts/Sim/Ai/Controllers.cs` so it appears in the Godot Inspector and command-line flags (`red=...`, `blue=...`).
3. A fresh controller instance is created per match, so instance fields are safe for per-match memory.

## Tuning or extending the Commander

- **Building (`scripts/Sim/Ai/Commander/BuildUtility.cs`):** Adjust response curves or stance bonuses in `Choose`. Keep scores roughly in `0..1` so stance bonuses (`+0.3`) stay meaningful.
- **Stances (`scripts/Sim/Ai/Commander/CommanderController.cs` & `StanceWeights.cs`):**
  - `AllowedStances` gates stances that make sense right now.
  - `SituationFactor` scales learned weights based on live blackboard facts (home danger, army danger, staged Breakers, enemy push closeness).
  - `Finish` computes round gain (using a 60 s rolling income baseline, leaving Round 1 unjudged) and updates dynamic-scripting weights.

## Adding a new role

1. Add the enum value in `scripts/Sim/Role.cs`.
2. Create `<Name>Behavior.cs` with `Update(Ant ant, Simulation sim)`. Use `PreviousPosition` / `PreviousCell` when sensing other ants, and check `ColonyKnowledge` / `Blackboard` rather than hidden simulation state.
3. Dispatch it in `Simulation.RunBehavior`.
4. Add it to `AntBrain.Actions`, `StanceBias`, `ActionName`, and `Score` in `scripts/Sim/AntBrain.cs`, and add a readable label in `HudInspector.Describe`.

## Testing

The same seed replays identically, but seeds and maps vary a lot. Test across multiple seeds, both sides (`Red` and `Blue`), and multiple map presets (`Open`, `Caves`, `Contested`).

- **In the editor:** pick controllers on `GameRunner`, press **F5**, click nests/ants to inspect live scores, and press **C** for commander weights or **F** to verify fog of war.
- **Headless:** run `scenes/Main.tscn` with `--headless --path . --fixed-fps 60 --quit-after 12000 res://scenes/Main.tscn -- map=Caves:7 red=Commander blue=Turtle seed=1`.
- **Batch evaluation:** see `scripts/Tools/BatchRunner.cs` and `tools/run_evaluation.py`.
