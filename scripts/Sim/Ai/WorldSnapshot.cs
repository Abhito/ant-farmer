using System.Collections.Generic;
using System.Linq;
using Godot;

namespace AntFarmer.Sim.Ai;

/// <summary>
/// What an AI knows about one ant. Order and Kills are only filled in for its own ants. For an enemy,
/// Visible says whether we see it right now; if not, the rest is where and how we last saw it.
/// </summary>
public readonly record struct AntInfo(int Id, AntType Type, float Hp, Vector2 Position, Vector2I Cell, bool Carrying,
    bool Dead, Role Role, RoleOrder? Order, int Kills = 0, bool Visible = true, float SecondsSinceSeen = 0f);

// RegrowSecondsLeft is 0 unless the pile is empty and waiting to refill.
public readonly record struct FoodInfo(int Id, Vector2I Cell, int Amount, int StartAmount, float RegrowSecondsLeft);

/// <summary>
/// Everything one side's AI knows, as of the start of the tick. For MatchOver, the counters, nest HP and
/// blackboard are from the end of the last tick, but ant positions and carrying are still its start. Read-only. Under fog of war, enemy ants,
/// food piles and the enemy nest are only what this side has seen (see ColonyKnowledge).
/// The enemy's food bank, build queue and deliveries are hidden.
/// </summary>
public class WorldSnapshot
{
    public Team Team { get; private init; }
    public Team Enemy => Team == Team.Red ? Team.Blue : Team.Red;

    public float ElapsedSeconds { get; private init; }
    public float RemainingSeconds { get; private init; }

    public float MyNestHp { get; private init; }

    // As last seen. Full until we've seen the enemy nest.
    public float EnemyNestHp { get; private init; }

    public bool EnemyNestKnown { get; private init; }

    // Share of the walkable map our ants have seen.
    public float ExploredFraction { get; private init; }

    public int MyFood { get; private init; }
    public IReadOnlyList<AntType> MyBuildQueue { get; private init; }
    public float MyBuildSecondsLeft { get; private init; }

    // Living ants plus queued ones, which can't go over Settings.PopulationCap.
    public int MyPopulation { get; private init; }

    public int MyDeliveries { get; private init; }

    public int MyKills { get; private init; }

    // What the enemy ants we killed had cost, and what our dead ants had cost.
    public int MyKillValue { get; private init; }

    // Enemy Workers we've killed.
    public int MyWorkerKills { get; private init; }
    public int MyLossValue { get; private init; }

    // This side's blackboard: facts worked out from what it knows.
    public Blackboard Board { get; private init; }

    public Stance Stance { get; private init; }

    public IReadOnlyList<AntInfo> MyAnts { get; private init; }

    // How many of our living ants are of this type, counting one built this tick. The board's counts are
    // from the end of the last tick, before this tick's builds came out.
    public int MyLiving(AntType type) => MyAnts.Count(a => !a.Dead && a.Type == type);

    // Enemies we see now or remember.
    public IReadOnlyList<AntInfo> EnemyAnts { get; private init; }

    // Piles we've found, as last seen, including empty ones that are regrowing.
    public IReadOnlyList<FoodInfo> Food { get; private init; }

    public IReadOnlyList<Vector2I> MyNest { get; private init; }

    // Empty until we've found the enemy nest.
    public IReadOnlyList<Vector2I> EnemyNest { get; private init; }

    public MatchSettings Settings { get; private init; }

    // How far guarding soldiers may go from their nest this match (rolled from the seed).
    public float DefendLeash { get; private init; }

    private ColonyKnowledge _knowledge;

    public bool IsExplored(Vector2I cell) => _knowledge.IsExplored(cell);

    public static WorldSnapshot Capture(Simulation sim, Team team)
    {
        Team enemy = Simulation.Opponent(team);
        ColonyKnowledge knowledge = sim.Knowledge(team);
        int tps = sim.Settings.TicksPerSecond;

        return new WorldSnapshot
        {
            Team = team,
            ElapsedSeconds = sim.ElapsedSeconds,
            RemainingSeconds = sim.RemainingSeconds,
            MyNestHp = sim.NestHp[team],
            EnemyNestHp = knowledge.EnemyNestHp,
            EnemyNestKnown = knowledge.EnemyNestKnown,
            ExploredFraction = knowledge.ExploredFraction,
            MyFood = sim.FoodBank[team],
            MyBuildQueue = sim.BuildQueue(team).ToList(),
            MyBuildSecondsLeft = sim.BuildSecondsLeft(team),
            MyPopulation = sim.Population(team),
            MyDeliveries = sim.Deliveries[team],
            MyKills = sim.Kills[team],
            MyKillValue = sim.KillValue[team],
            MyWorkerKills = sim.WorkerKills[team],
            MyLossValue = sim.Ants.Where(a => a.Team == team && a.IsDead).Sum(a => sim.Stats(a).Cost),
            Board = sim.Blackboard(team),
            Stance = sim.Stance(team),
            MyAnts = sim.Ants.Where(a => a.Team == team).Select(a => Describe(a, true)).ToList(),
            EnemyAnts = knowledge.Enemies
                .OrderBy(e => e.Id)
                .Select(e => new AntInfo(e.Id, e.Type, e.Hp, e.Position, e.Cell, e.Carrying, false,
                    AntTypes.DefaultOrder(e.Type).Role, null, 0, knowledge.IsVisible(e.Id),
                    knowledge.SecondsSinceSeen(e, tps)))
                .ToList(),
            Food = knowledge.Piles
                .OrderBy(p => p.Id)
                .Select(p => new FoodInfo(p.Id, p.Cell, p.Amount, p.StartAmount,
                    System.Math.Max(0, p.RegrowTicksLeft - (sim.Tick - p.SeenTick)) / (float)tps))
                .ToList(),
            MyNest = sim.Map.Nests[team],
            EnemyNest = knowledge.EnemyNestKnown ? sim.Map.Nests[enemy] : new List<Vector2I>(),
            Settings = sim.Settings,
            DefendLeash = sim.DefendLeash,
            _knowledge = knowledge,
        };
    }

    private static AntInfo Describe(Ant ant, bool own) =>
        new(ant.Id, ant.Type, ant.Hp, ant.PreviousPosition, ant.PreviousCell, ant.WasCarrying, ant.IsDead,
            ant.Order.Role, own ? ant.Order : null, own ? ant.Kills : 0);
}
