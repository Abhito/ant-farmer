using System.Collections.Generic;
using System.Linq;

namespace AntFarmer.Sim.Ai;

/// <summary>
/// A fixed build order and attack plan that never adapts. Builds workers up to a target (replacing
/// any that die), then repeats a build pattern. Breakers wait at home until an attack starts.
/// </summary>
public class ScriptedController : ITeamController
{
    public string Name { get; }

    public int Workers { get; init; } = 6;

    // Built in a loop once the worker target is met.
    public AntType[] Pattern { get; init; } = { AntType.Soldier, AntType.Breaker };

    // Waiting breakers needed to send them all. 0 means never attack this way.
    public int AttackGroup { get; init; } = 3;

    // From this time on, every breaker attacks as soon as it's built. Infinity means never.
    public float AllOutAfterSeconds { get; init; } = float.PositiveInfinity;

    // If true, soldiers hunt the nearest enemy while an attack is under way. Otherwise they always guard.
    public bool SoldiersJoinAttacks { get; init; }

    private int _patternIndex;

    public ScriptedController(string name) => Name = name;

    public static ScriptedController Baseline() => new("Baseline");

    public static ScriptedController Rush() => new("Rush")
    {
        Workers = 3,
        Pattern = new[] { AntType.Breaker, AntType.Soldier },
        AttackGroup = 2,
        SoldiersJoinAttacks = true,
    };

    public static ScriptedController Economy() => new("Economy")
    {
        Workers = 10,
        AttackGroup = 6,
    };

    public static ScriptedController Turtle() => new("Turtle")
    {
        Pattern = new[] { AntType.Soldier, AntType.Soldier, AntType.Breaker },
        AttackGroup = 0,
        AllOutAfterSeconds = 200f,
        SoldiersJoinAttacks = true,
    };

    public TeamOrders Decide(WorldSnapshot world)
    {
        var orders = new TeamOrders();
        List<AntInfo> alive = world.MyAnts.Where(a => !a.Dead).ToList();

        Build(world, alive, orders);

        List<AntInfo> waiting = alive.Where(a => a.Type == AntType.Breaker && a.Order?.Role == Role.Rally).ToList();
        bool allOut = world.ElapsedSeconds >= AllOutAfterSeconds;
        bool sendWaiting = allOut || (AttackGroup > 0 && waiting.Count >= AttackGroup);
        bool attackUnderWay = sendWaiting || alive.Any(a => a.Type == AntType.Breaker && a.Order?.Role == Role.AttackNest);
        string reason = allOut ? "all-out attack" : $"{waiting.Count} breakers ready";

        foreach (AntInfo ant in alive)
        {
            RoleOrder order = ant.Type switch
            {
                AntType.Soldier when SoldiersJoinAttacks && attackUnderWay => RoleOrder.Intercept(),
                AntType.Soldier => RoleOrder.Defend(),
                AntType.Breaker when ant.Order?.Role == Role.AttackNest || sendWaiting => RoleOrder.AttackNest(),
                AntType.Breaker => RoleOrder.Rally(),
                _ => RoleOrder.Gather(),
            };

            if (order != ant.Order)
                orders.Commands.Add(new AntCommand(ant.Id, order, order.Role == Role.Gather ? null : reason));
        }

        return orders;
    }

    // One ant in the queue at a time. Saves up when the next one costs more than we have.
    private void Build(WorldSnapshot world, List<AntInfo> alive, TeamOrders orders)
    {
        if (world.MyBuildQueue.Count > 0 || world.MyPopulation >= world.Settings.PopulationCap)
            return;

        bool needWorker = alive.Count(a => a.Type == AntType.Worker) < Workers;
        AntType next = needWorker ? AntType.Worker : Pattern[_patternIndex % Pattern.Length];
        if (world.MyFood < world.Settings.Stats(next).Cost)
            return;

        orders.Builds.Add(new BuildRequest(next));
        if (!needWorker)
            _patternIndex++;
    }
}
