namespace AntFarmer.Sim;

/// <summary>
/// Keep watch on the route between the nests, at the staging point just outside the enemy's sight, so an
/// enemy push is seen as soon as it leaves their base. The lookout doesn't fight; it runs if outmatched
/// (its Flee score handles that).
/// </summary>
public static class WatchBehavior
{
    public static void Update(Ant ant, Simulation sim)
    {
        Blackboard board = sim.Blackboard(ant.Team);
        ant.ChaseTarget = null;
        if (ant.Cell != board.WatchPoint || !ant.Arrived)
            ant.GoTo(board.WatchPoint, sim.PathfinderFor(ant));
    }
}
