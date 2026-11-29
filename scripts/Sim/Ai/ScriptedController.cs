using System.Linq;

namespace AntFarmer.Sim.Ai;

/// <summary>
/// A scripted commander: a fixed build plan and fixed stance timings that never adapt. It steers its ants
/// only through the stance, like the learning Commander, so both play with the same ant AI.
///
/// It scouts first (Explore until the enemy nest is found), then holds its base stance. Once it has
/// AttackWith Breakers it stages them at the rally point (Amass) until AttackWith of them are in the strike
/// group, or for at most StageSeconds, then attacks (Assault) until that push is over, and goes back to the
/// base stance. While attacking it builds no more Breakers, so none follow alone (except in the all-out
/// attack, which keeps sending them). Like the Commander, it drops everything to defend when enemies at its
/// nest outmatch its fighters there (but, unlike the Commander, it keeps to its build plan).
/// Builds Workers up to a target (replacing any that die), then repeats a build pattern.
/// </summary>
public class ScriptedController : ITeamController
{
    public string Name { get; }

    public int Workers { get; init; } = 8;

    // Built in a loop once the worker target is met.
    public AntType[] Pattern { get; init; } = { AntType.Soldier, AntType.Breaker };

    // The stance it holds between attacks.
    public Stance BaseStance { get; init; } = Stance.Expand;

    // Breakers needed to start an attack. 0 means never attack this way.
    public int AttackWith { get; init; } = 3;

    // The longest it waits at the rally point for its Breakers before attacking anyway.
    public float StageSeconds { get; init; } = 20f;

    // After an attack whose Breakers never set off (stuck, or unable to reach the rally point), it holds its
    // base stance at least this long before staging again, rather than going straight back to Amass.
    public float RestageWaitSeconds { get; init; } = 20f;

    // From this time on, it stays in Assault for good. Infinity means never.
    public float AllOutAfterSeconds { get; init; } = float.PositiveInfinity;

    private enum Phase { Holding, Staging, Pushing }

    private int _patternIndex;
    private Phase _phase = Phase.Holding;
    private float _phaseStart;
    private bool _pushStarted;
    private float _noStagingBefore;

    public ScriptedController(string name) => Name = name;

    public static ScriptedController Baseline() => new("Baseline");

    public static ScriptedController Rush() => new("Rush")
    {
        Workers = 5,
        Pattern = new[] { AntType.Breaker, AntType.Soldier, AntType.Generalist },
        AttackWith = 3,
    };

    public static ScriptedController Economy() => new("Economy")
    {
        Workers = 12,
        Pattern = new[] { AntType.Generalist, AntType.Soldier, AntType.Breaker },
        AttackWith = 4,
    };

    public static ScriptedController Turtle() => new("Turtle")
    {
        Pattern = new[] { AntType.Soldier, AntType.Soldier, AntType.Breaker },
        BaseStance = Stance.Defend,
        AttackWith = 4,
        AllOutAfterSeconds = 400f,
    };

    public static ScriptedController Raider() => new("Raider")
    {
        Pattern = new[] { AntType.Flyer, AntType.Soldier, AntType.Flyer, AntType.Breaker },
        BaseStance = Stance.Raid,
        AttackWith = 3,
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
        Blackboard board = world.Board;

        // Noted here, before the emergency check, so a push that sets off during an emergency still counts.
        if (_phase == Phase.Pushing && board.OurPushBreakers > 0)
            _pushStarted = true;

        // An emergency comes first, even before the enemy nest is found. It interrupts staging, or an attack
        // whose Breakers haven't set off yet: the strike group breaks up, so start over.
        if (board.Emergency)
        {
            if (_phase == Phase.Staging || (_phase == Phase.Pushing && !_pushStarted))
                Enter(Phase.Holding, world.ElapsedSeconds);
            return (Stance.Defend, $"emergency: enemy worth {board.ThreatValueAtHome:0} at our nest, our fighters there {board.FightersValueAtHome:0}");
        }

        if (!world.EnemyNestKnown)
            return (Stance.Explore, "scouting for the enemy nest");

        if (world.ElapsedSeconds >= AllOutAfterSeconds)
            return (Stance.Assault, $"all-out attack after {AllOutAfterSeconds:0} s");

        float now = world.ElapsedSeconds;
        int breakers = world.MyLiving(AntType.Breaker);
        switch (_phase)
        {
            case Phase.Holding when AttackWith > 0 && breakers >= AttackWith && now >= _noStagingBefore:
                Enter(Phase.Staging, now);
                break;
            // Every Breaker died while staging: nothing to attack with.
            case Phase.Staging when breakers == 0:
                Enter(Phase.Holding, now);
                break;
            case Phase.Staging when board.StrikeGroupBreakers >= AttackWith || now - _phaseStart >= StageSeconds:
                Enter(Phase.Pushing, now);
                break;
            case Phase.Pushing:
                // The push is over (its Breakers are dead or the nest broke), or we have no Breakers left.
                if ((_pushStarted && board.OurPushBreakers == 0) || breakers == 0)
                {
                    Enter(Phase.Holding, now);
                }
                // No Breaker has set off within StageSeconds: they're stuck or can't reach the rally point.
                // Hold for a while before trying again, so the base stance gets its turn.
                else if (!_pushStarted && now - _phaseStart >= StageSeconds)
                {
                    Enter(Phase.Holding, now);
                    _noStagingBefore = now + RestageWaitSeconds;
                }
                break;
        }

        return _phase switch
        {
            Phase.Staging => (Stance.Amass, $"{board.StrikeGroupBreakers}/{AttackWith} breakers at the rally point"),
            Phase.Pushing => (Stance.Assault, $"{breakers} breakers attacking"),
            _ => (BaseStance, AttackWith > 0 ? $"{breakers}/{AttackWith} breakers ready" : "holding"),
        };
    }

    private void Enter(Phase phase, float now)
    {
        _phase = phase;
        _phaseStart = now;
        _pushStarted = false;
    }

    // One ant in the queue at a time. Saves up when the next one costs more than we have.
    private void Build(WorldSnapshot world, TeamOrders orders)
    {
        if (world.MyBuildQueue.Count > 0 || world.MyPopulation >= world.Settings.PopulationCap)
            return;

        // While attacking, skip Breakers in the pattern: they would follow the push alone. This starts as
        // soon as the attack is ordered, before the first Breaker has set off. Not during the all-out attack,
        // which keeps sending Breakers.
        bool holdBreakers = _phase == Phase.Pushing && world.ElapsedSeconds < AllOutAfterSeconds;
        if (holdBreakers)
            for (int i = 0; i < Pattern.Length && Pattern[_patternIndex % Pattern.Length] == AntType.Breaker; i++)
                _patternIndex++;

        // Counted from the snapshot, not the board, which doesn't have an ant built this tick yet.
        bool needWorker = world.MyLiving(AntType.Worker) < Workers;
        AntType next = needWorker ? AntType.Worker : Pattern[_patternIndex % Pattern.Length];
        if (next == AntType.Breaker && holdBreakers)
            return;
        if (world.MyFood < world.Settings.Stats(next).Cost)
            return;

        orders.Builds.Add(new BuildRequest(next, needWorker ? $"workers up to {Workers}" : "build pattern"));
        if (!needWorker)
            _patternIndex++;
    }
}
