using System.Collections.Generic;
using System.Linq;
using Godot;

namespace AntFarmer.Sim;

/// <summary>
/// Facts one colony works out once per tick from what it knows, shared by its ants and its commander
/// (blackboard architecture, Millington §5.9). Everything here comes from ColonyKnowledge and our own
/// ants, never from enemy ants we can't see. Army sizes are measured in food: what the ants cost.
/// </summary>
public class Blackboard
{
    public Team Team { get; }

    // Enemy ants that can fight or hit the nest, seen inside our guard area right now.
    public int ThreatsAtHome { get; private set; }
    public float ThreatValueAtHome { get; private set; }

    // Our ants that can fight and happen to be inside our guard area, whatever they're doing.
    public float FightersValueAtHome { get; private set; }

    // Enemy ants (not workers) we see or remember near the enemy nest. Zero until the nest is found.
    public float EnemyValueAtTheirNest { get; private set; }

    // Known piles, with food or regrowing.
    public int KnownFood { get; private set; }

    public bool EnemyNestKnown { get; private set; }

    // Enemy workers and food carriers we see or remember: targets for a raid.
    public IReadOnlyList<Sighting> EnemyGatherers => _enemyGatherers;
    private readonly List<Sighting> _enemyGatherers = new();

    // Known enemy army (everything but workers) and ours, in food.
    public float EnemyArmyValue { get; private set; }
    public float MyArmyValue { get; private set; }

    // Ants that can hit flyers (Soldiers and Flyers).
    public int EnemyFlyers { get; private set; }
    public int EnemyAntiAir { get; private set; }
    public int MyAntiAir { get; private set; }

    // Our fighters and breakers waiting at the rally point, in food.
    public float StrikeGroupValue { get; private set; }
    public int StrikeGroupBreakers { get; private set; }

    // Our Workers and Breakers.
    public int MyWorkers { get; private set; }
    public int MyBreakers { get; private set; }

    public Vector2I RallyPoint { get; private set; }

    // Seconds since any of our ants saw the enemy nest. Infinity until it's found.
    public float SecondsSinceEnemyNestSeen { get; private set; } = float.PositiveInfinity;

    // The largest enemy army, and the most enemy ants near their nest, seen within ArmyMemorySeconds (in food).
    // Kept here because the colony forgets single ants sooner than this.
    public float EnemyArmyRecent { get; private set; }
    public float EnemyAtTheirNestRecent { get; private set; }

    // How much stronger the enemy looks than us: recent enemy army / our army. Above 1, they're stronger.
    public float Danger { get; private set; }

    // Danger above 1, as 0 to 1: 0 when we're at least as strong, 1 when they're twice as strong or more.
    public float DangerLevel => System.Math.Clamp(Danger - 1f, 0f, 1f);

    // The enemy nest is known but hasn't been seen for RescoutSeconds, so it's time to look again.
    public bool RescoutNeeded { get; private set; }

    // Our ants exploring right now.
    public int Explorers { get; private set; }

    // Our gatherers (Workers, Generalists, Autonomous ants) killed outside our guard area within
    // RaidMemorySeconds, and where the latest one fell.
    public int GathererLossesAway { get; private set; }
    public Vector2I? RaidedSpot { get; private set; }

    // Gatherer losses away from home as 0 to 1: 1 at 2 or more.
    public float RaidLevel => System.Math.Min(1f, GathererLossesAway / 2f);

    private readonly HashSet<int> _deadSeen = new();
    private readonly List<(int Tick, Vector2I Cell)> _workerLosses = new();

    private readonly Queue<(int Tick, float Army, float AtTheirNest)> _forceSightings = new();

    public Blackboard(Team team) => Team = team;

    // Fighting strength, used by ants to judge a fight nearby.
    public static float Power(AntStats stats, float hp) => stats.AntDamage * hp;

