# AI Evaluation: Map-Type Analysis
# AI Evaluation: Map-Type Analysis

## Executive summary

The evaluation contains **1,360 matches**: 800 main, 480 ablation, and 80 Commander-vs-Commander sanity matches. It uses ten distinct maps per preset. Every main map is played 20 times—ten with the Commander assigned Red and ten Blue—and every map/opponent combination has the same 4-match count. Ablation matches are paired with Full on the same opponent, simulation seed, map, and side.

The Commander won **65.0% (520/800)** of main matches. Highlands is highest at **69.0%**, Contested is close at **68.0%**, Open is **63.5%**, and Caves is lowest at **59.5%**. The largest useful signal is not a single overall map ranking; it is the **map-type × opponent interaction**. Economy is the hardest opponent on Open and Caves, while Contested improves that matchup substantially. Baseline is the exception: it is harder on Contested than on the other types.

New path and siege telemetry supports a specific Caves hypothesis: Caves have much greater ground-route cost than their straight-line nest distance suggests, and the Commander’s first Breaker nest hit is later there. Highlands and Contested instead produce earlier Breaker hits and more Breaker nest damage. These are plausible mechanisms, not proof that the terrain caused the outcomes.

## Design and data checks

The evaluation generated 40 distinct maps: ten each of Open, Caves, Highlands, and Contested. Results were balanced as follows:

- **Main:** 80 simulation seeds per opponent; each map appears twice per opponent, once with each strategist side. That is 20 matches per map and 200 per map type.
- **Ablations:** 40 simulation seeds for Baseline, Rush, and Economy; Full, Learning off, and Autonomous use the same map, simulation seed, opponent, and strategist side for each comparison. Each ablation has 60 matches per map type.
- **Sanity:** each map is played once with the Commander on each side, for 20 matches per type.

The CSV was checked: 1,360 rows, 800/480/80 by run, ten map seeds per type, exactly ten Red and ten Blue strategist matches per main map, and all 480 ablation rows have a matching Full result on the same key. Red-side and Blue-side main results are close: **65.8% (263/400)** as Red and **64.2% (257/400)** as Blue.

Results below use the main run unless noted. `seed` is the simulation seed; `map_seed` is the accepted generated-map seed. Nest-health margin is strategist nest HP minus opponent nest HP at match end. Delivery difference is strategist deliveries minus opponent deliveries. Geometry values are averages over the ten unique maps of each type, not repeated match rows.

## Main results by map type

| Map type | Wins / matches | Win rate | Avg. nest HP margin | Avg. delivery difference | Avg. match length | Time-limit finishes |
|---|---:|---:|---:|---:|---:|---:|
| Open | 127 / 200 | 63.5% | +25.4 | +64.5 | 228.4 s | 4 / 200 |
| Caves | 119 / 200 | 59.5% | +17.8 | +37.7 | 280.9 s | 6 / 200 |
| Highlands | 138 / 200 | 69.0% | +36.4 | +57.0 | 215.1 s | 1 / 200 |
| Contested | 136 / 200 | 68.0% | +33.3 | +41.5 | 233.8 s | 0 / 200 |

All four types favor the Commander overall. The spread between the best and worst is 9.5 percentage points, not a collapse on any one preset. Match-level results are still clustered on ten layouts per type, so 200 matches should not be mistaken for 200 independent maps.

## Opponent-by-map interaction

Each cell is Commander wins / 40 matches (10 maps × two simulation seeds × two sides).

| Opponent | Open | Caves | Highlands | Contested |
|---|---:|---:|---:|---:|
| Baseline | 28 / 40 (70.0%) | 24 / 40 (60.0%) | 24 / 40 (60.0%) | 19 / 40 (47.5%) |
| Rush | 34 / 40 (85.0%) | 36 / 40 (90.0%) | 37 / 40 (92.5%) | 34 / 40 (85.0%) |
| Economy | 12 / 40 (30.0%) | 11 / 40 (27.5%) | 17 / 40 (42.5%) | 26 / 40 (65.0%) |
| Turtle | 19 / 40 (47.5%) | 23 / 40 (57.5%) | 25 / 40 (62.5%) | 25 / 40 (62.5%) |
| Raider | 34 / 40 (85.0%) | 25 / 40 (62.5%) | 35 / 40 (87.5%) | 32 / 40 (80.0%) |

### Stable strengths and the main weakness

