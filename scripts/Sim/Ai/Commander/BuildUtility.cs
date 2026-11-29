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
    // Workers we aim for at a colony scale of 1. Only Workers count: Generalists may be busy guarding or
    // fighting. Every count here grows with the colony (Blackboard.ColonyScale).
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

        // The fixed counts below were tuned for a 50-ant colony; a bigger one scales them all up.
        float scale = board.ColonyScale;
        float workerTarget = WorkerTarget * scale;
        float breakerTarget = BreakerTarget * scale;

        float economyNeed = Clamp01((workerTarget - workers) / workerTarget);
        float armyGap = Clamp01((enemyArmyEstimate - myArmy) / Math.Max(enemyArmyEstimate, 10f));
        float antiAirGap = Clamp01((board.EnemyFlyers - myAntiAir) / (3f * scale));
        float raidTargets = Clamp01(board.EnemyGatherers.Count / (4f * scale));
        float enemyAntiAir = Clamp01(board.EnemyAntiAir / (4f * scale));
        float nestDamaged = 1f - world.EnemyNestHp / world.Settings.NestHp;

        _scores.Clear();
        _scores[AntType.Worker] = 0.8f * MathF.Sqrt(economyNeed);
        _scores[UseAutonomous ? AntType.Autonomous : AntType.Generalist] = 0.35f + 0.25f * MathF.Sqrt(economyNeed);
        _scores[AntType.Soldier] = 0.25f + 0.5f * armyGap + 0.4f * antiAirGap + 0.2f * board.DangerLevel
                                   + (world.Settings.RaidSoldierBoost ? 0.3f * board.RaidLevel : 0f);
        _scores[AntType.Flyer] = 0.15f + 0.45f * raidTargets * (1f - 0.7f * enemyAntiAir);
        float breakersMissing = world.EnemyNestKnown ? Clamp01((breakerTarget - myBreakers) / breakerTarget) : 0f;
        _scores[AntType.Breaker] = (world.EnemyNestKnown ? 0.3f : 0.1f) + 0.4f * breakersMissing + 0.3f * nestDamaged
                                   - 0.05f * Math.Max(0f, myBreakers - 4f * scale) / scale;

        // Bombers answer clumps: an enemy push (more the closer it is) or an army massed at their nest (what
        // an Assault walks into). Their blast can't touch flyers, so they're worth less against many.
        int myBombers = world.MyAnts.Count(a => !a.Dead && a.Type == AntType.Bomber)
                        + world.MyBuildQueue.Count(t => t == AntType.Bomber);
        float pushLevel = board.PushBreakers > 0 ? 0.5f + 0.5f * board.PushCloseness : 0f;
        float massed = Clamp01(board.EnemyAtTheirNestRecent / (40f * scale));
        float enemyFlyers = Clamp01(board.EnemyFlyers / (4f * scale));
        _scores[AntType.Bomber] = (0.1f + 0.5f * pushLevel + 0.3f * massed) * (1f - 0.7f * enemyFlyers)
                                  - 0.08f * Math.Max(0f, myBombers - 3f * scale) / scale;

        // Explore favours Workers: the starting Generalists do the scouting, and the economy has to start early
        // (every match opens with an Explore round).
        AntType favored = world.Stance switch
        {
            Stance.Explore => AntType.Worker,
            Stance.Expand => AntType.Worker,
            Stance.Defend => AntType.Soldier,
            Stance.Raid => AntType.Flyer,
            Stance.Intercept => AntType.Soldier,
            _ => AntType.Breaker,
        };
        _scores[favored] += StanceBonus;

        // While our Breakers are pushing, no more Breakers: they would follow alone. Building them resumes once
        // the push is over.
        if (board.OurPushBreakers > 0)
            _scores.Remove(AntType.Breaker);

        // Highest score wins; ties go to the cheaper ant.
        AntType best = _scores.OrderByDescending(p => p.Value).ThenBy(p => world.Settings.Stats(p.Key).Cost).First().Key;
        string scores = string.Join(", ", _scores.OrderBy(p => world.Settings.Stats(p.Key).Cost)
            .Select(p => $"{p.Key.ToString().ToLower()} {p.Value:0.00}"));
        return (best, scores);
    }

    private static float Clamp01(float value) => Math.Clamp(value, 0f, 1f);
}
