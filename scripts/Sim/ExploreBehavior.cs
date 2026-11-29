using Godot;

namespace AntFarmer.Sim;

/// <summary>
/// Head for the nearest unexplored area, spreading out from other explorers. When the colony wants to look
/// at the enemy nest again, up to MaxRescouts explorers claim the job and go there instead.
/// </summary>
public static class ExploreBehavior
{
    public static void Update(Ant ant, Simulation sim)
    {
        ColonyKnowledge knowledge = sim.Knowledge(ant.Team);
        Pathfinder pathfinder = sim.PathfinderFor(ant);

        // Only real explorers take the re-scout. Other jobs fall back to exploring when they have nothing to
        // do, and must not take (and then lose) a place.
        if (ant.Order.Role == Role.Explore && sim.Blackboard(ant.Team).ClaimRescout(ant.Id))
        {
            ant.HeadForAny(sim.Map.Nests[Simulation.Opponent(ant.Team)], pathfinder);
            return;
        }

        // Pick a new spot once the current one has been seen (usually from a distance).
        if (ant.ExploreTarget is not Vector2I target || knowledge.IsExplored(target))
        {
            ant.ExploreTarget = knowledge.FindExploreTarget(ant, pathfinder, sim.Settings.ExploreSpacing);
            if (ant.ExploreTarget is not Vector2I next)
            {
                ant.Stop();
                return;
            }
            target = next;
        }

        ant.GoTo(target, pathfinder);
    }
}
