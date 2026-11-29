using Godot;

namespace AntFarmer.Sim;

/// <summary>Attack enemies that enter the home area, then return to the nest.</summary>
public static class DefendBehavior
{
    public static void Update(Ant ant, Simulation sim)
    {
        float leash = sim.DefendLeash;
        bool InHomeArea(Vector2 point) => sim.DistanceFromNest(ant.Team, point) <= leash;

        Vector2I post = sim.Map.Nests[ant.Team][0];

        // Keep chasing the current target until it dies, stops being a valid target, or leaves the area.
        Ant target = Combat.KeepOrPick(sim, ant, current => InHomeArea(current.PreviousPosition),
            () => Combat.BestTarget(sim, ant, ant.PreviousPosition, filter: other => InHomeArea(other.PreviousPosition)));

        if (target != null)
            Combat.ChaseAndBite(ant, target, sim);
        else
            ant.GoTo(post, sim.PathfinderFor(ant));
    }
}
