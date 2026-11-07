# Ants

Every ant type, its stats and its special traits. All numbers are first guesses, to be tuned from match data. They live in `scripts/Sim/MatchSettings.cs`. Change them there and update this page.

## At a glance

| | Worker | Soldier | Breaker |
|---|---|---|---|
| **Job** | Gathers food | Fights ants | Breaks the enemy nest |
| **Cost** | 3 food | 5 food | 8 food |
| **Build time** | 2 s | 3 s | 5 s |
| **HP** | 2 | 4 | 5 |
| **Damage to ants** | – | 1 | – |
| **Damage to the nest** | – | 0.5 | 3 |
| **Speed** | 5 cells/s | 4.5 cells/s | 3.5 cells/s |
| **Orders it follows** | Gather, Rally | Guard, Hunt, Attack nest, Rally | Attack nest, Rally |
| **Starts with** | 3 per side | 1 per side | 0 |
| **Looks like** | Small ant | White ring | Big ant, orange square |

## Worker

The economy. Workers bring food home, and food buys every other ant.

- Carries **one food at a time**, and moves at 70% speed while carrying it (3.5 cells/s).
- **Never fights**, so it's an easy target for enemy soldiers.
- If it dies while carrying food, the food goes back to its pile.
- **Gather:** goes to the ordered pile, or the nearest one with food. It waits at an ordered pile while it regrows.

## Soldier

The fighter. Kills enemy ants, and can chip at the nest in a pinch.

- Can attack **any** enemy ant within range.
- **Guard:** stays inside its guard area, 12-16 cells around its own nest (rolled per match). It chases enemies that come in, then goes back to its post.
- **Hunt:** chases one enemy ant anywhere on the map, or the nearest one.
- **Attack nest:** deals 0.5 per hit and takes 1 damage back each time, so it's a poor nest-breaker.

## Breaker

The siege ant. The main way to destroy a nest.

- Deals **3 damage per hit to the nest**, and **can't attack ants** at all.
- Takes **1 damage back per nest hit**, so a breaker gets at most 5 hits (15 nest damage) before it dies. A 100 HP nest needs about 7 breakers that make it through.
- Slow, so soldiers can catch it.
- **New breakers wait at home** (Rally) until the AI sends them. Sending them in a group keeps them from dying one at a time.

## Rules for every ant

| Rule | Value |
|---|---|
| Attack range | 1.2 cells |
| Time between attacks | 1 s (± 0.15 s at random) |
| Damage back when hitting a nest | 1 per hit |
| Healing | None |
| Death | Permanent. Dead ants leave an X where they fell |
| Climbing | One level up takes twice as long; going down is free |
| Type | Set when built, never changes |
| Orders | Apply at once, anywhere. Orders the type doesn't follow are ignored |
| **Rally** | Every type can rally: walk to a spot (default: own nest) and wait. Rallying ants don't fight |

## The nest

| | |
|---|---|
| HP | 100 |
| Healing | None |
| Building | One ant at a time from a queue. The food is paid when an ant is queued, and queued ants can't be cancelled |
| New ants | Appear on the nest, taking turns across its cells |
| Food at the start | 10 |
| Population cap | 20 per side (living ants + queued ants) |

## Planned

- **Runner** (optional): cheap and fast, hunts workers, weak against soldiers. See [GAME_DESIGN.md](GAME_DESIGN.md).
