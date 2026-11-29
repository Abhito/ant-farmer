# Game Design: Nest Assault

Each colony uses food to **build an army** and wins by **destroying the enemy nest**.

Numbers marked *(start)* are first guesses. We'll tune them once matches are running.

## In short

- Destroy the enemy nest to win.
- Delivered food is money, and it buys new ants.
- Dead ants stay dead.
- Seven ant types, each with its own job, cost and counters.
- A **Commander** decides what to build and sets the colony's **stance**. Each **ant** has its own AI and decides what to do within that stance and its type.
- **Fog of war:** a colony starts out knowing only the terrain and its own nest. It has to scout to find food piles, the enemy nest and the enemy army.

## Rules

| | |
|---|---|
| **Win** | Enemy nest HP reaches 0 |
| **Time limit** | 600 s *(start)*. If time runs out, most nest HP left wins, then most army value alive, then most food delivered |
| **Nest** | A 3×3 block of cells, 100 HP *(start)*. Builds one ant at a time; build time depends on the type. Doesn't heal. An ant that hits the nest takes 1 damage back per hit |
| **Food** | Each food delivered adds 1 to the food bank. Workers carry up to 2 per trip; Generalists and Autonomous ants carry 1 |
| **Start** | 10 food and 4 Generalists per side *(start, 3–5)*. The Commander decides when to build specialists |
| **Cap** | 50 ants per side, living plus queued *(start)* |
| **Comeback** | While a colony has fewer than 3 living ants, its nest makes a free Generalist every 20 s *(start)*, so a wiped-out colony can always recover |
| **Death** | Permanent. A carrier's food goes back to its pile |
| **Combat** | Melee range 1.2 cells, ranged 2.5–3 cells, 1 s between attacks. Hits land at once (no projectiles). **Only ranged attacks can hit flyers** |
| **Sight** | Each ant sees 5 to 10 cells around it, depending on its type (Flyers farthest). See [Fog of war](#fog-of-war) |

## Ant types

Full stats are in [ANTS.md](ANTS.md).

| Type | Cost | Job | Strong against | Weak against |
|---|---|---|---|---|
| **Worker** | 1 | Fast gatherer, can't fight | (the economy) | Flyers, anything that fights |
| **Generalist** | 3 | Gathers, guards or fights, depending on the stance. Average at everything | Workers | Soldiers |
| **Soldier** | 6 | Strong, **ranged**, attacks whatever is closest. Can't gather | Breakers, Flyers, Generalists | Being outnumbered |
| **Autonomous** | 3 | A Generalist (same stats) that **ignores the stance** and makes its own choices | Workers | Soldiers, Flyers |
| **Flyer** | 7 | **Flies** over rocks and hills, **ranged**, raids workers. Only ranged attacks can hit it | Workers, Breakers | Soldiers, other Flyers |
| **Breaker** | 10 | Big and slow. Goes for the nest and ignores everything else | The nest | Everything that fights |
| **Bomber** | 3 | Fast and fragile. **Explodes** on its first bite, hitting every enemy ground ant within 2.5 cells, and dies. Only attacks where the blast is worth its cost | Escorted pushes, armies packed around a nest | Flyers, spread-out armies, ranged fire |

The counters are the point. Flyers hit the economy, and only ranged ants (Soldiers and Flyers) can hit them back. Soldiers stop Breakers and Flyers but cost the most of the fighters. Generalists are a cheap crowd. Breakers win the game, but only if someone clears the way. Bombers punish clumping, so neither a packed defence nor a tight escort is safe.

## How the AI is split

Three layers (Millington §6.4.1, multi-tier AI). Every score and formula is recorded in [AI.md](AI.md).

| Layer | Decides | Technique |
|---|---|---|
| **Commander** | What to build, and the colony's stance | Utility for building (§5.7); dynamic scripting for the stance |
| **Blackboard** | What the colony knows and believes, shared by every ant and the Commander | Blackboard architecture (§5.9); sense management (§11.4) |
| **Ant AI** | What this ant does right now | Utility scores over the actions its type allows (§5.7), with the stance as one input |

### Stances

The Commander sets one stance for the whole colony. There are seven:

| Stance | What the colony does |
|---|---|
| **Explore** | Generalists, Workers and Flyers scout unexplored areas. Every match starts here |
| **Expand** | Focus on food. Fighters guard the nest, but still fight enemies they see |
| **Defend** | Fighters guard the nest; Generalists keep gathering until there's a threat |
| **Amass** | Build up a strike group at the forward rally point, at most 40% of the way to the enemy nest. Don't attack yet. Only once the enemy nest is known and we have a Breaker |
| **Raid** | Flyers and spare Soldiers go after enemy workers |
| **Assault** | The strike group, with its Breakers, goes for the enemy nest (fighters escort the Breakers) |
| **Intercept** | Meet an enemy Breaker push in the field before it reaches our nest |

- **Emergency (dual utility):** if enemy attackers at our nest are worth more than our fighters there, the stance is Defend, whatever else is going on.
- **Otherwise the stance is learned (dynamic scripting).** Each stance has a weight. The Commander picks a stance with chances from those weights, and only from stances that make sense right now. For example, Assault needs at least one Breaker and an army worth at least the enemy ants we've seen near their nest. The stance is held for a round (20 s; an Assault lasts until its push is over). Then the Commander scores how it went (army value traded, nest damage, food delivered, discoveries) and adjusts that stance's weight. So against a Turtle that piles up soldiers, small attacks score badly and the Commander drifts toward Amass and Raid.
- A stance is kept for at least 10 s *(start)*, so the colony doesn't flip back and forth (§6.4.2). The emergency override cuts a round short at once, a new enemy push cuts it short after 5 s (so Intercept can be picked), and an Assault ends as soon as its push is over, or at once if we have no Breakers (see [AI.md](AI.md#rounds)).

### What to build

The Commander scores each ant type and builds the best (utility, Millington §5.7; Graham, *Game AI Pro*, 2013). The inputs include missing workers, the enemy's army compared with ours, enemy flyers (we need Soldiers), enemy workers in the open (Flyers pay off), how many Breakers we have, enemy pushes and armies massed at their nest (Bombers pay off), and how low the enemy nest is. The stance adds a bonus: Expand and Explore favour Workers, Defend and Intercept Soldiers, Raid Flyers, and Amass and Assault Breakers. No Breakers are built while our own push is underway. Every fixed count is multiplied by the colony scale (living ants ÷ 50, at least 1), so the same rules work with a higher population cap.

### The blackboard

What the colony **knows**, not the true game state (see [Fog of war](#fog-of-war)): known piles, the enemy nest once found, enemies seen now or remembered, and estimates worked out from them, such as the enemy army's strength, enemy attackers near our nest, and our strike group's strength. Ants read it for colony-wide facts; for what's right around them (enemies in sight, their odds, a Bomber's blast) each ant looks at the ants it can see.

### Fog of war

A colony starts out knowing only the **terrain** (rocks and hills) and **its own nest**. Everything else has to be found (Millington §11.4, sense management; §11.4.4, region sensing).

| | |
|---|---|
| **Sight** | Each ant sees everything within its type's sight (5 to 10 cells). No line-of-sight check |
| **Sharing** | Whatever any of our ants sees goes onto the blackboard at once |
| **Explored cells** | Once seen, a cell stays explored |
| **Food piles** | Known once seen. The amount we know is from the last time we saw it |
| **Enemy nest** | Known once seen. It doesn't move, so it stays known |
| **Enemy ants** | Visible only while one of ours can see them. After that we remember where and when we last saw each one. The memory fades after 30 s *(start)*, or as soon as the spot where it was last seen is well inside the sight of one of our ants or our nest (1.5 cells in from the edge) and it isn't there |
| **Being attacked** | An enemy that hits our ant or nest is seen |
| **Always hidden** | The enemy's food bank and build queue |

**Scouting.** Workers, Generalists, Autonomous ants and Flyers have an **explore** action: head for the nearest unexplored area. Every match starts in the **Explore** stance. After that, Explore is one stance among the others, so the Commander learns when it's worth scouting again, for example to see how big the enemy army has grown.

Both sides play under the same fog, scripted opponents included. They scout with a simple fixed plan.

The debug view can draw what one colony knows: explored areas, known piles, and remembered enemies. This shows the AI learning about the map as the match goes on.

### Ant AI

Each ant scores the actions its type allows and takes the best. Its inputs are its own HP, enemies it can see, what's on the blackboard, distance, and the stance.

| Action | Worker | Generalist | Soldier | Autonomous | Flyer | Breaker | Bomber |
|---|---|---|---|---|---|---|---|
| Explore | ✓ | ✓ | | ✓ | ✓ | | |
| Gather | ✓ | ✓ | | ✓ | | | |
| Flee home | ✓ | ✓ | | ✓ | ✓ | | ✓ |
| Guard the nest | | ✓ | ✓ | ✓ | | | ✓ |
| Fight the closest enemy | | ✓ | ✓ | ✓ | ✓ | | ✓ |
| Join the strike group | | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Raid enemy workers | | | ✓ | | ✓ | | |
| Attack the nest *(escorts Breakers)* | | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Stop enemy push | | ✓ | ✓ | ✓ | ✓ | | ✓ |
| Keep watch | | ✓ | ✓ | ✓ | ✓ | | |

- **Finish the current job:** an ant carrying food delivers it before switching, and a Breaker that has set off for the nest keeps going. Ants keep a choice for at least 2 s unless something much better comes up.
- **Autonomous:** same actions and scoring as a Generalist, but the stance isn't one of its inputs. It also refuses fights it would lose, unless it gets a kill.
- **Breakers** only ever wait with the strike group or attack the nest, and only set off for the nest from the strike group at the rally point. While they push, the other attackers each escort one Breaker.
- **Bombers** only see prey worth their blast: it must destroy at least their own cost in enemy ground ants, each counting its cost times the share of its HP the blast takes. So they don't waste themselves on a lone Worker, Generalist, Soldier or Breaker.
- Every ant keeps a short "why" for its last choice, for the debug view and the video.

Every score, stance multiplier and rule is in [AI.md](AI.md).

## Opponents

The scripted opponents are scripted commanders (`scripts/Sim/Ai/ScriptedController.cs`). They steer their ants only through the stance and use the same ant AI as the Commander, so a match is commander against commander, with the same ants. They never learn, but they use the same emergency rule: when enemies at their nest outmatch their fighters there, they switch to Defend.

Each one builds Workers up to its target, replacing any that die, then repeats its build pattern, one ant at a time. It scouts first (Explore until the enemy nest is found), then holds its base stance. Once it has enough Breakers it stages them at the rally point (Amass) until that many are in the strike group or 20 s have passed, then switches to Assault until that push is over (its Breakers are dead or the nest is broken, or none set off within 20 s), and goes back to its base stance. It builds no Breakers during the Assault, so none follow alone. If no Breaker sets off, it holds its base stance for 20 s before staging again. Turtle's all-out attack after 400 s is the exception: it stays in Assault and keeps sending Breakers as they're built.

| Opponent | Builds | Base stance | Attacks |
|---|---|---|---|
| **Baseline** | Workers to 8, then Soldier, Breaker, ... | Expand | Whenever 3 Breakers are ready |
| **Rush** | Workers to 5, then Breaker, Soldier, Generalist, ... | Expand | Whenever 3 Breakers are ready |
| **Economy** | Workers to 12, then Generalist, Soldier, Breaker, ... | Expand | Whenever 4 Breakers are ready |
| **Turtle** | Workers to 8, then Soldier, Soldier, Breaker, ... | Defend | Whenever 4 Breakers are ready, and with everything from 400 s on |
| **Raider** | Workers to 8, then Flyer, Soldier, Flyer, Breaker, ... | Raid | Whenever 3 Breakers are ready; between pushes it raids enemy workers |

Round robin among an earlier version of them (large arena, seeds 1–2, both sides, 16 matches each): Turtle won 15, Raider 10, Economy 9, Baseline 4, Rush 2.

## Experiments this allows

- The Commander against each scripted opponent.
- Learning on or off (fixed stance weights), and learning carried over from match to match or starting fresh each time (see [AI.md](AI.md#learning-across-matches)).
- Autonomous ants against Generalists: what is central command worth?

## Risks to watch

| Risk | What it looks like | Possible fixes |
|---|---|---|
| **Snowball** | Whoever wins the first fight wins the match | Nest makes a free worker now and then, or fights back |
| **Stalemate** | Matches keep hitting the time limit | Cheaper or tougher Breakers |
| **One type dominates** | Winners build mostly one type | Change costs and stats |
| **Flipping** | Ants or stances switch back and forth | Longer hold times (§6.4.2) |
| **Slow matches** | Every ant thinking makes batch runs too slow | Ants decide every 0.5 s, spread across ticks |

## What this means for maps

The map format doesn't change. Flyers ignore rocks and hills, so walled-in nests and chokepoints protect only against ground ants. Notes are in [MAP_GENERATION.md](MAP_GENERATION.md).

## Build order

Each item leaves a working game. Earlier work: combat, building ants, a first rule-based Strategist, per-type visuals. **All eight are done**. [EVALUATION.md](EVALUATION.md) has a quick check of the current version; its full batch results come from an earlier version and will be redone.

1. **New types and combat:** Generalist, Autonomous and Flyer types; new stats; ranged attacks; flying movement; only ranged attacks hit flyers.
2. **Fog of war and the blackboard:** sight, explored cells, known piles and nest, remembered enemies. Start with 4 Generalists.
3. **Ant AI:** per-type utility brains, including explore, replace per-ant orders.
4. **Commander:** stances with dynamic scripting, emergency Defend, utility build for every type.
5. **Scripted Commanders:** the opponents above, using stances and simple scouting.
6. **Visuals:** shapes for the new types, the stance in the HUD, each ant's "why", the fog overlay.
7. **Testing and tuning** against each opponent.
8. **Batch runs** and results.

## Open decisions

1. Is the time-limit tiebreak order right?
2. Should the enemy's food bank and build queue stay hidden?

Decided: the nest doesn't heal, and attackers take 1 damage back per hit. Start with 10 food and 4 Generalists. Fog of war: terrain known from the start, sightings shared instantly, scripted opponents under the same fog. Types are fixed when built. An ant finishes its current job before switching. Costs: Worker 1; Generalist, Autonomous and Bomber 3; Soldier 6; Flyer 7; Breaker 10. Flyers can hit the nest, but their AI scores it highly only during an Assault.
