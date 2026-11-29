# How the AI decides

This page records every score and rule the AI uses, so results can be explained and the numbers tuned. All numbers are *(start)* values. The code is in `scripts/Sim/AntBrain.cs`, `scripts/Sim/Blackboard.cs` and `scripts/Sim/Ai/Commander/`.

## The layers

| Layer | Decides | Technique | Code |
|---|---|---|---|
| **Commander** | What to build, and the colony's stance | Utility for building; dynamic scripting for the stance | `Ai/Commander/` |
| **Blackboard** | Facts everyone reads | Blackboard architecture | `Blackboard.cs` |
| **Ant AI** | What each ant does right now | Utility | `AntBrain.cs` |

The commander never orders a single ant. It sets the stance, and each ant weighs the stance in its own choice. This is a multi-tier AI (Millington §6.4.1).

Everything the AI knows goes through **fog of war**: a colony only knows what its ants have seen (Millington §11.4). See [GAME_DESIGN.md](GAME_DESIGN.md#fog-of-war).

## What "utility" means here

Utility AI gives every option a score and picks the highest one (Millington §5.7). Each score is built from game inputs passed through simple **response curves** that turn an input into "how much does this make the option worth doing" (Graham, "An Introduction to Utility Theory", *Game AI Pro*, 2013):

- **Linear:** goes up evenly. Example: guarding grows with the number of attackers at our nest.
- **Square root:** rises fast, then levels off, so the first bit matters most. Example: missing the first workers matters more than missing the last one.
- **Logistic (S-curve):** flat near the ends, steep in the middle. Used to turn a round's gain into a fitness between 0 and 1.

**Dual utility** (Graham p. 121, after Kevin Dill) puts options in ranks. Only the highest rank that has a valid option is scored at all. Here, an emergency at our nest is the top rank: the colony defends and builds a defender (a Soldier, or a Bomber against a crowd on foot), and nothing else is considered.

## The blackboard

Worked out once per tick from what the colony knows (Millington §5.9). Army sizes are measured in **food**: what the ants cost.

| Fact | Meaning |
|---|---|
| Threats at home | Enemy ants (not workers) we can see inside our guard area, by count and by value |
| Our fighters at home | Value of our ants that can fight and happen to be inside our guard area, whatever they're doing. There's no defender type: guarding is an action each ant's own AI can choose |
| Emergency | There are threats at home and they're worth more than our fighters at home. One shared test, used by the Commander and the scripted opponents alike |
| Enemy at their nest | Value of enemy ants (not workers) we see or remember near their nest |
| Recent enemy army, recent enemy at their nest | The largest of those two values in the last 60 s. The colony forgets single ants after 30 s (sooner if it looks where one was last seen and it's gone), but remembers how big the enemy's forces were for longer |
| Colony scale | max(1, our living ants ÷ 50). Every fixed count below (Workers wanted, Breakers wanted, "3 enemy Flyers", "3 attackers at our nest", ...) is multiplied by it, so the AI was tuned for 50-ant colonies but still makes sense with a much higher population cap. At 50 ants or fewer it's exactly 1 |
| Danger | Recent enemy army ÷ our army (every ant but Workers). Above 1, they look stronger than us. **Danger level** turns it into 0 to 1: 0 when we're at least as strong, 1 when they're twice as strong or more |
| Home danger | Enemy ants (not workers) seen in the last 10 s inside our guard area or up to 8 cells outside it (and not at their own base), divided by our army (0 to 1) |
| Our push / Enemy push | Our pushing Breakers (and their center), and enemy Breakers seen outside their own base in the last 10 s (center, escorted value, and closeness 0–1 to our nest) |
| Forward rally / Watch point | Walkable points on the straight line between the nests, each 8 cells outside the enemy's guard area but no farther from home than a share of the way: 40% for the rally point (where Amass and Assault stage the strike group; in other stances the rally point is our nest) and 50% for the single lookout, which stands farther out to see pushes early. Our nest if the nests are too close. Placed once, when the enemy nest is found |
| Since the enemy nest was seen | Seconds since any of our ants last had the enemy nest in sight |
| Re-scout needed | The enemy nest is known but hasn't been seen for over 60 s, so what we know about their army is out of date |
| Re-scouts | Up to 2 places for ants to go and look at the enemy nest again. An explorer claims a free place and keeps it while it goes on exploring and a re-scout is still needed; claims count at once, so two ants can't take the last place. Only ants holding a place head for the enemy nest; other explorers keep exploring |
| Known food | Piles we've found, with food or regrowing |
| Enemy nest known | Whether we've seen it |
| Enemy gatherers | Enemy workers and food carriers we see or remember: raid targets |
| Enemy army, my army | Value of known enemy ants (not workers), and of ours |
| Enemy flyers, anti-air | Known enemy Flyers; ants that can hit flyers (Soldiers and Flyers) on each side |
| Strike group | Value of our ants waiting at the rally point, and how many are Breakers |
| Workers | Our Workers. Generalists don't count toward the economy, since they may be busy guarding or fighting |

## Ant AI

Each ant rethinks every 0.5 s, spread across ticks so they don't all think at once. It scores every action its type allows, multiplies each score by the stance, and takes the best.

### What each type can do

| Action | Worker | Generalist | Soldier | Autonomous | Flyer | Breaker | Bomber |
|---|---|---|---|---|---|---|---|
| Explore | ✓ | ✓ | | ✓ | ✓ | | |
| Gather | ✓ | ✓ | | ✓ | | | |
| Flee home | ✓ | ✓ | | ✓ | ✓ | | ✓ |
| Guard the nest | | ✓ | ✓ | ✓ | | | ✓ |
| Fight | | ✓ | ✓ | ✓ | ✓ | | ✓ |
| Join the group | | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Raid | | | ✓ | | ✓ | | |
| Attack the nest | | ✓ | ✓ | ✓ | ✓ | ✓ | ✓ |
| Stop push | | ✓ | ✓ | ✓ | ✓ | | ✓ |
| Keep watch | | ✓ | ✓ | ✓ | ✓ | | |

A Bomber only sees prey where its blast would destroy at least its own cost (3) in visible enemy ground ants: each one counts its cost × min(1, 2 ÷ its current HP). Then Fight scores 0.9 (see [ANTS.md](ANTS.md#bomber)).

### Scores before the stance

**Odds** is our fighting strength within 6 cells (8 for Flyers) as a share of all fighting strength there, counting only enemies that could hurt this ant. Our side only counts ants that can hit the enemies present: against Flyers, only our ranged ants count. Without that, Generalists counted their own melee strength against Flyers they couldn't touch, and stood and died instead of running. Fighting strength is damage × current HP, except a Bomber, which counts as its damage only (2), since it only ever lands one hit. Odds are 1 when no enemy is near.

| Action | Score | Curve |
|---|---|---|
| Explore | 0.5 × √(share of the map unexplored), +0.35 while the enemy nest is unknown, +0.3 while we know no food. **Plus a re-scout score** of 1.0 (1.1 for Flyers) while a re-scout is needed and this ant holds one of the 2 re-scout places or one is free. The re-scout part isn't scaled by the stance, so it happens in any stance | square root |
| Gather | 0.6 × (0.4 + 0.6 × odds), if we know any food | linear |
| Flee home | (1 − odds) × (0.6 + 0.6 × share of HP lost). Halved for ground fighters, except Autonomous ants | linear |
| Guard | 0.3 for ants that can't gather (Soldiers, Bombers), 0.15 for ants that can gather + 0.6 × (enemy attackers at our nest ÷ 3, at most 1) + 0.3 × danger level. The lower start means Generalists keep gathering, even in Defend, until there's an attacker at the nest or the enemy looks stronger | linear |
| Fight | 0.9 for Soldiers and Bombers, 0.7 for others, if an enemy it can hit is in sight (scaled by odds for Flyers). Autonomous ants: 0.1 if odds are under 0.45, unless one hit would kill the enemy | step |
| Join the group | 0.5 for Breakers, 0.4 for others | constant |
| Raid | 0.5 if we know enemy gatherers, 0.25 if we only know food and the enemy nest (scaled by odds for Flyers) | step |
| Attack the nest | 0.35 for Breakers in the strike group at the rally point (0 elsewhere, so a Breaker never sets off alone), 0.55 for others while our Breakers are pushing (each escorting one Breaker to the nest and staying there), 0.3 otherwise, once the enemy nest is known | step |
| Stop push | 0.35 × (0.5 + 0.5 × closeness) × (1 + 1.5 × proximity), while an enemy Breaker push is seen outside their base | linear |
| Keep watch | 0.48 for Flyers, 0.45 for ground fighters when we have no Flyers, scaled by odds (not scaled by stance; one lookout only, yielding to Raid, Fight, Assault and active Defend) | linear |

### Stance multipliers

Not listed means ×1. Autonomous ants ignore the stance.

| Stance | Boosts | Damps |
|---|---|---|
| Explore | Explore ×2 | Guard ×0.8, Stop push ×0.6, Join ×0.5, Raid ×0.5, Attack ×0.2 |
| Expand | Gather ×1.5 | Explore ×0.8, Raid ×0.6, Join ×0.5, Attack ×0.2 |
| Defend | Guard ×2, Fight ×1.2, Stop push ×1.2 | Explore ×0.3, Join ×0.3, Raid ×0.3, Attack ×0.1 |
| Amass | Join ×2 | Guard ×0.8, Explore ×0.5, Raid ×0.5, Attack ×0.2 |
| Raid | Raid ×2 | Guard ×0.8, Explore ×0.6, Stop push ×0.6, Join ×0.5, Attack ×0.3 |
| Assault | Attack ×2, Fight ×1.2 | Gather ×0.8, Guard ×0.6, Join ×0.6, Raid ×0.6, Explore ×0.4, Stop push ×0.3 |
| Intercept | Stop push ×2.5, Fight ×1.2 | Guard ×0.8, Gather ×0.6, Explore ×0.3, Join ×0.3, Raid ×0.3, Attack ×0.1 |

### Rules around the choice

- **Finish the current job:** an ant carrying food delivers it first. A Breaker that has set off for the nest keeps going.
- **Hysteresis** (Millington §6.4.2): a new action must beat the current one by 0.05, or by 0.5 within 2 s of the last change. Fleeing only ever needs 0.05, since running away can't wait out the hold.
- **Idle:** if every score is below 0.05, the ant waits at home.
- **Food:** gatherers only go to piles they know. If every known pile is empty, they wait at the one that regrows soonest.

**Example.** A Generalist under Expand, at full health, no enemies near, food known, enemy nest known, most of the map explored (say 10% left):

| Action | Before the stance | × Expand | Score |
|---|---|---|---|
| Explore | 0.5 × √0.1 = 0.16 | ×0.8 | 0.13 |
| Gather | 0.6 × (0.4 + 0.6 × 1) = 0.60 | ×1.5 | **0.90** |
| Guard | 0.15 | ×1 | 0.15 |
| Join | 0.40 | ×0.5 | 0.20 |
| Attack | 0.30 | ×0.2 | 0.06 |

It gathers. Under Amass, Join becomes 0.80 and Gather 0.60, so it walks to the rally point instead.

## Commander: the stance

### Emergency first

If enemy attackers at our nest are worth more than our fighters near the nest, the stance is **Defend**, whatever else is going on. This is the top rank of a dual-utility choice. A round cut short this way is still scored if it lasted at least 5 s.

### Rounds

Otherwise, the commander works in **rounds**. A round is the stretch of play during which one stance is held: the commander picks a stance, holds it, then scores how it went. Both colonies keep playing in real time throughout; a round isn't a game turn.

| Stance | Round length |
|---|---|
| Explore | 20 s, or earlier once Explore stops being allowed (see below) |
| Assault | Once its Breakers set off, until the push is over (every Breaker that set off has died, or the nest breaks), with no time limit: when a 45 s limit cut pushes off mid-walk, the escorts left and the Breakers reached the nest alone. If the Breakers never set off, 45 s. Also over at once if we have no Breakers |
| Intercept | 20 s, or earlier once the enemy push is no longer seen |
| Everything else | 20 s |

No round ends before 10 s, with four exceptions: the emergency override (above) ends a round at once, an Assault ends as soon as its push is over or at once if we have no Breakers, and when an enemy push that wasn't known at the start of the round shows up, the round ends once it has lasted 5 s and the commander picks again, so Intercept gets its chance. That re-pick doesn't happen during Intercept rounds (already meeting the push) or Assault rounds (our Breakers keep walking whatever we do). Every match starts with an Explore round, which is not judged so Explore doesn't start with an inflated weight. The round still running when the match ends (often the Assault that won it) is scored too, if it lasted at least 5 s. Time spent in an emergency isn't part of any round (the stance was forced, not picked), so it isn't scored.

### Which stances are allowed

The commander only picks from stances that make sense right now:

| Stance | Allowed when |
|---|---|
| Defend | Always |
| Explore | The enemy nest is unknown, or no food is known, or less than 70% of the map is explored, or a re-scout is needed. Without this limit, Explore kept the highest weight all match (early discoveries scored well) and the colony kept returning to it long after there was little left to find |
| Expand | We know some food |
| Amass | The enemy nest is known and we have at least one Breaker. Amass stages an Assault, which needs Breakers; without this, the commander often picked it in the first minute and sent its starting Generalists to stand in the middle of the map |
| Raid | The enemy nest is known, or we know enemy gatherers |
| Assault | The enemy nest is known **and was seen in the last 60 s** (no attacking blind), we have at least one Breaker, and our army (every ant but Workers) is worth at least as much as the most enemy ants seen near their nest in the last 60 s |
| Intercept | Enemy Breakers have been seen outside their own guard area in the last 10 s |

### Picking (dynamic scripting with a situation factor)

Each stance has a **weight**, starting at 100. The commander draws one of the allowed stances at random, with chances in proportion to **weight × situation factor** (roulette wheel). The weights are what it learns (Spronck et al., "Adaptive game AI with dynamic scripting", *Machine Learning* 63, 2006). The situation factor reacts to home danger h, danger level d, staged Breakers, and enemy push closeness c:

| Stance | Situation factor |
|---|---|
| Defend | 1 + 2h |
| Expand, Raid | 1 ÷ (1 + 2d) |
| Assault | 2.5 with ≥ 2 Breakers at the rally point, 1.5 with 1, else 1 (Breaker counts × colony scale) |
| Intercept | 3 + 3c |
| Others | 1 |

### Scoring a round

At the end of a round the commander adds up its **gain**, in food:

> gain = enemy value killed − our value lost
> \+ 2 × enemy nest damage dealt − 2 × our nest damage taken (0.5 × in Defend and Intercept rounds)
> \+ 0.5 × (food delivered − usual income)
> \+ (Raid rounds only) 2 more per enemy Worker killed, so each counts 3 instead of its cost of 1
> \+ (Expand rounds only) 0.2 × food delivered
> \+ (Explore rounds only) 4 per new pile found + 15 for finding the enemy nest + 5 for seeing the enemy nest again after a re-scout

**Usual income** is what the colony would have delivered anyway: its recent delivery rate over the last 60 s × the round's length. Using a rolling window avoids letting mid/late-game rounds automatically beat the slow opening average. Discoveries only count for Explore rounds, and the forced opening Explore round (round 1) does not update weights.

The three stance-specific adjustments:
- **Defend and Intercept** are picked against an attack already underway, so the nest damage that gets through counts for less. Otherwise a round that stops most of a push still scores badly.
- **Raid:** a Worker killed costs the enemy its income, not just the 1 food it cost.
- **Expand:** a quiet Expand round is measured against our usual income, so it scores about even and would slowly lose weight to rounds with fighting. The small credit for what it delivered keeps it in the mix.

A logistic curve turns the gain into a **fitness** between 0 and 1:

> fitness = 1 / (1 + e^(−gain / 15))

A gain of 0 gives 0.5. A gain of +15 gives 0.73, +30 gives 0.88, and −15 gives 0.27.

### Updating the weights

The **break-even** fitness is 0.5:

- Above it: the weight goes up by 60 × (fitness − 0.5) / 0.5.
- Below it: the weight goes down by 60 × (0.5 − fitness) / 0.5.

Weights stay between 10 and 400. The other stances share the opposite change, so the total stays about the same (Spronck's redistribution); it drifts a little when a share would push a weight past 10 or 400, since that share is clipped rather than passed on.

An Assault is set up by Amass, so **if Amass ran within the last two rounds before an Assault, Amass shares the Assault's fitness too, at half strength**: Amass is rewarded with 0.5 + 0.5 × (fitness − 0.5). Otherwise Amass would rarely get credit for staging the strike group; at half strength, a failed push is mostly the Assault's fault, not the staging's. For example, an Assault with fitness 0.9 gives Amass 0.7, and one with fitness 0.2 gives it 0.35.

**Example.** A Raid round kills an enemy soldier (6 food), loses nothing, and delivers 8 food when the usual income would have been 6. Gain = 6 + 0.5 × (8 − 6) = 7. Fitness = 1 / (1 + e^(−7/15)) = 0.61. Raid's weight goes up by 60 × 0.115 / 0.5 ≈ 14, and the other stances share −14. Had it killed an enemy Worker instead of the soldier, the kill would count 3: gain = 3 + 1 = 4, fitness 0.57.

**Learning off** (for the experiments): the weights stay at 100, so the only thing shaping the draw among the allowed stances is the situation factor.

### Learning across matches

By default each match starts with every weight at 100, so the Commander learns only within the match. The weights can also carry over, since dynamic scripting is meant to learn across games: a `CommanderController` can be given the `Weights` of an earlier match's Commander, and goes on updating the same object.

- **In the game:** the **Keep learning** toolbar toggle (off by default; command-line option `keep_learning`) keeps each side's Commander weights when the match restarts or a new map starts.
- **Learning series:** `scenes/LearningSeries.tscn` (`scripts/Tools/LearningSeries.cs`) plays a series of matches against one opponent, the Commander alternating sides and the maps rotating through the three test maps, and writes each match's result and the weights after it to a CSV, to plot the learning curve. Options after `--`: `opponent=Turtle`, `matches=20`, `carry=off` (fresh weights every match, for comparison), `out=path.csv` (default `res://results/learning_series_<opponent>_<carry|fresh>.csv`). For example, over 20 matches against Turtle the Commander won 11 with learning carried over and 13 starting fresh each time: 20 matches is too few to show a difference either way, so use longer or repeated series to measure it.

## Commander: what to build

One ant in the queue at a time. If the winner costs more than we have, the commander saves up for it. Nothing is built at the population cap (50 by default). **No Breakers are built while our push is underway**: they would follow it alone. Building them resumes once the push is over.

- **Emergency first (dual utility):** if enemy attackers at our nest are worth more than our fighters there, build a Soldier. Build a Bomber instead when at least 3 of those attackers walk (enough for one blast to catch several), they make up at least half of the attack's value, and we have fewer than 2 Bombers, alive or queued (both counts grow with the colony). Bombers are cheap and quick to build, but Soldiers last and can hit flyers, so they still make most of the defence.
- **Otherwise, score every type and build the highest.** Ties go to the cheaper ant. Counts include ants already in the queue.

| Type | Score | Curve |
|---|---|---|
| Worker | 0.8 × √(economy need) | square root |
| Generalist | 0.35 + 0.25 × √(economy need) | square root |
| Soldier | 0.25 + 0.5 × army gap + 0.4 × anti-air gap + 0.2 × danger level | linear |
| Flyer | 0.15 + 0.45 × raid targets × (1 − 0.7 × enemy anti-air) | linear |
| Breaker | 0.3 once the enemy nest is known (0.1 before) + 0.4 × Breakers missing + 0.3 × share of the enemy nest's HP gone − 0.05 per Breaker over 4 | linear |
| Bomber | (0.1 + 0.5 × push level + 0.3 × massed) × (1 − 0.7 × enemy flyers) − 0.08 per Bomber over 3 | linear |

Where (every fixed count is multiplied by the **colony scale**, so with 200 living ants the commander wants 40 Workers and 12 Breakers, and "3 enemy Flyers" becomes 12):
- **economy need** = (10 − our Workers) ÷ 10, between 0 and 1. It used to aim for 6 "gatherers" with Generalists counting half, which left the economy about half the size of a scripted opponent's
- **army gap** = (recent enemy army − our army) ÷ recent enemy army (at least 10), between 0 and 1
- **anti-air gap** = (enemy Flyers − our anti-air) ÷ 3, between 0 and 1
- **raid targets** = known enemy gatherers ÷ 4, at most 1
- **enemy anti-air** = known enemy Soldiers and Flyers ÷ 4, at most 1
- **Breakers missing** = (3 − our Breakers) ÷ 3, between 0 and 1, and 0 until the enemy nest is known. Without it the commander almost never built Breakers, so it could never Assault
- **push level** = 0.5 + 0.5 × push closeness while an enemy push is known, else 0
- **massed** = the most enemy ants (in food) seen near their nest recently ÷ 40, at most 1: what an Assault would walk into
- **enemy flyers** = known enemy Flyers ÷ 4, at most 1 (a blast can't touch them)

**Stance bonus:** +0.3 to the type the stance needs most:

| Stance | Favoured type |
|---|---|
| Explore | Worker |
| Expand | Worker |
| Defend | Soldier |
| Amass | Breaker |
| Raid | Flyer |
| Intercept | Soldier |
| Assault | Breaker |

The **Autonomous variant** builds Autonomous ants wherever it would build Generalists.

**Example.** At the start: 4 Generalists and no Workers, Explore stance, enemy unknown.

| Type | Score |
|---|---|
| Worker | 0.8 × √(10/10) + 0.3 (stance) = **1.10** |
| Generalist | 0.35 + 0.25 × 1 = 0.60 |
| Soldier | 0.25 |
| Flyer | 0.15 |
| Breaker | 0.10 |
| Bomber | 0.10 |

It builds Workers. Explore used to favour Generalists instead (0.90 against 0.80), so the commander spent its starting food on Generalists and only began its economy once the first round ended. By 60 s it had delivered about half as much food as the scripted opponents, which buy all their Workers in the first few seconds. The starting Generalists do the scouting anyway.

## Experiment switches

One part of the ant AI can be switched off, to measure what it's worth. It's in `MatchSettings` and applies to both sides.

| Switch | Default | What it does |
|---|---|---|
| `FlyerAwareOdds` | on | An ant's odds count only our ants that can hit the enemies present (against Flyers, only ranged ones) |

The odds fix stays on because it's a correctness fix.

The Commander also has its own switches: `Learning` (off: the weights stay at 100, so only the situation factor shapes the draw) and the build's `UseAutonomous` (build Autonomous ants instead of Generalists).

## Sources

- Millington, *AI for Games*, 3rd ed. (2019):
  - §5.7 goal-oriented behavior and utility (pp. 405–412)
  - §5.9 blackboard architectures (p. 461)
  - §6.4.1 multi-tier AI (p. 554)
  - §6.4.2 emergent cooperation, with hysteresis on p. 563
  - §11.4 sense management (p. 849), and §11.4.4 region sensing (p. 857)
- Graham, D. (2013). "An Introduction to Utility Theory." In S. Rabin (Ed.), *Game AI Pro*, pp. 113–126. Dual utility on p. 121.
- Spronck, P., Ponsen, M., Sprinkhuizen-Kuyper, I., & Postma, E. (2006). "Adaptive game AI with dynamic scripting." *Machine Learning* 63, 217–248.