    public void Update(Simulation sim)
    {
        ColonyKnowledge knowledge = sim.Knowledge(Team);
        RallyPoint = sim.Map.Nests[Team][0];
        EnemyNestKnown = knowledge.EnemyNestKnown;
        KnownFood = knowledge.Piles.Count;

        ThreatsAtHome = 0;
        ThreatValueAtHome = 0f;
        EnemyArmyValue = 0f;
        EnemyValueAtTheirNest = 0f;
        Team enemyTeam = Simulation.Opponent(Team);
        EnemyFlyers = 0;
        EnemyAntiAir = 0;
        _enemyGatherers.Clear();
        foreach (Sighting enemy in knowledge.Enemies.OrderBy(e => e.Id))
        {
            AntStats stats = sim.Settings.Stats(enemy.Type);
            if (enemy.Type != AntType.Worker)
            {
                EnemyArmyValue += stats.Cost;
                if (EnemyNestKnown && sim.DistanceFromNest(enemyTeam, enemy.Position) <= sim.DefendLeash)
                    EnemyValueAtTheirNest += stats.Cost;
                if (knowledge.IsVisible(enemy.Id) && sim.DistanceFromNest(Team, enemy.Position) <= sim.DefendLeash)
                {
                    ThreatsAtHome++;
                    ThreatValueAtHome += stats.Cost;
                }
            }

            if (enemy.Type == AntType.Flyer)
                EnemyFlyers++;
            if (sim.Settings.IsRanged(enemy.Type))
                EnemyAntiAir++;
            if (enemy.Type == AntType.Worker || enemy.Carrying)
                _enemyGatherers.Add(enemy);
        }

        // Remember the largest enemy forces seen recently.
        _forceSightings.Enqueue((sim.Tick, EnemyArmyValue, EnemyValueAtTheirNest));
        int memoryTicks = (int)(sim.Settings.ArmyMemorySeconds * sim.Settings.TicksPerSecond);
        while (sim.Tick - _forceSightings.Peek().Tick > memoryTicks)
            _forceSightings.Dequeue();
        EnemyArmyRecent = _forceSightings.Max(s => s.Army);
        EnemyAtTheirNestRecent = _forceSightings.Max(s => s.AtTheirNest);

        SecondsSinceEnemyNestSeen = knowledge.EnemyNestSeenTick < 0
            ? float.PositiveInfinity
            : (sim.Tick - knowledge.EnemyNestSeenTick) / (float)sim.Settings.TicksPerSecond;
        RescoutNeeded = EnemyNestKnown && SecondsSinceEnemyNestSeen > sim.Settings.RescoutSeconds;

        int raidTicks = (int)(sim.Settings.RaidMemorySeconds * sim.Settings.TicksPerSecond);
        _workerLosses.RemoveAll(l => sim.Tick - l.Tick > raidTicks);

        MyArmyValue = 0f;
        Explorers = 0;
        MyAntiAir = 0;
        FightersValueAtHome = 0f;
        StrikeGroupValue = 0f;
        StrikeGroupBreakers = 0;
        MyWorkers = 0;
        MyBreakers = 0;
        foreach (Ant ant in sim.Ants)
        {
            if (ant.Team != Team)
                continue;

            if (ant.IsDead)
            {
                if (_deadSeen.Add(ant.Id) && sim.Stats(ant).CanGather
                    && sim.DistanceFromNest(Team, ant.Position) > sim.DefendLeash)
                    _workerLosses.Add((sim.Tick, ant.Cell));
                continue;
            }

            AntStats stats = sim.Stats(ant);
            if (ant.Type == AntType.Worker)
                MyWorkers++;

            if (ant.Type == AntType.Breaker)
                MyBreakers++;
            if (ant.Order.Role == Role.Explore)
                Explorers++;
            if (sim.Settings.IsRanged(ant.Type))
                MyAntiAir++;
            if (ant.Type != AntType.Worker)
                MyArmyValue += stats.Cost;

            if (stats.AntDamage > 0f && sim.DistanceFromNest(Team, ant.Position) <= sim.DefendLeash)
                FightersValueAtHome += stats.Cost;

            if (ant.Order.Role == Role.Rally && ant.Position.DistanceTo(RallyPoint) <= 4f)
            {
                StrikeGroupValue += stats.Cost;
                if (ant.Type == AntType.Breaker)
                    StrikeGroupBreakers++;
            }
        }

        Danger = EnemyArmyRecent / System.Math.Max(MyArmyValue, 10f);
        GathererLossesAway = _workerLosses.Count;
        RaidedSpot = _workerLosses.Count > 0 ? _workerLosses[^1].Cell : null;
    }
}
