# Evaluation Results

## Current version: destroy the enemy nest

The full evaluation of the current rules and AI: 1,360 headless matches on 40 generated maps. The tables are in `results/summary.md`, every match is one row of `results/results.csv`, and [results/map-type-analysis.md](../results/map-type-analysis.md) goes through the results by map type.

| | |
|---|---|
| **Maps** | 40 generated test maps: ten each of Open, Caves, Highlands and Contested |
| **Rules** | 100 HP nests, food buys ants, 50 ants at most per side, 10 minutes at most (then more nest HP wins) |
| **Seeds** | 1001-1080 in the main run. Each opponent plays every map four times: two seeds, with the Commander as red and as blue |
| **Learning** | The Commander starts each match with fresh stance weights |

| Run | What | Matches |
|---|---|---|
| Main | Commander vs. the 5 scripted opponents | 800 |
| Ablations | Commander with learning off, or building Autonomous ants, vs. Baseline, Rush and Economy (seeds 1001-1040), each paired with the main-run match on the same map, seed and side | 480 |
| Sanity | Commander vs. Commander on every map, from both sides | 80 rows (40 distinct games) |

### Main results

| Opponent | Commander wins | Win rate (95% CI) | Avg nest HP margin |
|---|---|---|---|
| Baseline | 95/160 | 59% (52%-67%) | +14.1 |
| Rush | 141/160 | 88% (82%-92%) | +74.3 |
| Economy | 66/160 | 41% (34%-49%) | -16.9 |
| Turtle | 92/160 | 57% (50%-65%) | +11.4 |
| Raider | 126/160 | 79% (72%-84%) | +58.3 |
| **All** | **520/800** | **65%** | |

| Map type | Commander wins | Win rate (95% CI) | Avg nest HP margin |
|---|---|---|---|
| Open | 127/200 | 64% (57%-70%) | +25.4 |
| Caves | 119/200 | 60% (53%-66%) | +17.8 |
| Highlands | 138/200 | 69% (62%-75%) | +36.4 |
| Contested | 136/200 | 68% (61%-74%) | +33.3 |

- No match was drawn. The average match lasted 240 s, and 11 of the 800 reached the 10-minute limit.
- The Commander delivered 244 food per match on average, its opponents 194.
- Economy (12 Workers, then Generalists, Soldiers and Breakers) is the hardest opponent, especially on Open (30%) and Caves (27.5%); on Contested the Commander wins 65%. Raider drops to 62.5% on Caves, against 80-87.5% on the other types.
- Side doesn't matter much: 66% wins as red, 64% as blue.
- **Ablations:** on the paired matches, the full Commander won 141 of 240, with learning off 134, and building Autonomous ants 141. The differences are small and within chance.
- **Sanity:** in the 40 distinct Commander-vs-Commander games, red won 18 and blue 22, consistent with an even split.
- The maps are only ten per type, and win rates vary between maps of the same type, so the map-type ordering is a rough guide.
- **Learning across matches:** in 20 matches against Turtle, the Commander won 11 when it kept the weights it learned from one match to the next, and 13 when it started fresh each time. That's too few matches to show a difference either way. (Measured with the `LearningSeries` scene on the earlier three test maps, just before the last small rule changes.)

## Earlier version: first to 30 deliveries

Everything below is from an earlier version of the game: 5 ants per side on one fixed map, first to 30 deliveries, and a rule-based Strategist instead of the Commander. It's kept for reference. Its 1,000 headless matches are no longer in `results/`, which now holds the current evaluation above.

### Setup

| | |
|---|---|
| **Map** | `maps/arena.txt` (mirrored left/right) |
| **Rules** | 5 ants per side, first to 30 deliveries or most after 180 s |
| **Seeds** | 1001-1070, never used while tuning. Each seed changes pile size, refill time, defender area and small timing details |
| **Sides** | Every seed played twice, with the Strategist as red and as blue |