- **Rush remains the easiest opponent** on every map type (85–92.5% Commander win rate). The Commander’s advantage against this fixed fast-build/Breakers pattern appears robust to geometry.
- **Economy is the hardest opponent overall** (66/160, 41.3%). Open and Caves are particularly poor (30.0% and 27.5%); Highlands improves to 42.5%, and Contested to 65.0%. The Economy script builds 12 Workers before its repeated Generalist/Soldier/Breaker pattern. That investment can outpace the Commander when routes are long or the Commander fails to turn its economy into nest pressure. Contested’s shorter routes and central food plausibly give the Commander a better chance to disrupt or outcompete that plan.
- **Baseline reverses the simple “Contested favors the Commander” story.** Its rate is 70% on Open and 60% on Caves/Highlands, but 47.5% on Contested. The central-food and close-nest setting does not benefit every adaptive strategy equally; it also gives a fixed Soldier/Breaker plan shorter lines to resources and the enemy nest. The data do not establish which mechanism dominates.
- **Raider is unusually effective against the Commander on Caves.** The Commander still wins more often than not (62.5%), but this is well below its 80–87.5% results on the other types. Raider builds Flyers, which bypass rocks and hills; ground gatherers and defenders do not. Cave routes may therefore constrain the Commander’s response more than Raider’s raids. This is consistent with the rules and geometry, but should be tested against map-level Raider results and unit histories.
- **Turtle is map-sensitive but not a severe weakness in this run.** The Commander’s results rise from 47.5% on Open to 62.5% on Highlands and Contested. Turtle’s defensive stance and Soldier-heavy pattern may hold better when the assault route is long, while closer/varied terrain can help the Commander create a favorable pressure window. These rates are moderate and do not support a definitive explanation.

## What the measured geometry says

| Type | Nest distance | Ground nest-path cost | Rock density | Hill share | Hill penalty | Food-access fairness gap |
|---|---:|---:|---:|---:|---:|---:|
| Open | 69.6 | 72.5 | 4.0% | 47.3% | 3.2% | 1.0% |
| Caves | 63.1 | 108.7 | 30.0% | 50.1% | 6.0% | 0.7% |
| Highlands | 53.1 | 59.9 | 8.0% | 74.0% | 11.3% | 1.7% |
| Contested | 45.2 | 47.7 | 8.0% | 46.3% | 4.1% | 0.4% |

“Ground nest-path cost” is a pathfinder cost, not straight-line distance; the recorded metric is specifically Red-to-Blue. Caves’ average Red-to-Blue path cost is about 1.72 times its straight-line nest distance, compared with about 1.04 for Open, 1.13 for Highlands, and 1.05 for Contested. This supports the hypothesis that Caves creates detours, though the CSV does not record the reverse Blue-to-Red cost. Food-access fairness gaps remain small on average, so Caves’ poorer results are not simply explained by the validator accepting maps with a large average food-access imbalance. The fairness check does not guarantee equivalent local chokepoints or attack routes.

Across the 40 individual maps, map-level win rate has only modest linear association with the measured features (Pearson correlations: rock density −0.28, nest distance −0.19, nest-path cost −0.15, hill share +0.21, hill penalty +0.13). These exploratory correlations mix preset-level and within-preset differences and are not causal. No single recorded metric explains most of the outcome variation.

## Behavioral and siege evidence

The new telemetry helps distinguish “winning fights” from “reaching and damaging the nest.” Averages below are per main match; first Breaker hit is averaged only over matches where the Commander landed at least one Breaker nest hit.

| Type | Commander Assault seconds | First Breaker hit | Breaker nest damage | Breaker hits | Workers + Generalists built |
|---|---:|---:|---:|---:|---:|
| Open | 40.3 s | 127.7 s (154/200 matches hit) | 37.5 | 18.7 | 27.1 |
| Caves | 64.2 s | 169.9 s (141/200) | 32.9 | 16.4 | 35.0 |
| Highlands | 36.7 s | 118.1 s (160/200) | 39.5 | 19.7 | 26.3 |
| Contested | 32.6 s | 116.0 s (162/200) | 45.7 | 22.9 | 24.8 |

