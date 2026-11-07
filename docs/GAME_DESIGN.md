# Game Design: Nest Assault

A planned new goal for the game. Instead of racing to collect food, each colony uses food to **build an army** and wins by **destroying the enemy nest**.

Numbers marked *(start)* are first guesses. We'll tune them once matches are running.

## In short

- Destroy the enemy nest to win.
- Delivered food is money, and it buys new ants.
- Dead ants stay dead.
- There are several ant types with different costs and jobs.
- The AI decides **what to build** and **what each ant does**.

The map, pathfinding and ant movement stay the same.

## Rules

| | |
|---|---|
| **Win** | Enemy nest HP reaches 0 |
| **Time limit** | 300 s *(start)*. If time runs out, most nest HP left wins, then most army value alive, then most food delivered |
| **Nest** | 100 HP *(start)*. Builds one ant at a time; build time depends on the type (see [ANTS.md](ANTS.md)). Doesn't heal. An ant that hits the nest takes 1 damage back per hit |
| **Food** | Gathered as now. Each delivery adds 1 to the food bank |
| **Start** | 10 food, 3 workers and 1 soldier per side *(start)* |
| **Cap** | 20 living ants per side *(start)* |
| **Death** | Permanent. A carrier's food goes back to its pile |
| **Combat** | Ants have HP and deal damage. 1 s between attacks, range 1.2 cells *(start)*. Soldiers can attack any enemy ant |

## Ant types

An ant's type is set when it spawns and never changes. The AI can change an ant's target anywhere, with no trip home, as long as the new order suits the ant's type (still to be tested).

| Type | Cost | HP | Job | Strong against | Weak against |
|---|---|---|---|---|---|
| **Worker** | 3 | 2 | Gathers food, can't fight | nothing | everything |
| **Soldier** | 5 | 4 | Fights ants (1 damage), can chip the nest (0.5 damage) | breakers, runners | groups |
| **Breaker** | 8 | 5 | Damages the nest (3 damage), slow | the nest | soldiers |
| **Runner** *(optional)* | 3 | 2 | Fast, hunts workers | workers | soldiers |

All costs and stats are *(start)* values. The counters matter: without them, the best plan would be to build only one type, and the AI wouldn't have real choices.

## What the AI decides

Every 0.5 s, the AI makes two kinds of choices.

**1. What to build.** Examples:
- Short on food → build a worker.
- Losing ants near home → build soldiers.
- The enemy has few soldiers → save up for breakers.

**2. What each ant does.** The orders each type accepts:

| Order | Worker | Soldier | Breaker | Runner |
|---|---|---|---|---|
| Gather from a pile | ✓ | | | |
| Guard a spot | | ✓ | | |
| Hunt an enemy | | ✓ | | ✓ |
| Escort a friend | | ✓ | | |
| Wait at a rally point | ✓ | ✓ | ✓ | ✓ |
| Attack the nest | | ✓ | ✓ | |
| Retreat home | ✓ | ✓ | ✓ | ✓ |

Attack timing is a big new decision. With no respawns, breakers that arrive one at a time just die one at a time. Gathering a group first and attacking together works much better.

**What the AI can see:** every ant on the map (type, HP, position), all food piles, both nests' HP, and its own food bank. It **can't** see the enemy's food bank or build queue, so it has to guess what's coming.

**In code,** `Decide()` returns two lists, ant orders and build requests:

```csharp
public class TeamOrders
{
    public List<AntCommand> Commands = new();   // orders for ants (as now)
    public List<BuildRequest> Builds = new();   // ant types to build
}
```

## Opponents

These scripted opponents replace Baseline and Fixed Mix. They all share one script (`ScriptedController.cs`) with different settings. Each one builds workers up to its target, replacing any that die, then repeats its build pattern:

| Opponent | Workers | Then builds | Attacks when | Soldiers |
|---|---|---|---|---|
| **Baseline** | 6 | soldier, breaker, ... | 3 breakers are ready | Always guard |
| **Rush** | 3 | breaker, soldier, ... | 2 breakers are ready | Hunt during attacks |
| **Economy** | 10 | soldier, breaker, ... | 6 breakers are ready | Always guard |
| **Turtle** | 6 | soldier, soldier, breaker, ... | After 200 s, with everything | Hunt once the attack starts |

Each one punishes a different mistake, so a good Strategist has to adapt.

## Risks to watch

We'll measure these in the first matches and decide on fixes after seeing the data.

| Risk | What it looks like | Possible fixes |
|---|---|---|
| **Snowball** | Whoever wins the first fight wins the match | Nest makes a free worker now and then, or fights back |
| **Rush wins** | Early all-in attacks beat everything | More nest HP, nest fights back |
| **Stalemate** | Matches keep hitting the time limit | Stronger or cheaper breakers |
| **One type dominates** | Winners build only one type | Change costs and stats |

## What this means for maps

The map format doesn't change. Nests are now targets, though, so the distance between nests, narrow entrances and nest exposure all matter more. These are noted in [MAP_GENERATION.md](MAP_GENERATION.md).

## Build order

Each step leaves a working game.

1. **Combat:** worker, soldier and breaker types, HP and damage, no respawns, nest HP and recoil, new win check. Each side starts with a fixed army. Food is counted but not spent yet.
2. **Building ants:** food bank, build queue, new AI interface, rally.
3. **More orders:** escort, retreat, and the optional runner.
4. **Scripted opponents.**
5. **Strategist:** build rules, updated guard and raid rules, attack timing.
6. **Visuals:** shapes per type, HP bars, nest HP and food in the HUD.
7. **Batch runs:** check the risks above and tune numbers.

## Open decisions

1. Keep the Runner, or stay with three types?
2. Is the time-limit tiebreak order right?
3. Should the enemy's food bank and build queue stay hidden?

Decided: the nest doesn't heal, and attackers take 1 damage back per hit. Start with 10 food, 3 workers and 1 soldier. The *(start)* stats are the first pass. Soldiers and breakers can both hit the nest, and soldiers can attack any ant. Types are fixed, and targets can change anywhere. Each type has its own build time. Queued ants can't be cancelled. Full stats are in [ANTS.md](ANTS.md).
