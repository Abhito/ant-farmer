using System;
using System.Collections.Generic;
using System.Linq;

namespace AntFarmer.Sim.Ai.Commander;

/// <summary>
/// Decides what to build by scoring each ant type from 0 to about 1 and taking the best (utility-based
/// selection, Millington §5.7; response curves after Graham, "An Introduction to Utility Theory",
/// Game AI Pro, 2013). Dual utility (Graham p. 121, after Kevin Dill): an emergency at our nest outranks
/// everything else, so only a Soldier is considered. The colony's stance adds a bonus to the type it
/// needs most. All numbers are documented in docs/AI.md.
/// </summary>
public class BuildUtility
{
    // Workers we aim for. Only Workers count: Generalists may be busy guarding or fighting.
    public float WorkerTarget { get; init; } = 10f;

    // Build Autonomous ants instead of Generalists. Used to compare the two.
    public bool UseAutonomous { get; init; }

    public float StanceBonus { get; init; } = 0.3f;

    // Once the enemy nest is known, Breakers score higher while we have fewer than this many.
    public int BreakerTarget { get; init; } = 3;

    // The last scores, for logs.
    public IReadOnlyDictionary<AntType, float> LastScores => _scores;
    private readonly Dictionary<AntType, float> _scores = new();

    /// <summary>The type to build next and why. Null means build nothing.</summary>
    public (AntType Type, string Reason)? Choose(WorldSnapshot world)
    {
        Blackboard board = world.Board;
        float enemyArmyEstimate = board.EnemyArmyRecent;
        if (board.ThreatsAtHome > 0 && board.ThreatValueAtHome > board.FightersValueAtHome)
            return (AntType.Soldier, $"emergency: enemy worth {board.ThreatValueAtHome:0} at our nest, our fighters there {board.FightersValueAtHome:0}");

        // Count what's already in the queue too.
        int workers = board.MyWorkers + world.MyBuildQueue.Count(t => t == AntType.Worker);
        float myArmy = board.MyArmyValue + world.MyBuildQueue.Where(t => t != AntType.Worker).Sum(t => world.Settings.Stats(t).Cost);
        int myAntiAir = board.MyAntiAir + world.MyBuildQueue.Count(t => world.Settings.IsRanged(t));
        int myBreakers = board.MyBreakers + world.MyBuildQueue.Count(t => t == AntType.Breaker);

        float economyNeed = Clamp01((WorkerTarget - workers) / WorkerTarget);
        float armyGap = Clamp01((enemyArmyEstimate - myArmy) / Math.Max(enemyArmyEstimate, 10f));
        float antiAirGap = Clamp01((board.EnemyFlyers - myAntiAir) / 3f);
        float raidTargets = Clamp01(board.EnemyGatherers.Count / 4f);
        float enemyAntiAir = Clamp01(board.EnemyAntiAir / 4f);
        float nestDamaged = 1f - world.EnemyNestHp / world.Settings.NestHp;

        _scores.Clear();
        _scores[AntType.Worker] = 0.8f * MathF.Sqrt(economyNeed);
        _scores[UseAutonomous ? AntType.Autonomous : AntType.Generalist] = 0.35f + 0.25f * MathF.Sqrt(economyNeed);
        _scores[AntType.Soldier] = 0.25f + 0.5f * armyGap + 0.4f * antiAirGap + 0.2f * board.DangerLevel
                                   + (world.Settings.RaidSoldierBoost ? 0.3f * board.RaidLevel : 0f);
        _scores[AntType.Flyer] = 0.15f + 0.45f * raidTargets * (1f - 0.7f * enemyAntiAir);
        float breakersMissing = world.EnemyNestKnown ? Clamp01((BreakerTarget - myBreakers) / (float)BreakerTarget) : 0f;
        _scores[AntType.Breaker] = (world.EnemyNestKnown ? 0.3f : 0.1f) + 0.4f * breakersMissing + 0.3f * nestDamaged
                                   - 0.05f * Math.Max(0, myBreakers - 4);

        AntType favored = world.Stance switch
        {
            Stance.Explore => UseAutonomous ? AntType.Autonomous : AntType.Generalist,
            Stance.Expand => AntType.Worker,
            Stance.Defend => AntType.Soldier,
            Stance.Raid => AntType.Flyer,
            _ => AntType.Breaker,
        };
        _scores[favored] += StanceBonus;

        // Highest score wins; ties go to the cheaper ant.
        AntType best = _scores.OrderByDescending(p => p.Value).ThenBy(p => world.Settings.Stats(p.Key).Cost).First().Key;
        string scores = string.Join(", ", _scores.OrderBy(p => world.Settings.Stats(p.Key).Cost)
            .Select(p => $"{p.Key.ToString().ToLower()} {p.Value:0.00}"));
        return (best, scores);
    }

    private static float Clamp01(float value) => Math.Clamp(value, 0f, 1f);
}
