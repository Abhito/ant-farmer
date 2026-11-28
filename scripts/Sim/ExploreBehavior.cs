using Godot;

namespace AntFarmer.Sim;

/// <summary>
/// Head for the nearest unexplored area, spreading out from other explorers. When the colony wants to look
/// at the enemy nest again, go there instead.
/// </summary>
public static class ExploreBehavior
{
    public static void Update(Ant ant, Simulation sim)
    {
        ColonyKnowledge knowledge = sim.Knowledge(ant.Team);
        Pathfinder pathfinder = sim.PathfinderFor(ant);

        if (sim.Blackboard(ant.Team).RescoutNeeded)
        {
            var nest = sim.Map.Nests[Simulation.Opponent(ant.Team)];
            if (ant.Destination is not Vector2I goal || !nest.Contains(goal))
                ant.GoTo(pathfinder.NearestCell(ant.Cell, nest), pathfinder);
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