The Caves pattern is coherent: more time is spent in Assault, the first Breaker hit arrives roughly 42–54 seconds later than on the other types, and Breakers deal less nest damage on average. At the same time, the Commander builds more Workers and Generalists and delivers less relative food than on the other types. That combination fits a long-route economy and siege bottleneck: the Commander is investing and staging, but the terrain delays the payoff. Since these are aggregate outcomes, they cannot tell whether the delay comes from path length, chokepoint combat, scouting, or escort coordination.

Contested has the shortest measured nest distance and path cost, the earliest first Breaker hit, and the highest Breaker damage. It also has no main-run timeouts. That supports the hypothesis that close nests make siege pressure more decisive. However, the Baseline matchup is still near even and slightly opponent-favored on Contested, so short routes benefit the opponent too.

Open has the largest delivery advantage (+64.5) but does not have the largest win rate or nest-health margin. This suggests that raw income is not enough: the longer nest distance can make converting an economic lead into damage less efficient. Highlands combines high win rate with the shortest overall matches and strong Breaker damage, even though its hill share is high. Its average hill penalty is only 11.3%, and its measured nest path cost remains moderate; these maps are hilly, but not necessarily impassable for ground forces.

## Ablation results, paired by map and side

Each cell is Commander wins / 60 matches. Full is taken from the main run on the exact same 40 seeds used by each ablation, restricted to Baseline, Rush, and Economy.

| Map type | Full | Learning off | Difference vs Full | Autonomous | Difference vs Full |
|---|---:|---:|---:|---:|---:|
| Open | 35 / 60 (58.3%) | 35 / 60 (58.3%) | 0 | 36 / 60 (60.0%) | +1 |
| Caves | 34 / 60 (56.7%) | 33 / 60 (55.0%) | −1 | 32 / 60 (53.3%) | −2 |
| Highlands | 35 / 60 (58.3%) | 33 / 60 (55.0%) | −2 | 37 / 60 (61.7%) | +2 |
| Contested | 37 / 60 (61.7%) | 33 / 60 (55.0%) | −4 | 36 / 60 (60.0%) | −1 |

The ablation differences are **small and mixed**. Overall on this matched subset, Full wins 141/240 (58.8%), Learning off 134/240 (55.8%), and Autonomous 141/240 (58.8%). In the Contested subset, Learning off loses four net matches relative to Full; six paired cases change from a Full win to a Learning-off loss, versus two changes in the other direction. That is a directional hint that within-match stance learning may help on Contested, not strong evidence on its own.

Autonomous units ignore the colony stance. Their effect is also modest: +2 wins on Highlands, −2 on Caves, and nearly neutral on Open and Contested. That is compatible with stance-independent local behavior helping in some terrain contexts but not others, but the evidence does not justify recommending Autonomous universally. The per-opponent matched cells (20 matches each) vary in both directions. Larger samples or repeated map seeds would be needed to distinguish a real interaction from ordinary variation.

Learning changes the Commander’s stance weights within a match; the experiment does not test learning carried across matches. Autonomous changes the built unit behavior, not the map generator. Keeping those interpretations separate matters when drawing design conclusions.

## Sanity results and remaining uncertainty

Self-play produced 10 strategist wins out of 20 matches for each map type, as expected with the two sides crossed. This is a useful symmetry check, not evidence that the Commander is balanced against other strategies.

The design crosses sides on every map, uses ten layouts per type, and pairs ablations to Full. Results include map geometry, built-unit counts, average paid build time, stance durations, Breaker nest-hit counts/damage, and first Breaker hit time. Remaining limitations are that there are only ten layouts per preset, the geometry correlations are exploratory, and the logged telemetry is aggregate per match (it does not identify individual path choices or why each stance was selected).

## Conclusions and next steps

1. Treat the overall type ordering as **Highlands ≈ Contested > Open > Caves**, with only a 9.5-point gap from best to worst and substantial matchup interactions.
2. Prioritize **Economy on Open/Caves** and **Raider on Caves** for strategy tuning; inspect the new build, stance, food, and siege columns to find whether the deficit is economic or tactical.
3. Investigate Caves’ measured route detours and delayed Breaker hits. Path-aware scouting, resource valuation, or better escort/assault timing are plausible areas to test.
4. Do not treat the small ablation differences as settled. The matched results show little overall difference, with only a tentative Learning-off penalty on Contested and modest, mixed Autonomous effects.
5. For further confidence, expand to more than ten maps per type and analyze outcomes with map as the independent unit. The current balanced design is suitable for the next iteration, but preset-level claims still depend on a limited map sample.
