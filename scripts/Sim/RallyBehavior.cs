using Godot;

namespace AntFarmer.Sim;

/// <summary>Walk to the rally spot (or the nest) and wait there. Rallying ants don't fight.</summary>
public static class RallyBehavior
{
    public static void Update(Ant ant, Simulation sim)
    {
        Vector2I spot = ant.Order.Post ?? sim.Map.Nests[ant.Team][0];
        if (ant.Cell != spot || !ant.Arrived)
            ant.GoTo(spot, sim.PathfinderFor(ant));
    }
}
