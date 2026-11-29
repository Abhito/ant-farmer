# Ants

Every ant type: its stats, what it's for, and how it decides what to do. All numbers are first guesses to be tuned from match data. They live in `scripts/Sim/MatchSettings.cs` (stats) and `scripts/Sim/AntBrain.cs` (decisions). If you change them there, update this page.

**Contents**
1. [At a glance](#at-a-glance)
2. [How ants decide](#how-ants-decide)
3. [The ant types](#the-ant-types): [Worker](#worker), [Generalist](#generalist), [Soldier](#soldier), [Autonomous](#autonomous), [Flyer](#flyer), [Breaker](#breaker), [Bomber](#bomber)
4. [Rules for every ant](#rules-for-every-ant)
5. [The nest](#the-nest)

The Commander's side of the AI (stances, what to build, learning) is in [AI.md](AI.md).

## At a glance

| | Worker | Generalist | Soldier | Autonomous | Flyer | Breaker | Bomber |
|---|---|---|---|---|---|---|---|
| **Job** | Gathers | Whatever the stance asks | Fights | Decides for itself | Raids workers | Breaks the nest | Blows up clumps |
| **Cost** | 1 | 3 | 6 | 3 | 7 | 10 | 3 |
| **Build time** | 1 s | 2 s | 2 s | 2 s | 3 s | 5 s | 1.5 s |
| **HP** | 2 | 4 | 6 | 4 | 3 | 12 | 2 |
| **Damage to ants** | – | 0.75 | 1.5 | 0.75 | 1 | – | 2 to every enemy ground ant within 2.5 cells, once |
| **Damage to the nest** | – | 0.5 | 1 | 0.5 | 0.5 | 2 | 1, once |
| **Range** | – | 1.2 (melee) | 2.5 (ranged) | 1.2 (melee) | 3 (ranged) | 1.2 (melee) | 1.2 (melee) |
| **Speed (cells/s)** | 7 | 5 | 5 | 5 | 6 | 3 | 7 |
| **Food carried at once** | 2 | 1 | – | 1 | – | – | – |
| **Speed carrying food** | 80% | 70% | – | 70% | – | – | – |
| **Sight (cells)** | 5 | 7 | 7 | 7 | 10 | 8 | 6 |
| **Movement** | Ground | Ground | Ground | Ground | **Flies** | Ground | Ground |
| **Can hit flyers** | | | ✓ | | ✓ | | |
| **Follows the stance** | ✓ | ✓ | ✓ | **no** | ✓ | ✓ | ✓ |
| **Can do** | Explore, Gather, Flee | Everything but Raid | Guard, Fight, Join, Raid, Attack, Stop push, Watch | Same as Generalist | Explore, Flee, Fight, Join, Raid, Attack, Stop push, Watch | Join, Attack | Flee, Guard, Fight, Join, Attack, Stop push |

## How ants decide

Each ant runs its own small AI (utility-based, Millington §5.7). Every 0.5 s it:

1. **Scores** each action its type allows, from 0 to about 1.
2. **Multiplies** each score by the colony's stance.
3. **Does** the action with the highest result.

No controller orders single ants. The learning Commander and the scripted opponents only set the stance.

### What an ant takes into account

| Input | Meaning |
|---|---|
| **Stance** | The colony-wide focus the Commander sets: Explore, Expand, Defend, Amass, Raid, Assault or Intercept. It multiplies each score, for example Gather ×1.5 in Expand and Attack ×2 in Assault (full table in [AI.md](AI.md#stance-multipliers)). The Autonomous ant ignores it |
| **Odds** | Our fighting strength within 6 cells (8 for Flyers) as a share of all fighting strength there (damage × current HP; a Bomber counts as its damage only). Counts only enemies that could hurt this ant, and only our ants that can hit the enemies present: against Flyers, only our ranged ants count. 1 when no enemy is near |
| **Prey in sight** | An enemy this ant can hit, within its sight |
| **What the colony knows** | Known food, whether the enemy nest is found, enemy gatherers seen, enemy attackers at our nest, how much of the map is explored, whether a re-scout is needed |
| **Danger** | How much stronger the enemy army looks than ours, as 0 to 1 (0 when we're at least as strong, 1 when they're twice as strong) |
| **Own health** | Share of its HP left |

### The actions and their scores

| Action | What the ant does | Score before the stance |
|---|---|---|
| **Explore** | Heads for the nearest unexplored area, keeping away from other explorers. During a re-scout, the (at most 2) ants holding a re-scout place head for the enemy nest instead | 0.5 × √(share unexplored), +0.35 while the enemy nest is unknown, +0.3 while no food is known. **Re-scout:** +1.0 (1.1 for Flyers), not scaled by the stance, while the enemy nest hasn't been seen for 60 s and this ant holds one of the 2 re-scout places or one is free |
| **Gather** | Fetches food from the nearest known pile and carries it home | 0.6 × (0.4 + 0.6 × odds), if any food is known |
| **Flee** | Runs home without fighting | (1 − odds) × (0.6 + 0.6 × share of HP lost). Halved for ground fighters, except Autonomous |
| **Guard** | Stays inside the home area and attacks enemies that come in | 0.3 for ants that can't gather (Soldiers, Bombers), 0.15 for ants that can gather + 0.6 × (enemy attackers at our nest ÷ 3, up to 1) + 0.3 × danger |
| **Fight** | Chases and attacks the nearest enemy it can hit (Breakers first; Flyers prefer targets that can't shoot back) | 0.9 for Soldiers and Bombers, 0.7 for others, if there's prey in sight (scaled by odds for Flyers) |
| **Join group** | Waits at the rally point with the strike group | 0.5 for Breakers, 0.4 for others |
| **Raid** | Hunts enemy workers and carriers, or waits at the food nearest the enemy nest outside its guard area | 0.5 if enemy gatherers are known, 0.25 if only food and the enemy nest are known (scaled by odds for Flyers) |
| **Attack nest** | Breakers walk straight to the enemy nest and hit it. Other ants each escort one pushing Breaker (the nearest when they start), pacing ahead of it and fighting enemies near it, then help hit the nest. An escort stays with its Breaker, and one that has reached the enemy base stays there even if its Breaker dies, instead of walking back for a new one | 0.35 for Breakers in the strike group at the rally point (0 elsewhere), 0.55 for others while our Breakers are pushing, 0.3 otherwise, once the enemy nest is known |
| **Stop push** | Meets an enemy Breaker push in the field as a group, gathering ahead of them before engaging | 0.35 × (0.5 + 0.5 × closeness) × (1 + 1.5 × proximity), while enemy Breakers are seen outside their base |
| **Keep watch** | One lookout stands at the forward staging point between the nests to spot enemy pushes early | 0.48 for Flyers, 0.45 for ground fighters when we have no Flyers, scaled by odds (not scaled by stance; yields to Raid, Fight, Assault and active Defend) |

### Rules on top of the scores

- **Re-scouting is a standing job.** When the colony hasn't seen the enemy nest for 60 s, up to 2 ants that can explore drop what they're doing and go look, whatever the stance. Each claims one of the 2 places and keeps it while it's exploring; other explorers keep exploring.
- **Finish the job.** An ant carrying food delivers it before doing anything else. A Breaker that has set off for the nest keeps going.
- **Don't flip.** A new action has to beat the current one by 0.05, or by 0.5 within 2 s of the last change. Fleeing only ever needs 0.05.
- **Idle.** If nothing scores above 0.05, the ant waits at home.

### Reading the per-type tables

Each type below has a table of what it does in each stance. These tables assume a **quiet moment mid-game**:
- no enemy in sight, and danger 0
- food and the enemy nest already found, and recently seen
- about 10% of the map still unexplored
- nobody attacking our nest
- enemy gatherers not yet seen
- no Breaker push on either side, and another ant already keeping watch

The Intercept rows are the exception: that stance is only allowed during an enemy push, so they assume one halfway to our nest (closeness 0.5) and the ant not yet near it, which makes Stop push 0.35 × 0.75 × 2.5 = 0.66.

The bullets under each table explain what changes when that isn't true.

## The ant types

### Worker

**The economy.** Fast, cheap, and it never fights.

- Carries **up to two food at a time**, at 80% speed while carrying (Generalists and Autonomous ants carry one, at 70%). It fills up from the same pile if there's a second food left, but doesn't wait for more to grow. Piles near home empty fast, so Workers spread out to farther ones.
- If it dies while carrying food, everything it carries goes back to its pile.
- **Can do:** Explore, Gather, Flee.

**What it does:** it gathers in every stance. Gather scores 0.6, and Explore only about 0.16, or 0.32 when the Explore stance doubles it.

- **At the start**, with no food known and the enemy nest unknown, Explore scores about 1.1, so Workers scout until food turns up.
- **When enemies come near**, its odds fall. Gather drops toward 0.24 and Flee rises toward 0.6, so a Worker caught alone runs home.

### Generalist

**The cheap crowd.** Average at everything, and the ant the stance steers the most. Each side starts with 4.

- Melee only, so it **can't hit flyers**.
- **Can do:** Explore, Gather, Flee, Guard, Fight, Join group, Attack nest, Stop push, Keep watch.

| Stance | Top scores | Does |
|---|---|---|
| Explore | Gather 0.60, Explore 0.32, Join 0.20 | Gathers (little left to find) |
| Expand | Gather 0.90, Join 0.20 | Gathers |
| Defend | Gather 0.60, Guard 0.30 | Gathers, until there's a threat (see below) |
| Amass | Join 0.80, Gather 0.60 | Joins the strike group |
| Raid | Gather 0.60, Join 0.20 | Gathers (it can't raid) |
| Assault | Attack 0.60, Gather 0.48 | Attacks the nest |
| Intercept | Stop push 0.66, Gather 0.36 | Goes to stop the push |

- **When there's a threat in Defend**, Guard takes over. One enemy attacker at our nest makes it 0.70, and an enemy army twice our size makes it 0.90, against Gather's 0.60.
- **With an enemy in sight**, Fight scores 0.7, or 0.84 in Defend, Assault and Intercept. That beats everything except Gather in Expand (up to 0.9), Join in Amass (0.8), Guard in Defend once two attackers reach the nest or the enemy army looks twice as big (0.9–1.1), Stop push close to an enemy push, Attack in Assault while our Breakers are pushing (1.10), and a re-scout (Explore over 1.0).
- **When losing badly or hurt**, Flee takes over. Its Flee score is halved, so it's braver than a Worker.
- **Early on**, Explore scores over 1, so the starting Generalists are the first scouts.

### Soldier

**The fighter.** Strong, ranged, and one of the two types that can hit flyers (alongside Flyers). It can't gather or explore.

- **Range 2.5:** it stops once the target is in reach instead of walking up to it. Flyers reach 3, so they outrange it.
- **Can do:** Guard, Fight, Join group, Raid, Attack nest, Stop push, Keep watch.

| Stance | Top scores | Does |
|---|---|---|
| Explore | Guard 0.24, Join 0.20 | Guards |
| Expand | Guard 0.30, Join 0.20 | Guards |
| Defend | Guard 0.60 | Guards |
| Amass | Join 0.80 | Joins the strike group |
| Raid | Raid 0.50 (1.0 once enemy workers are seen) | Raids |
| Assault | Attack 0.60 | Goes for the nest with the strike group |
| Intercept | Stop push 0.66, Guard 0.24 | Goes to stop the push |

- **It attacks whatever is closest** (Breakers first). With any enemy in sight, including Flyers, Fight scores 0.9, or 1.08 in Defend, Assault and Intercept, so it drops what it's doing to shoot, except while raiding known enemy Workers in Raid (1.0), escorting a push in Assault (Attack 1.10), or close to an enemy push, where Stop push wins. Escorts still fight enemies near their Breaker.
- **It never flees**, even when outnumbered (Flee isn't one of its actions).

### Autonomous

**A Generalist that makes its own choices.** It has **exactly a Generalist's stats** (melee, so it can't hit flyers), but it **ignores the stance**: whatever the Commander wants, it acts on what it sees.

- **Can do:** the same as a Generalist.
- **Why it exists:** to test what central command is worth. Do colonies of Autonomous ants do better or worse than Generalists that follow the stance?

**What it does:** the same thing in every stance. It gathers (0.60), and otherwise prefers joining the group (0.40) to attacking (0.30) or guarding (0.15). It guards once attackers reach the nest or the enemy looks stronger.

- **It's risk-averse.** Fight scores 0.7, but only **0.1 when the odds are under 0.45**, unless one hit would kill the enemy. It doesn't take fights it would lose.
- **Its Flee score isn't halved** like other fighters', so it retreats sooner when hurt.

### Flyer

**The raider.** Fragile and costly, so it isn't a main army.

- **Flies straight** over rocks and hills, with no climbing cost, and sees farthest (10 cells).
- **Only ranged attacks can hit it** (Soldiers and other Flyers).
- Ranged, so it can hit any enemy ant. 1 damage per hit, so two hits kill a Worker.
- **Can do:** Explore, Flee, Fight, Join group, Raid, Attack nest, Stop push, Keep watch. It can't gather or guard.

| Stance | Top scores | Does |
|---|---|---|
| Explore | Explore 0.32, Join 0.20 | Scouts, flying over rocks |
| Expand | Join 0.20, Raid 0.15 | Waits at the nest (the rally point outside Amass and Assault) |
| Defend | Join 0.12, Raid 0.08 | Waits at the nest |
| Amass | Join 0.80 | Joins the strike group |
| Raid | Raid 0.50 (1.0 once enemy workers are seen) | Raids |
| Assault | Attack 0.60 (1.10 with Breakers) | Escorts Breakers and hits the nest (0.5 damage per hit) |
| Intercept | Stop push 0.66, Join 0.12 | Goes to stop the push |

- **It's the usual lookout.** When nobody is keeping watch, Keep watch scores 0.48 for a Flyer, which beats everything in the table above except Raid in Raid, Join in Amass, Attack in Assault and Stop push in Intercept.

- **It only really goes for the nest in Assault**, where Attack is ×2. In every other stance Attack is damped to 0.03–0.09, or about 0.06–0.17 while our Breakers are pushing.
- **With prey in sight**, Fight scores 0.7 (0.84 in Defend, Assault and Intercept), scaled down when its odds are below 0.5.
- **Only enemy Soldiers and Flyers count against its odds**, since nothing else can hurt it. It ignores melee ants and flies home when outmatched by ranged ones.

### Breaker

**The siege ant.** The main way to destroy a nest. Big and slow.

- Deals **2 damage per hit to the nest**, and **can't attack ants**.
- Takes **1 damage back per nest hit**, so it gets at most 12 hits (24 nest damage). A 100 HP nest needs about 5 Breakers that make it through (or 4 plus some help from other ants), so a first push of 3 does real damage but rarely ends the match on its own.
- **Can do:** Join group, Attack nest.

| Stance | Join | Attack | Does |
|---|---|---|---|
| Explore, Expand, Raid | 0.25 | 0.07–0.11 | Waits at the nest (the rally point outside Amass and Assault) |
| Defend, Intercept | 0.15 | 0.04 | Waits at the nest |
| Amass | 1.00 | 0.07 | Waits with the strike group |
| Assault | 0.30 | **0.70** | Goes for the nest |

- **It only sets off from the strike group** (within 4 cells of the rally point), never alone from wherever it is. In an Assault, a Breaker at home first walks to the rally point, which is on the way.
- **Once it sets off for the nest, it keeps going**, even if the stance changes. It ignores everything on the way.
- **The Commander builds no Breakers while its push is underway**, and ends the Assault once every Breaker that set off has died, so Breakers don't follow a failed push one at a time. The scripted opponents do the same, except Turtle in its all-out attack.
- **It never fights or flees.**

### Bomber

**The anti-clump ant.** Based on exploding ants (*Colobopsis*), which burst their own bodies to spray poison on attackers. Cheap, fast and fragile, and used up in one go.

- **Its first bite is a blast:** 2 damage to **every enemy ground ant within 2.5 cells** of its target, and the Bomber dies. Flyers are never hit, and the Bomber can't target them.
- **Killing it first stops the blast.** With 2 HP, focused fire (especially from Soldiers' longer range) gets it before it arrives.
- **On the enemy nest** it blows itself up for 1 nest damage.
- **It picks its target by the blast:** it values a blast by the food it would actually destroy. Each visible enemy ground ant within the blast counts its cost × min(1, 2 ÷ its current HP), so an ant the blast kills counts its full cost and a tougher one only the share of its HP the blast takes. A target counts as 0.5 cells closer per food of that value, and the Bomber **only attacks where it's at least its own cost (3)**. So it ignores a lone Worker (1), a lone Generalist (3 × 2/4 = 1.5), a lone Breaker (10 × 2/12 ≈ 1.7) or a lone Soldier (6 × 2/6 = 2), but goes for two Generalists together (3), a Soldier with a Generalist (3.5), a Generalist wounded down to 2 HP (3), or bigger groups.
- **It counts as one hit's worth of fighting strength** (2) when ants judge their odds, since it only ever lands one.
- **Can do:** Flee, Guard, Fight, Join group, Attack nest, Stop push. Fight scores 0.9 when there's prey worth blasting in sight.
- **What beats it:** Flyers (it can't touch them), spread-out armies, and ranged fire that kills it on the way in. **What it beats:** escorted Breaker pushes and armies packed around a nest. In an emergency at home, the Commander builds up to 2 of them when the attackers include a crowd on foot (see [AI.md](AI.md)).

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
| Size | 3×3 cells |
| HP | 100 |
| Healing | None |
| Building | One ant at a time from a queue. The food is paid when an ant is queued, and queued ants can't be cancelled |
| New ants | Appear on the nest, taking turns across its cells |
| Food at the start | 10 |
| Ants at the start | 4 Generalists |
| Population cap | 50 per side (living ants + queued ants) |
| Comeback | While the colony has fewer than 3 living ants, a free Generalist every 20 s |
