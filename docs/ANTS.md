# Ants

Every ant type: its stats, what it's for, and how it decides what to do. All numbers are first guesses to be tuned from match data. They live in `scripts/Sim/MatchSettings.cs` (stats) and `scripts/Sim/AntBrain.cs` (decisions). If you change them there, update this page.

**Contents**
1. [At a glance](#at-a-glance)
2. [How ants decide](#how-ants-decide)
3. [The ant types](#the-ant-types): [Worker](#worker), [Generalist](#generalist), [Soldier](#soldier), [Autonomous](#autonomous), [Flyer](#flyer), [Breaker](#breaker)
4. [Rules for every ant](#rules-for-every-ant)
5. [The nest](#the-nest)

The Commander's side of the AI (stances, what to build, learning) is in [AI.md](AI.md).

## At a glance

| | Worker | Generalist | Soldier | Autonomous | Flyer | Breaker |
|---|---|---|---|---|---|---|
| **Job** | Gathers | Whatever the stance asks | Fights | Decides for itself | Raids workers | Breaks the nest |
| **Cost** | 3 | 4 | 6 | 7 | 8 | 10 |
| **Build time** | 2 s | 2.5 s | 3 s | 3 s | 4 s | 5 s |
| **HP** | 2 | 3 | 5 | 4 | 3 | 7 |
| **Damage to ants** | – | 0.75 | 1 | 1 | 0.75 | – |
| **Damage to the nest** | – | 0.5 | 0.5 | 0.5 | 1 | 3 |
| **Range** | – | 1.2 (melee) | 3 (ranged) | 2.5 (ranged) | 2.5 (ranged) | 1.2 (melee) |
| **Speed (cells/s)** | 6 | 5 | 4.5 | 5.25 | 5.5 | 3 |
| **Sight (cells)** | 6 | 6 | 6 | 6 | 9 | 6 |
| **Movement** | Ground | Ground | Ground | Ground | **Flies** | Ground |
| **Can hit flyers** | | | ✓ | ✓ | ✓ | |
| **Follows the stance** | ✓ | ✓ | ✓ | **no** | ✓ | ✓ |
| **Can do** | Explore, Gather, Flee | Everything but Raid | Guard, Protect, Fight, Join, Raid, Attack | Same as Generalist | Explore, Flee, Protect, Fight, Raid, Attack | Join, Attack |

## How ants decide

Each ant runs its own small AI (utility-based, Millington §5.7). Every 0.5 s it:

1. **Scores** each action its type allows, from 0 to about 1.
2. **Multiplies** each score by the colony's stance.
3. **Does** the action with the highest result.

No controller orders single ants. The learning Commander and the scripted opponents only set the stance.

### What an ant takes into account

| Input | Meaning |
|---|---|
| **Stance** | The colony-wide focus the Commander sets: Explore, Expand, Defend, Amass, Raid or Assault. It multiplies each score, for example Gather ×1.5 in Expand and Attack ×2 in Assault (full table in [AI.md](AI.md#stance-multipliers)). The Autonomous ant ignores it |
| **Odds** | Our fighting strength within 6 cells as a share of all fighting strength there (damage × HP). Counts only enemies that could hurt this ant, and only our ants that can hit the enemies present: against Flyers, only our ranged ants count. 1 when no enemy is near |
| **Prey in sight** | An enemy this ant can hit, within its sight |
| **What the colony knows** | Known food, whether the enemy nest is found, enemy gatherers seen, enemy attackers at our nest, how much of the map is explored, whether a re-scout is needed |
| **Danger** | How much stronger the enemy army looks than ours, as 0 to 1 (0 when we're at least as strong, 1 when they're twice as strong) |
| **Raid level** | Our gatherers (Workers, Generalists, Autonomous ants) killed away from home in the last 30 s, as 0 to 1 (1 at 2 or more) |
| **Own health** | Share of its HP left |

### The actions and their scores

| Action | What the ant does | Score before the stance |
|---|---|---|
| **Explore** | Heads for the nearest unexplored area, keeping away from other explorers. During a re-scout, heads for the enemy nest | 0.5 × √(share unexplored), +0.35 while the enemy nest is unknown, +0.3 while no food is known. **Re-scout:** +1.0 (1.1 for Flyers), not scaled by the stance, while the enemy nest hasn't been seen for 60 s and fewer than 2 others are exploring |
| **Gather** | Fetches food from the nearest known pile and carries it home | 0.6 × (0.4 + 0.6 × odds), if any food is known |
| **Flee** | Runs home without fighting | (1 − odds) × (0.6 + 0.6 × share of HP lost). Halved for ants that can fight, except Autonomous |
| **Guard** | Stays inside the home area and attacks enemies that come in | 0.3 for Soldiers, 0.15 for ants that can gather + 0.6 × (enemy attackers at our nest ÷ 3, up to 1) + 0.3 × danger |
| **Protect** *(off by default)* | Goes to where our last gatherer was killed away from home, and fights enemies within 8 cells of it | Raid level × 0.8 for ants that can hit flyers (most raiders fly), × 0.5 for others |
| **Fight** | Chases and attacks the nearest enemy it can hit | 0.9 for Soldiers, 0.7 for others, if there's prey in sight |
| **Join group** | Waits at the rally point with the strike group | 0.5 for Breakers, 0.4 for others |
| **Raid** | Hunts enemy workers and carriers, or waits at the food nearest the enemy nest | 0.5 if enemy gatherers are known, 0.25 if only food and the enemy nest are known |
| **Attack nest** | Walks to the enemy nest and hits it | 0.35 for Breakers, 0.3 for others, once the enemy nest is known |

### Rules on top of the scores

- **Protecting the gatherers** *(off by default, see [AI.md](AI.md#experiment-switches))*. When our gatherers are being killed away from home, Protect becomes worth doing. It's multiplied ×1.5 in Expand and Defend, so fighters go and cover the piles. Generalists can't hit flyers, so against flying raiders their odds are low and they run home instead.
- **Re-scouting is a standing job.** When the colony hasn't seen the enemy nest for 60 s, up to 2 ants that can explore drop what they're doing and go look, whatever the stance.
- **Finish the job.** An ant carrying food delivers it before doing anything else. A Breaker that has set off for the nest keeps going.
- **Don't flip.** A new action has to beat the current one by 0.05, or by 0.5 within 2 s of the last change.
- **Idle.** If nothing scores above 0.05, the ant waits at home.

### Reading the per-type tables

Each type below has a table of what it does in each stance. These tables assume a **quiet moment mid-game**:
- no enemy in sight, and danger 0
- food and the enemy nest already found, and recently seen
- about 10% of the map still unexplored
- nobody attacking our nest
- enemy gatherers not yet seen

The bullets under each table explain what changes when that isn't true.

## The ant types

### Worker

**The economy.** Fast, cheap, and it never fights.

- Carries **one food at a time**, at 70% speed while carrying.
- If it dies while carrying food, the food goes back to its pile.
- **Can do:** Explore, Gather, Flee.

**What it does:** it gathers in every stance. Gather scores 0.6, and Explore only about 0.16, or 0.32 when the Explore stance doubles it.

- **At the start**, with no food known and the enemy nest unknown, Explore scores about 1.1, so Workers scout until food turns up.
- **When enemies come near**, its odds fall. Gather drops toward 0.24 and Flee rises toward 0.6, so a Worker caught alone runs home.

### Generalist

**The cheap crowd.** Average at everything, and the ant the stance steers the most. Each side starts with 4.

- Melee only, so it **can't hit flyers**.
- **Can do:** Explore, Gather, Flee, Guard, Protect, Fight, Join group, Attack nest.

| Stance | Top scores | Does |
|---|---|---|
| Explore | Gather 0.60, Explore 0.32, Guard 0.12 | Gathers (little left to find) |
| Expand | Gather 0.90, Guard 0.15 | Gathers |
| Defend | Gather 0.60, Guard 0.30 | Gathers, until there's a threat (see below) |
| Amass | Join 0.80, Gather 0.60 | Joins the strike group |
| Raid | Gather 0.60, Guard 0.12 | Gathers (it can't raid) |
| Assault | Attack 0.60, Gather 0.48 | Attacks the nest |

- **When there's a threat in Defend**, Guard takes over. One enemy attacker at our nest makes it 0.70, and an enemy army twice our size makes it 0.90, against Gather's 0.60.
- **With an enemy in sight**, Fight scores 0.7, or 0.84 in Defend and Assault. That beats everything except Gather in Expand (up to 0.9).
- **When losing badly or hurt**, Flee takes over. Its Flee score is halved, so it's braver than a Worker.
- **Early on**, Explore scores over 1, so the starting Generalists are the first scouts.

### Soldier

**The fighter.** Strong, ranged, and one of the two types that can hit flyers. It can't gather or explore.

- **Range 3:** it stops once the target is in reach instead of walking up to it.
- **Can do:** Guard, Protect, Fight, Join group, Raid, Attack nest.

| Stance | Top scores | Does |
|---|---|---|
| Explore | Guard 0.24, Join 0.20 | Guards |
| Expand | Guard 0.30, Join 0.20 | Guards |
| Defend | Guard 0.60 | Guards |
| Amass | Join 0.80 | Joins the strike group |
| Raid | Raid 0.50 (1.0 once enemy workers are seen) | Raids |
| Assault | Attack 0.60 | Goes for the nest with the strike group |

- **It attacks whatever is closest.** With any enemy in sight, including Flyers, Fight scores 0.9, or 1.08 in Defend and Assault, so it drops what it's doing to shoot.
- **Its Flee score is halved**, so it only runs when the odds are very bad.

### Autonomous

**A better Generalist that makes its own choices.** It **ignores the stance**, so whatever the Commander wants, it acts on what it sees. It's **ranged** (2.5 cells), so unlike a Generalist it **can hit flyers**.

- **Can do:** the same as a Generalist.
- **Why it exists:** to test what central command is worth. Do colonies of Autonomous ants do better or worse than Generalists that follow the stance?

**What it does:** the same thing in every stance. It gathers (0.60), and otherwise prefers joining the group (0.40) to attacking (0.30) or guarding (0.15). It guards once attackers reach the nest or the enemy looks stronger.

- **It's risk-averse.** Fight scores 0.7, but only **0.1 when the odds are under 0.45**, unless one hit would kill the enemy. It doesn't take fights it would lose.
- **Its Flee score isn't halved** like other fighters', so it retreats sooner when hurt.

### Flyer

**The raider.** Fragile and costly, so it isn't a main army.

- **Flies straight** over rocks and hills, with no climbing cost, and sees farther (9 cells).
- **Only ranged attacks can hit it** (Soldiers, Autonomous ants and other Flyers).
- Ranged, so it can hit any enemy ant.
- **Can do:** Explore, Flee, Protect, Fight, Raid, Attack nest. It can't gather or guard.

| Stance | Top scores | Does |
|---|---|---|
| Explore | Explore 0.32 | Scouts, flying over rocks |
| Expand | Raid 0.15, Explore 0.13 | Raids lightly |
| Defend | Raid 0.08 | Raids lightly |
| Amass | Raid 0.13 | Raids lightly |
| Raid | Raid 0.50 (1.0 once enemy workers are seen) | Raids |
| Assault | Attack 0.60 | Hits the nest (1 damage per hit) |

- **It only really goes for the nest in Assault**, where Attack is ×2. In every other stance Attack is damped to 0.03–0.09.
- **With prey in sight**, Fight scores 0.7.
- **Only enemy Soldiers, Autonomous ants and Flyers count against its odds**, since nothing else can hurt it. It ignores melee ants and flies home when outmatched by ranged ones.

### Breaker

**The siege ant.** The main way to destroy a nest. Big and slow.

- Deals **3 damage per hit to the nest**, and **can't attack ants**.
- Takes **1 damage back per nest hit**, so it gets at most 7 hits (21 nest damage). A 100 HP nest needs about 5 Breakers that make it through.
- **Can do:** Join group, Attack nest.

| Stance | Join | Attack | Does |
|---|---|---|---|
| Explore, Expand, Raid | 0.25 | 0.07–0.11 | Waits at the rally point |
| Defend | 0.15 | 0.04 | Waits |
| Amass | 1.00 | 0.07 | Waits with the strike group |
| Assault | 0.30 | **0.70** | Goes for the nest |

- **Once it sets off for the nest, it keeps going**, even if the stance changes. It ignores everything on the way.
- **It never fights or flees.**

## Rules for every ant

| Rule | Value |
|---|---|
| Time between attacks | 1 s (± 0.15 s at random) |
| Ranged attacks | Hit at once, no projectiles, no line-of-sight check |
| Damage back when hitting a nest | 1 per hit |
| Healing | None |
| Death | Permanent. Dead ants leave an X where they fell |
| Climbing | Ground ants: one level up takes twice as long, going down is free. Flyers ignore height |
| Type | Set when built, never changes |
| Decisions | Every 0.5 s, spread across ticks. A choice is kept for at least 2 s unless something much better comes up |
| Sight | Sees everything within its sight radius. The nest sees 8 cells. Whatever any ant sees is shared with its colony at once |

## The nest

| | |
|---|---|
| HP | 100 |
| Healing | None |
| Building | One ant at a time from a queue. The food is paid when an ant is queued, and queued ants can't be cancelled |
| New ants | Appear on the nest, taking turns across its cells |
| Food at the start | 10 |
| Ants at the start | 4 Generalists |
| Population cap | 50 per side (living ants + queued ants) |
| Comeback | While the colony has fewer than 3 living ants, a free Generalist every 20 s |
