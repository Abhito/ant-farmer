using System.Linq;

namespace AntFarmer.Sim.Ai;

/// <summary>
/// A scripted commander: a fixed build plan and fixed stance timings that never adapt. It steers its ants
/// only through the stance, like the learning Commander, so both play with the same ant AI.
///
/// It scouts first (Explore until the enemy nest is found), then holds its base stance. When enough
/// Breakers are ready it switches to Assault, and goes back to the base stance once they're all dead.
/// Builds Workers up to a target (replacing any that die), then repeats a build pattern.
/// </summary>
public class ScriptedController : ITeamController
{
    public string Name { get; }

    public int Workers { get; init; } = 6;

    // Built in a loop once the worker target is met.
    public AntType[] Pattern { get; init; } = { AntType.Soldier, AntType.Breaker };

    // The stance it holds between attacks.
    public Stance BaseStance { get; init; } = Stance.Expand;

    // Breakers needed to start an Assault. 0 means never attack this way.
    public int AttackWith { get; init; } = 3;

    // From this time on, it stays in Assault for good. Infinity means never.
    public float AllOutAfterSeconds { get; init; } = float.PositiveInfinity;

    private int _patternIndex;
    private bool _attacking;

    public ScriptedController(string name) => Name = name;

    public static ScriptedController Baseline() => new("Baseline");

    public static ScriptedController Rush() => new("Rush")
    {
        Workers = 3,
        Pattern = new[] { AntType.Breaker, AntType.Generalist },
        AttackWith = 2,
    };

    public static ScriptedController Economy() => new("Economy")
    {
        Workers = 10,
        Pattern = new[] { AntType.Generalist, AntType.Soldier, AntType.Breaker },
        AttackWith = 6,
    };

    public static ScriptedController Turtle() => new("Turtle")
    {
        Pattern = new[] { AntType.Soldier, AntType.Soldier, AntType.Breaker },
        BaseStance = Stance.Defend,
        AttackWith = 0,
        AllOutAfterSeconds = 400f,
    };

    public static ScriptedController Raider() => new("Raider")
    {
        Pattern = new[] { AntType.Flyer, AntType.Soldier },
        BaseStance = Stance.Raid,
        AttackWith = 0,
    };

    public TeamOrders Decide(WorldSnapshot world)
    {
        var orders = new TeamOrders();
        (orders.Stance, orders.StanceReason) = ChooseStance(world);
        Build(world, orders);
        return orders;
    }

    private (Stance, string) ChooseStance(WorldSnapshot world)
    {
        if (!world.EnemyNestKnown)
            return (Stance.Explore, "scouting for the enemy nest");

        if (world.ElapsedSeconds >= AllOutAfterSeconds)
            return (Stance.Assault, $"all-out attack after {AllOutAfterSeconds:0} s");

        int breakers = world.Board.MyBreakers;
        if (_attacking && breakers == 0)
            _attacking = false;
        else if (!_attacking && AttackWith > 0 && breakers >= AttackWith)
            _attacking = true;

        return _attacking
            ? (Stance.Assault, $"{breakers} breakers attacking")
            : (BaseStance, AttackWith > 0 ? $"{breakers}/{AttackWith} breakers ready" : "holding");
    }

    // One ant in the queue at a time. Saves up when the next one costs more than we have.
    private void Build(WorldSnapshot world, TeamOrders orders)
    {
        if (world.MyBuildQueue.Count > 0 || world.MyPopulation >= world.Settings.PopulationCap)
            return;

        bool needWorker = world.MyAnts.Count(a => !a.Dead && a.Type == AntType.Worker) < Workers;
        AntType next = needWorker ? AntType.Worker : Pattern[_patternIndex % Pattern.Length];
        if (world.MyFood < world.Settings.Stats(next).Cost)
            return;

        orders.Builds.Add(new BuildRequest(next, needWorker ? $"workers up to {Workers}" : "build pattern"));
        if (!needWorker)
            _patternIndex++;
    }
}
