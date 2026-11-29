using System;
using System.Collections.Generic;
using System.Linq;

namespace AntFarmer.Sim.Ai.Commander;

/// <summary>
/// Decides what to build by scoring each ant type from 0 to about 1 and taking the best (utility-based
/// selection, Millington §5.7; response curves after Graham, "An Introduction to Utility Theory",
/// Game AI Pro, 2013). Dual utility (Graham p. 121, after Kevin Dill): an emergency at our nest outranks
/// everything else, so only defenders are considered: a Soldier, or a Bomber against a crowd on foot. The colony's stance adds a bonus to the type it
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

    // In an emergency, a Bomber instead of a Soldier when at least this many of the attackers at our nest
    // walk (enough to be caught together by a blast), they make up at least half of the attack's value, and
    // we have fewer than EmergencyBomberCap Bombers. Both counts grow with the colony.
    public int EmergencyBomberCrowd { get; init; } = 3;
    public int EmergencyBomberCap { get; init; } = 2;

    // The last scores, for logs.
    public IReadOnlyDictionary<AntType, float> LastScores => _scores;
    private readonly Dictionary<AntType, float> _scores = new();

    /// <summary>The type to build next and why. Null means build nothing.</summary>
    public (AntType Type, string Reason)? Choose(WorldSnapshot world, Stance stance)
    {
        Blackboard board = world.Board;
        float enemyArmyEstimate = board.EnemyArmyRecent;

        // Count our living ants from the snapshot, not the board: the board was last updated at the end of
        // the previous tick, before any ant built this tick came out, and would count it as missing. Count
        // what's already in the queue too.
        List<AntType> mine = world.MyAnts.Where(a => !a.Dead).Select(a => a.Type).Concat(world.MyBuildQueue).ToList();
        int myBombers = mine.Count(t => t == AntType.Bomber);

        // The fixed counts below were tuned for a 50-ant colony; a bigger one scales them all up.
        float scale = board.ColonyScale;

        if (board.Emergency)
        {
            string why = $"emergency: enemy worth {board.ThreatValueAtHome:0} at our nest, our fighters there {board.FightersValueAtHome:0}";
            // A crowd on foot is what a blast is for, and a Bomber is cheap and quick to build. Soldiers still
            // make most of the defence: they last, and they can hit flyers.
            bool crowdOnFoot = board.GroundThreatsAtHome >= EmergencyBomberCrowd * scale
                               && board.GroundThreatValueAtHome >= 0.5f * board.ThreatValueAtHome;
            if (crowdOnFoot && myBombers < EmergencyBomberCap * scale)
                return (AntType.Bomber, $"{why}, {board.GroundThreatsAtHome} of them on foot");
            return (AntType.Soldier, why);
        }
        int workers = mine.Count(t => t == AntType.Worker);
        float myArmy = mine.Where(t => t != AntType.Worker).Sum(t => world.Settings.Stats(t).Cost);
        int myAntiAir = mine.Count(t => world.Settings.IsRanged(t));
        int myBreakers = mine.Count(t => t == AntType.Breaker);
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
        _scores[AntType.Soldier] = 0.25f + 0.5f * armyGap + 0.4f * antiAirGap + 0.2f * board.DangerLevel;
        _scores[AntType.Flyer] = 0.15f + 0.45f * raidTargets * (1f - 0.7f * enemyAntiAir);
        float breakersMissing = world.EnemyNestKnown ? Clamp01((breakerTarget - myBreakers) / breakerTarget) : 0f;
        _scores[AntType.Breaker] = (world.EnemyNestKnown ? 0.3f : 0.1f) + 0.4f * breakersMissing + 0.3f * nestDamaged
                                   - 0.05f * Math.Max(0f, myBreakers - 4f * scale) / scale;

        // Bombers answer clumps: an enemy push (more the closer it is) or an army massed at their nest (what
        // an Assault walks into). Their blast can't touch flyers, so they're worth less against many.
        float pushLevel = board.PushBreakers > 0 ? 0.5f + 0.5f * board.PushCloseness : 0f;
        float massed = Clamp01(board.EnemyAtTheirNestRecent / (40f * scale));
        float enemyFlyers = Clamp01(board.EnemyFlyers / (4f * scale));
        _scores[AntType.Bomber] = (0.1f + 0.5f * pushLevel + 0.3f * massed) * (1f - 0.7f * enemyFlyers)
                                  - 0.08f * Math.Max(0f, myBombers - 3f * scale) / scale;

        // Explore favours Workers: the starting Generalists do the scouting, and the economy has to start early
        // (every match opens with an Explore round).
        AntType favored = stance switch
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
