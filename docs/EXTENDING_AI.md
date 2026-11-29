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
- The colony's `Board` (`Blackboard`), which precomputes army values, threats at home, push tracking, the colony scale, and staging points strictly from colony knowledge.

The enemy's food bank, build queue, and unseen ants are never exposed.

### Rules every AI lives with

- **Matches must replay deterministically.** Seed any RNG from `world.Settings.Seed` (and `world.Team`), never from wall-clock time.
- **Respect fog of war.** Read from `WorldSnapshot`, `ColonyKnowledge`, and `Blackboard` — never inspect hidden enemy state directly on `Simulation`.

## Adding a new controller

1. Implement `ITeamController` in `scripts/Sim/Ai/`: provide `Name` and `Decide(WorldSnapshot world)` returning a `TeamOrders` with `Stance`, `StanceReason`, and any `BuildRequest`s. Optionally implement `MatchOver(WorldSnapshot world)` (it has an empty default), called once when the match ends (the Commander scores its last round there).
2. Add it to `ControllerKind` and `Controllers.Create` in `scripts/Sim/Ai/Controllers.cs` so it appears in the Godot Inspector and command-line flags (`red=...`, `blue=...`).
3. A fresh controller instance is created per match, so instance fields are safe for per-match memory. Anything meant to carry over between matches has to be passed in, as `CommanderController.Weights` is (see [AI.md](AI.md#learning-across-matches)).

## Tuning or extending the Commander

- **Building (`scripts/Sim/Ai/Commander/BuildUtility.cs`):** Adjust response curves or stance bonuses in `Choose`. Keep scores roughly in `0..1` so stance bonuses (`+0.3`) stay meaningful. Multiply any fixed count by `Blackboard.ColonyScale`, as the existing ones are, so the rule still holds with a higher population cap.
- **Stances (`scripts/Sim/Ai/Commander/CommanderController.cs` & `StanceWeights.cs`):**
  - `AllowedStances` gates stances that make sense right now.
  - `SituationFactor` scales learned weights based on live blackboard facts (home danger, army danger, staged Breakers, enemy push closeness).
  - `Finish` computes round gain (using a 60 s rolling income baseline, leaving Round 1 unjudged, with the stance-specific adjustments `NestTakenInDefence`, `RaidWorkerKillValue`, `ExpandDeliveryCredit` and `AmassShare`) and updates dynamic-scripting weights.
  - The emergency test is `Blackboard.Emergency`, shared with the scripted opponents.

## Adding a new role

1. Add the enum value in `scripts/Sim/Role.cs`.
2. Create `<Name>Behavior.cs` with `Update(Ant ant, Simulation sim)`. Use `PreviousPosition` / `PreviousCell` when sensing other ants, and check `ColonyKnowledge` / `Blackboard` rather than hidden simulation state.
3. Dispatch it in `Simulation.RunBehavior`.
4. Add it to `AntBrain.Actions`, `StanceBias`, `ActionName`, and `Score` in `scripts/Sim/AntBrain.cs`, and add a readable label in `HudInspector.Describe`.

## Adding a new stance

1. Add the enum value in `scripts/Sim/Stance.cs`. `StanceWeights` sizes itself from the enum, so the new stance starts at weight 100.
2. Give it a row in `AntBrain.StanceBias`, and a favoured type in `BuildUtility.Choose`.
3. Say when it's allowed in `CommanderController.AllowedStances`, and add a `SituationFactor` or a special round end in `RoundOver` if it needs one.
4. Add a short meaning in `HudTopBar.StanceMeaning`.

## Adding a new ant type

1. Add the enum value in `scripts/Sim/AntType.cs` and its `DefaultOrder`, its stats in `MatchSettings` (and `MatchSettings.Stats`).
2. List its actions in `AntBrain.Actions`, and give it a build score in `BuildUtility.Choose`.
3. Give it a shape in `View/AntShapes.cs`, a legend row in `HudPanels.cs`, a blurb in `HudInspector.TypeBlurb`, and a starting-count property on `GameRunner`.

## Testing

The same seed replays identically (as long as no learned weights are carried in from an earlier match), but seeds and maps vary a lot. Test across multiple seeds, both sides (`Red` and `Blue`), and multiple map presets (`Open`, `Caves`, `Highlands`, `Contested`).

- **In the editor:** pick controllers on `GameRunner`, press **F5**, click an ant to inspect its live scores or a nest to see the commander's stance chances, learned weights, recent rounds and build scores, and press **F** to verify fog of war.
- **Headless:** run `scenes/Main.tscn` with `--headless --path . --fixed-fps 60 --quit-after 12000 res://scenes/Main.tscn -- map=Caves:7 red=Commander blue=Turtle seed=1 sim_speed=3` (12,000 frames at 3x speed covers a full 600 s match).
- **Batch evaluation:** see `scripts/Tools/BatchRunner.cs` and `tools/run_evaluation.py` (matches play on the Open 7, Caves 7 and Contested 7 maps).
- **Learning across matches:** `scenes/LearningSeries.tscn` (`scripts/Tools/LearningSeries.cs`) plays a series against one opponent with the Commander's weights carried over (or fresh, with `carry=off`) and writes a CSV; see the [README](../README.md#run-a-learning-series).
