using System.Linq;
using Godot;

namespace AntFarmer.Sim;

/// <summary>
/// Hunt enemy ants anywhere: the ordered one, or the nearest one in sight. With none in sight, go to where
/// an enemy was last seen, or scout for one.
/// </summary>
public static class InterceptBehavior
{
    public static void Update(Ant ant, Simulation sim)
    {
        Ant target = null;

        if (ant.Order.TargetAntId is int id)
        {
            Ant ordered = sim.AntById(id);
            if (ordered != null && sim.CanAttack(ant, ordered))
                target = ordered;
        }

        // Stick with the current target rather than switching whenever another gets closer.
        target ??= ant.ChaseTarget is { IsDead: false } current && sim.CanAttack(ant, current)
            ? current
            : Combat.NearestTarget(sim, ant, ant.PreviousPosition);

        ant.ChaseTarget = target;

        if (target != null)
        {
            Combat.ChaseAndBite(ant, target, sim);
            return;
        }

        if (LastSeenPrey(ant, sim) is Vector2I lastSeen)
            ant.GoTo(lastSeen, sim.PathfinderFor(ant));
        else
            ExploreBehavior.Update(ant, sim);
    }

    // The closest remembered enemy this ant could attack, if any.
    private static Vector2I? LastSeenPrey(Ant ant, Simulation sim)
    {
        bool ranged = sim.Settings.IsRanged(ant.Type);
        Pathfinder pathfinder = sim.PathfinderFor(ant);
        var prey = sim.Knowledge(ant.Team).Enemies
            .Where(e => ranged || !sim.Settings.Stats(e.Type).Flies)
            .Where(e => pathfinder.IsWalkable(e.Cell))
            .OrderBy(e => ant.PreviousPosition.DistanceSquaredTo(e.Position))
            .ThenBy(e => e.Id)
            .Select(e => (Vector2I?)e.Cell)
            .FirstOrDefault();

        // Already there and nothing in sight: the memory is stale, so scout instead.
        return prey == ant.Cell ? null : prey;
    }
}
