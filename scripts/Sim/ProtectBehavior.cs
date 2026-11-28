using Godot;

namespace AntFarmer.Sim;

/// <summary>
/// Protect the gatherers where they're being raided: go to the spot where our last Worker was killed away
/// from home, and fight enemies that come within reach of it.
/// </summary>
public static class ProtectBehavior
{
    public const float Radius = 8f;

    public static void Update(Ant ant, Simulation sim)
    {
        Blackboard board = sim.Blackboard(ant.Team);
        Vector2I spot = board.RaidedSpot ?? sim.Map.Nests[ant.Team][0];
        Pathfinder pathfinder = sim.PathfinderFor(ant);

        bool NearSpot(Vector2 point) => point.DistanceTo(spot) <= Radius;

        Ant target = ant.ChaseTarget;
        if (target == null || target.IsDead || !sim.CanAttack(ant, target) || !NearSpot(target.PreviousPosition))
            target = Combat.NearestEnemy(sim, ant.Team, ant.PreviousPosition,
                filter: other => sim.CanAttack(ant, other) && NearSpot(other.PreviousPosition));

        ant.ChaseTarget = target;
        if (target != null)
            Combat.ChaseAndBite(ant, target, sim);
        else if (pathfinder.IsWalkable(spot))
            ant.GoTo(spot, pathfinder);
    }
}