| Run | What | Matches |
|---|---|---|
| Main | Strategist vs. 5 opponents, 70 seeds, both sides | 700 |
| Ablations | Strategist with a part removed, vs. 3 opponents, 15 seeds, both sides | 270 |
| Sanity | Strategist vs. Strategist, 15 seeds, both sides | 30 |

**Opponents:** Baseline (everyone gathers) and four Fixed Mix teams whose roles never change: 1 interceptor, 2 interceptors, 1 defender, and 1 defender + 1 interceptor.

### Main results

| Opponent | Strategist wins | Avg score margin | Avg match length |
|---|---|---|---|
| Baseline | **100%** (140/140) | +10.2 | 54 s |
| Fixed 1 interceptor | **92%** (129/140) | +10.2 | 89 s |
| Fixed 2 interceptors | **100%** (140/140) | +13.6 | 116 s |
| Fixed 1 defender | **99%** (138/140) | +2.7 | 45 s |
| Fixed 1 defender + 1 interceptor | **33%** (46/140) | -1.7 | 60 s |

- The Strategist beats the Baseline every time, and four of the five opponents more than 90% of the time.
- It loses about two thirds of its matches against 1 defender + 1 interceptor (see below).
- No match ran out of time.
- Side doesn't matter: 84% wins as red, 85% as blue.

### What decides the hard matchup: pile size

Against 1 defender + 1 interceptor, the seed's pile size changes the outcome a lot:

| Pile size | 3 | 4 | 5 | 6 |
|---|---|---|---|---|
| Strategist wins | 2/36 | 16/34 | 20/36 | 8/34 |

With medium piles it's close to even; with very small or large piles it almost always loses. Other matchups barely depend on pile size.

### Ablations: which parts matter

Win rates with one part of the Strategist removed (seeds 1001-1015, 30 matches each):

| Opponent | Full | Adaptation off | No Raid | No Guard |
|---|---|---|---|---|
| Baseline | 100% | 100% | 73% | 100% |
| Fixed 2 interceptors | 100% | 0% | 3% | 20% |
| Fixed 1 defender + 1 interceptor | 40% | 0% | 87% | 0% |

- **Adapting is essential.** With roles frozen at their starting values (no defenders, 1 interceptor), it loses every match against both interceptor teams. Changing roles during the match is what turns those into wins.
- **Raid** (interceptors) is what beats the Baseline and Fixed 2 interceptors.
- **Guard** (defenders) is what survives interceptor teams.
- **Surprise:** against 1 defender + 1 interceptor, removing Raid *helps* (87% vs. 40%). See the next section.

### Why interceptors struggle against defenders

Defenders guard a circle of 12-16 cells around their nest. On this map those circles cover most of the ground:

| Defender area | Map outside both areas | Piles outside both areas |
|---|---|---|
| 12 cells | 35% | 7 of 13 |
| 16 cells | 12% | 3 of 13 |

Carriers always walk home into their own defended area, so an interceptor chasing one usually runs into the enemy defender and dies. Every interceptor is also one less gatherer. Raid does react, by dropping interceptors that keep dying, but it judges over 20 s windows, which is too slow in a match that lasts about 60 s.

### Sanity check

Strategist vs. Strategist: red won 18, blue won 12, no draws. With 30 matches this is within normal chance of 50/50, so there's no sign that either side has an advantage.

### Takeaways

1. The Strategist clearly beats the Baseline and most fixed strategies.
2. Its strength comes from **changing roles during the match**; the same rules with frozen roles lose badly to interceptor teams.
3. Its weak spot is a team that defends from the start: on this map, interceptors have too little open ground to be worth it, and the Strategist learns that too slowly.
4. The map matters (pile size, open ground). That's worth testing across generated maps later.

### Ideas for improvement

- Interceptors that avoid enemy defended areas instead of chasing carriers into them.
- A faster Raid reaction when interceptors die without getting kills.
- Maps with more ground outside the defender areas.
