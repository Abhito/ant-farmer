using System.Linq;
using Godot;

namespace AntFarmer.Sim;

/// <summary>
/// Meet an enemy push in the field, as a group rather than one at a time. The ants gather at a meeting spot
/// in front of the enemy Breakers (between them and our nest; it moves back as the push advances) and only
/// fight what comes into range while they wait. Once the group there is worth StopPushReadyShare of the
/// push, everyone on the job has arrived, or the Breakers reach our guard area, they attack whatever is in
/// sight, Breakers first. Ends when the push is no longer seen.
/// </summary>
public static class StopPushBehavior
{
    public static void Update(Ant ant, Simulation sim)
    {
        Blackboard board = sim.Blackboard(ant.Team);
        Pathfinder pathfinder = sim.PathfinderFor(ant);
        if (board.PushBreakers == 0)
        {
            ant.ChaseTarget = null;
            ant.GoTo(board.HomePoint, pathfinder);
            return;
        }

        MatchSettings settings = sim.Settings;
        Vector2 towardUs = (board.HomeCenter - board.PushCenter).Normalized();
        Vector2I spot = pathfinder.NearestWalkable(board.PushCenter + towardUs * settings.StopPushMeetAhead);
        bool ready = GroupReady(ant, sim, board, spot);

        // Ready: fight what's in sight, sticking with a target that's still near the push. Waiting: only
        // what's already in reach.
        float reach = ready ? sim.Stats(ant).Sight : sim.Stats(ant).Range + 0.5f;
        Ant target = Combat.KeepOrPick(sim, ant,
            current => current.PreviousPosition.DistanceTo(ant.PreviousPosition) <= reach
                       && current.PreviousPosition.DistanceTo(board.PushCenter) <= settings.EscortRadius + reach,
            () => Combat.BestTarget(sim, ant, ant.PreviousPosition, reach));
        if (target != null)
        {
            Combat.ChaseAndBite(ant, target, sim);
            return;
        }

        ant.GoTo(spot, pathfinder);
    }

    // Our ants stopping the push near the meeting spot (or near this ant, if it's still on the way) are
    // worth enough, or they're all that's coming, or there's no time left to wait.
    private static bool GroupReady(Ant ant, Simulation sim, Blackboard board, Vector2I spot)
    {
        MatchSettings settings = sim.Settings;
        if (sim.DistanceFromNest(ant.Team, board.PushCenter) <= sim.DefendLeash)
            return true;

        Vector2 gathering = ant.PreviousPosition.DistanceTo(spot) <= settings.StopPushGroupRadius
            ? (Vector2)spot
            : ant.PreviousPosition;
        // A plain loop: every ant on this job runs this every tick.
        float group = 0f;
        foreach (Ant other in sim.LivingAnts)
        {
            if (other.Team == ant.Team && !other.IsDead && other.Order.Role == Role.StopPush
                && other.PreviousPosition.DistanceTo(gathering) <= settings.StopPushGroupRadius)
                group += sim.Stats(other).Cost;
        }
        return group >= settings.StopPushReadyShare * board.PushValue || group >= board.StopPushValue - 0.01f;
    }
}
