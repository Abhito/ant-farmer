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

    // The ones that walk (a Bomber's blast can hit them).
    public int GroundThreatsAtHome { get; private set; }
    public float GroundThreatValueAtHome { get; private set; }

    // Our ants that can fight and happen to be inside our guard area, whatever they're doing.
    public float FightersValueAtHome { get; private set; }

    // Enemy attackers at our nest are worth more than our fighters there: everyone defends, build Soldiers.
    public bool Emergency => ThreatsAtHome > 0 && ThreatValueAtHome > FightersValueAtHome;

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

    // Our living ants, and how much bigger the colony is than the size the AI's fixed counts were tuned for:
    // max(1, living ants / ColonyScaleReference). Every fixed count the AI uses is multiplied by it, so a
    // 50-ant game plays exactly as tuned and a 500-ant game wants ten times the Workers, Breakers and so on.
    public int MyAnts { get; private set; }
    public float ColonyScale { get; private set; } = 1f;

    // Where the strike group gathers. During Amass and Assault: between the nests, just outside the enemy's
    // sight (Millington §6.1.1, tactical locations). Otherwise, and until the enemy nest is found or if the
    // nests are too close, our own nest.
    public Vector2I RallyPoint { get; private set; }

    // Our nest, where ants with nothing to do wait.
    public Vector2I HomePoint { get; private set; }

    // Where a lookout stands to see enemy pushes early: the forward staging spot. Our nest until the enemy
    // nest is found. WatchNeeded: the enemy nest is known and none of our ants is keeping watch.
    public Vector2I WatchPoint { get; private set; }
    public bool WatchNeeded { get; private set; }
    public int Watchers { get; private set; }

    // The lowest-numbered ant keeping watch (-1 if none), so only one keeps the job if two take it at once.
    public int WatcherId { get; private set; } = -1;
    public int MyFlyers { get; private set; }

    // The middle of each nest.
    public Vector2 HomeCenter { get; private set; }
    public Vector2 EnemyNestCenter { get; private set; }

    // Our push: Breakers on their way to (or at) the enemy nest, and where they are on average.
    public int OurPushBreakers { get; private set; }
    public Vector2 OurPushCenter { get; private set; }

    // An enemy push: enemy Breakers seen outside their own guard area within PushMemorySeconds, where they
    // are on average, their value plus the enemy fighters seen near them (in food), and how close they are
    // to our nest (0 at their nest, 1 at ours).
    public int PushBreakers { get; private set; }
    public Vector2 PushCenter { get; private set; }
    public float PushValue { get; private set; }
    public float PushCloseness { get; private set; }

    // Our ants on the job of stopping a push, in food.
    public float StopPushValue { get; private set; }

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

    // Enemy ants (not workers) seen within HomeDangerSeconds near our base: inside our guard area or up to
    // HomeDangerGap cells outside it, and not inside their own guard area. In food.
    public float HomeDangerValue { get; private set; }

    // Home danger as 0 to 1: their value near our base / our army, at most 1. Armies sitting at their own
    // base don't count.
    public float HomeDanger { get; private set; }

    // The enemy nest is known but hasn't been seen for RescoutSeconds, so it's time to look again.
    public bool RescoutNeeded { get; private set; }

    // The ants that have claimed the re-scout (going to look at the enemy nest again), at most MaxRescouts.
    // A claim lasts while the ant keeps exploring and a re-scout is still needed.
    private readonly HashSet<int> _rescouters = new();
    private int _maxRescouts;

    // A re-scout is needed and this ant has the job or there's a free place for it.
    public bool CanRescout(int antId) => RescoutNeeded && (_rescouters.Contains(antId) || _rescouters.Count < _maxRescouts);

    // Takes a re-scout place if one is free. Claims count at once, so two ants can't take the last place.
    public bool ClaimRescout(int antId)
    {
        if (!CanRescout(antId))
            return false;
        _rescouters.Add(antId);
        return true;
    }


    private readonly Queue<(int Tick, float Army, float AtTheirNest)> _forceSightings = new();

    private Vector2I? _forwardRally;
    private Vector2I? _watchSpot;

    public Blackboard(Team team) => Team = team;

    // Fighting strength, used by ants to judge a fight nearby. A Bomber only ever lands one hit.
    public static float Power(AntStats stats, float hp) => stats.Explodes ? stats.AntDamage : stats.AntDamage * hp;

    public void Update(Simulation sim)
    {
        ColonyKnowledge knowledge = sim.Knowledge(Team);
        Team enemyTeam = Simulation.Opponent(Team);
        HomePoint = sim.Map.Nests[Team][0];
        HomeCenter = Center(sim.Map.Nests[Team]);
        EnemyNestKnown = knowledge.EnemyNestKnown;
        EnemyNestCenter = EnemyNestKnown ? Center(sim.Map.Nests[enemyTeam]) : HomeCenter;
        bool staging = sim.Stance(Team) is Stance.Amass or Stance.Assault;
        if (EnemyNestKnown)
        {
            _forwardRally ??= ForwardPoint(sim, sim.Settings.RallyShare);
            _watchSpot ??= ForwardPoint(sim, sim.Settings.WatchShare);
        }
        RallyPoint = EnemyNestKnown && staging ? _forwardRally.Value : HomePoint;
        WatchPoint = EnemyNestKnown ? _watchSpot.Value : HomePoint;
        KnownFood = knowledge.Piles.Count;

        ThreatsAtHome = 0;
        ThreatValueAtHome = 0f;
        GroundThreatsAtHome = 0;
        GroundThreatValueAtHome = 0f;
        EnemyArmyValue = 0f;
        EnemyValueAtTheirNest = 0f;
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
                    if (!stats.Flies)
                    {
                        GroundThreatsAtHome++;
                        GroundThreatValueAtHome += stats.Cost;
                    }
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
        _maxRescouts = sim.Settings.MaxRescouts;
        if (RescoutNeeded)
            _rescouters.RemoveWhere(id => sim.AntById(id) is not { IsDead: false } a || a.Order.Role != Role.Explore);
        else
            _rescouters.Clear();

        MyArmyValue = 0f;
        MyAntiAir = 0;
        FightersValueAtHome = 0f;
        StrikeGroupValue = 0f;
        StrikeGroupBreakers = 0;
        MyWorkers = 0;
        MyBreakers = 0;
        MyAnts = 0;
        MyFlyers = 0;
        Watchers = 0;
        WatcherId = -1;
        StopPushValue = 0f;
        foreach (Ant ant in sim.Ants)
        {
            if (ant.Team != Team || ant.IsDead)
                continue;

            MyAnts++;

            AntStats stats = sim.Stats(ant);
            if (ant.Type == AntType.Worker)
                MyWorkers++;

            if (ant.Type == AntType.Breaker)
                MyBreakers++;
            if (ant.Type == AntType.Flyer)
                MyFlyers++;
            if (ant.Order.Role == Role.Watch)
            {
                Watchers++;
                if (WatcherId < 0 || ant.Id < WatcherId)
                    WatcherId = ant.Id;
            }
            if (ant.Order.Role == Role.StopPush)
                StopPushValue += stats.Cost;
            if (sim.Settings.IsRanged(ant.Type))
                MyAntiAir++;
            if (ant.Type != AntType.Worker)
                MyArmyValue += stats.Cost;

            if (stats.AntDamage > 0f && sim.DistanceFromNest(Team, ant.Position) <= sim.DefendLeash)
                FightersValueAtHome += stats.Cost;

            if (ant.Order.Role == Role.Rally && ant.Position.DistanceTo(RallyPoint) <= sim.Settings.StrikeGroupRadius)
            {
                StrikeGroupValue += stats.Cost;
                if (ant.Type == AntType.Breaker)
                    StrikeGroupBreakers++;
            }
        }

        ColonyScale = System.Math.Max(1f, MyAnts / sim.Settings.ColonyScaleReference);
        UpdatePushes(sim, knowledge, enemyTeam);
        WatchNeeded = EnemyNestKnown && WatchPoint != HomePoint && Watchers == 0;

        Danger = EnemyArmyRecent / System.Math.Max(MyArmyValue, 10f);
        int homeRecent = (int)(sim.Settings.HomeDangerSeconds * sim.Settings.TicksPerSecond);
        float homeReach = sim.DefendLeash + sim.Settings.HomeDangerGap;
        HomeDangerValue = knowledge.Enemies
            .Where(e => e.Type != AntType.Worker && sim.Tick - e.SeenTick <= homeRecent
                        && sim.DistanceFromNest(Team, e.Position) <= homeReach
                        && (!EnemyNestKnown || sim.DistanceFromNest(enemyTeam, e.Position) > sim.DefendLeash))
            .Sum(e => sim.Settings.Stats(e.Type).Cost);
        HomeDanger = System.Math.Min(1f, HomeDangerValue / System.Math.Max(MyArmyValue, 10f));
    }

    // Prevents two ants deciding on the same tick from both claiming the single lookout slot.
    public void ClaimWatcher(int antId)
    {
        Watchers++;
        WatchNeeded = false;
        if (WatcherId < 0 || antId < WatcherId)
            WatcherId = antId;
    }

    private void UpdatePushes(Simulation sim, ColonyKnowledge knowledge, Team enemyTeam)
    {
        // Ours: Breakers that have set off for the enemy nest.
        OurPushBreakers = 0;
        Vector2 sum = Vector2.Zero;
        foreach (Ant ant in sim.LivingAnts)
        {
            if (ant.Team == Team && !ant.IsDead && ant.Type == AntType.Breaker && ant.Order.Role == Role.AttackNest)
            {
                OurPushBreakers++;
                sum += ant.Position;
            }
        }
        OurPushCenter = OurPushBreakers > 0 ? sum / OurPushBreakers : HomeCenter;

        // Theirs: enemy Breakers seen recently outside their own guard area (if their nest is known).
        int recent = (int)(sim.Settings.PushMemorySeconds * sim.Settings.TicksPerSecond);
        var breakers = knowledge.Enemies
            .Where(e => e.Type == AntType.Breaker && sim.Tick - e.SeenTick <= recent
                        && (!EnemyNestKnown || sim.DistanceFromNest(enemyTeam, e.Position) > sim.DefendLeash))
            .ToList();
        PushBreakers = breakers.Count;
        PushValue = 0f;
        PushCloseness = 0f;
        if (PushBreakers == 0)
        {
            PushCenter = EnemyNestCenter;
            return;
        }

        PushCenter = breakers.Aggregate(Vector2.Zero, (s, e) => s + e.Position) / PushBreakers;
        PushValue = knowledge.Enemies
            .Where(e => e.Type != AntType.Worker && sim.Tick - e.SeenTick <= recent
                        && (e.Type == AntType.Breaker ? breakers.Contains(e) : e.Position.DistanceTo(PushCenter) <= sim.Settings.EscortRadius))
            .Sum(e => sim.Settings.Stats(e.Type).Cost);
        float between = EnemyNestKnown
            ? HomeCenter.DistanceTo(EnemyNestCenter)
            : System.Math.Max(sim.Map.Width, sim.Map.Height) * 0.6f;
        PushCloseness = between <= 0f ? 1f : System.Math.Clamp(1f - sim.DistanceFromNest(Team, PushCenter) / between, 0f, 1f);
    }

    // On the line between the nests: StagingGap outside the enemy guard area, but no farther from home than
    // this share of the way, on a walkable cell our ground ants can reach. Our nest if the nests are too
    // close for that.
    private Vector2I ForwardPoint(Simulation sim, float share)
    {
        float between = HomeCenter.DistanceTo(EnemyNestCenter);
        float fromHome = System.Math.Min(between * share, between - (sim.DefendLeash + sim.Settings.StagingGap));
        if (fromHome <= sim.DefendLeash)
            return HomePoint;

        Vector2 point = HomeCenter + (EnemyNestCenter - HomeCenter).Normalized() * fromHome;
        Vector2I cell = sim.Pathfinder.NearestWalkable(point);
        return float.IsPositiveInfinity(sim.Pathfinder.TravelCost(cell, HomePoint)) ? HomePoint : cell;
    }

    private static Vector2 Center(IReadOnlyList<Vector2I> cells) =>
        cells.Aggregate(Vector2.Zero, (s, c) => s + (Vector2)c) / cells.Count;
}
