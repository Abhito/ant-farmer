namespace AntFarmer.Sim.Ai;

/// <summary>
/// Holds a stance set by hand and builds a fixed repeating mix. For trying out the ant AI before the
/// commander decides the stance itself.
/// </summary>
public class ManualController : ITeamController
{
    public Stance Stance { get; set; } = Stance.Expand;

    public AntType[] Pattern { get; init; } =
        { AntType.Worker, AntType.Worker, AntType.Soldier, AntType.Generalist, AntType.Flyer, AntType.Breaker };

    private int _next;

    public string Name => $"Manual {Stance}";

    public TeamOrders Decide(WorldSnapshot world)
    {
        var orders = new TeamOrders { Stance = Stance, StanceReason = "set by hand" };

        // One ant in the queue at a time; save up for the next one in the pattern.
        if (world.MyBuildQueue.Count == 0 && world.MyPopulation < world.Settings.PopulationCap)
        {
            AntType type = Pattern[_next % Pattern.Length];
            if (world.MyFood >= world.Settings.Stats(type).Cost)
            {
                orders.Builds.Add(new BuildRequest(type, "manual pattern"));
                _next++;
            }
        }

        return orders;
    }
}
