using System.Collections.Generic;
using System.Linq;
using Godot;

namespace AntFarmer.Sim.Ai;

/// <summary>What an AI knows about one ant. Order and Kills are only filled in for its own ants.</summary>
public readonly record struct AntInfo(int Id, AntType Type, float Hp, Vector2 Position, Vector2I Cell, bool Carrying,
    bool Dead, Role Role, RoleOrder? Order, int Kills = 0);

// RegrowSecondsLeft is 0 unless the pile is empty and waiting to refill.
public readonly record struct FoodInfo(int Id, Vector2I Cell, int Amount, int StartAmount, float RegrowSecondsLeft);

/// <summary>
/// Everything one side's AI can see, as of the start of the tick. Read-only.
/// The enemy's food bank and build queue are hidden.
/// </summary>
public class WorldSnapshot
{
    public Team Team { get; private init; }
    public Team Enemy => Team == Team.Red ? Team.Blue : Team.Red;

    public float ElapsedSeconds { get; private init; }
    public float RemainingSeconds { get; private init; }

    public float MyNestHp { get; private init; }
    public float EnemyNestHp { get; private init; }

    public int MyFood { get; private init; }
    public IReadOnlyList<AntType> MyBuildQueue { get; private init; }
    public float MyBuildSecondsLeft { get; private init; }

    // Living ants plus queued ones, which can't go over Settings.PopulationCap.
    public int MyPopulation { get; private init; }

    public int MyDeliveries { get; private init; }
    public int EnemyDeliveries { get; private init; }

    public int MyKills { get; private init; }
    public int EnemyKills { get; private init; }

    public IReadOnlyList<AntInfo> MyAnts { get; private init; }
    public IReadOnlyList<AntInfo> EnemyAnts { get; private init; }

    // Every pile, including empty ones that are regrowing.
    public IReadOnlyList<FoodInfo> Food { get; private init; }

    public IReadOnlyList<Vector2I> MyNest { get; private init; }
    public IReadOnlyList<Vector2I> EnemyNest { get; private init; }

    public MapData Map { get; private init; }
    public MatchSettings Settings { get; private init; }

    // How far guarding soldiers may go from their nest this match (rolled from the seed).
    public float DefendLeash { get; private init; }

    private Pathfinder _pathfinder;
    private readonly Dictionary<(Vector2I, Vector2I), float> _pathCosts = new();

    public int ScoreDifference => MyDeliveries - EnemyDeliveries;
    public int MyCarriers => MyAnts.Count(a => a.Carrying);
    public int EnemyCarriers => EnemyAnts.Count(a => a.Carrying);

    /// <summary>Walking cost between two cells, cached. Infinity if there is no path.</summary>
    public float PathCost(Vector2I from, Vector2I to)
    {
        if (from == to)
            return 0f;

        if (!_pathCosts.TryGetValue((from, to), out float cost))
        {
            cost = _pathfinder.TravelCost(from, to);
            _pathCosts[(from, to)] = cost;
        }

        return cost;
    }

    public float CostHome(AntInfo ant) => MyNest.Min(cell => PathCost(ant.Cell, cell));

    public float DistanceFromMyNest(Vector2 point) => MyNest.Min(cell => point.DistanceTo(cell));

    public static WorldSnapshot Capture(Simulation sim, Team team)
    {
        Team enemy = Simulation.Opponent(team);

        return new WorldSnapshot
        {
            Team = team,
            ElapsedSeconds = sim.ElapsedSeconds,
            RemainingSeconds = sim.RemainingSeconds,
            MyNestHp = sim.NestHp[team],
            EnemyNestHp = sim.NestHp[enemy],
            MyFood = sim.FoodBank[team],
            MyBuildQueue = sim.BuildQueue(team).ToList(),
            MyBuildSecondsLeft = sim.BuildSecondsLeft(team),
            MyPopulation = sim.Population(team),
            MyDeliveries = sim.Deliveries[team],
            EnemyDeliveries = sim.Deliveries[enemy],
            MyKills = sim.Kills[team],
            EnemyKills = sim.Kills[enemy],
            MyAnts = sim.Ants.Where(a => a.Team == team).Select(a => Describe(a, true)).ToList(),
            EnemyAnts = sim.Ants.Where(a => a.Team == enemy).Select(a => Describe(a, false)).ToList(),
            Food = sim.Food
                .Select(f => new FoodInfo(f.Id, f.Cell, f.Amount, f.StartAmount,
                    f.RegrowTicksLeft / (float)sim.Settings.TicksPerSecond))
                .ToList(),
            MyNest = sim.Map.Nests[team],
            EnemyNest = sim.Map.Nests[enemy],
            Map = sim.Map,
            Settings = sim.Settings,
            DefendLeash = sim.DefendLeash,
            _pathfinder = sim.Pathfinder,
        };
    }

    private static AntInfo Describe(Ant ant, bool own) =>
        new(ant.Id, ant.Type, ant.Hp, ant.PreviousPosition, ant.PreviousCell, ant.WasCarrying, ant.IsDead,
            ant.Order.Role, own ? ant.Order : null, own ? ant.Kills : 0);
}
