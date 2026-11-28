using System.Collections.Generic;
using Godot;

namespace AntFarmer.Sim;

/// <summary>
/// Walk to the enemy nest and hit it. Every hit also hurts the attacker. Breakers always keep walking to the
/// nest. While our Breakers are pushing, each other ant escorts one of them: it paces a little ahead of that
/// Breaker (coordinated movement, Millington §3.7) and fights enemies near it, helping hit the nest once the
/// Breaker arrives and the area is clear. An escort sticks with its Breaker, and one already at the enemy
/// nest stays there even if its Breaker dies, rather than walking back to meet a new one. Without a Breaker
/// to escort, an ant fights enemies in sight and then hits the nest.
/// </summary>
public static class AttackNestBehavior
{
    private const float GroundLead = 2f;
    private const float FlyerLead = 4f;

    public static void Update(Ant ant, Simulation sim)
    {
        if (!sim.Knowledge(ant.Team).EnemyNestKnown)
        {
            ExploreBehavior.Update(ant, sim);
            return;
        }

        if (ant.Type == AntType.Breaker)
        {
            HitNest(ant, sim);
            return;
        }

        Blackboard board = sim.Blackboard(ant.Team);
        if (board.OurPushBreakers > 0 && EscortedBreaker(ant, sim) is Ant breaker)
        {
            EscortPush(ant, sim, board, breaker);
            return;
        }

        Ant target = ant.ChaseTarget is { IsDead: false } current && sim.CanAttack(ant, current)
                     && ant.PreviousPosition.DistanceTo(current.PreviousPosition) <= sim.Stats(ant).Sight
            ? current
            : Combat.BestTarget(sim, ant, ant.PreviousPosition, sim.Stats(ant).Sight);
        ant.ChaseTarget = target;
        if (target != null)
        {
            Combat.ChaseAndBite(ant, target, sim);
            return;
        }

        HitNest(ant, sim);
    }

    // The Breaker this ant escorts: the one it already has while that one is still pushing, otherwise the
    // pushing Breaker nearest to it. None once the ant is inside the enemy's guard area: it has arrived.
    private static Ant EscortedBreaker(Ant ant, Simulation sim)
    {
        if (ant.EscortedBreaker is { IsDead: false } current && current.Order.Role == Role.AttackNest)
            return current;

        ant.EscortedBreaker = null;
        if (sim.DistanceFromNest(Simulation.Opponent(ant.Team), ant.PreviousPosition) <= sim.DefendLeash)
            return null;

        float bestDistance = float.MaxValue;
        foreach (Ant other in sim.Ants)
        {
            if (other.Team != ant.Team || other.IsDead || other.Type != AntType.Breaker || other.Order.Role != Role.AttackNest)
                continue;
            float distance = ant.PreviousPosition.DistanceTo(other.PreviousPosition);
            if (distance < bestDistance - Simulation.TieTolerance)
            {
                bestDistance = distance;
                ant.EscortedBreaker = other;
            }
        }
        return ant.EscortedBreaker;
    }

    private static void EscortPush(Ant ant, Simulation sim, Blackboard board, Ant breaker)
    {
        Vector2 escorted = breaker.PreviousPosition;
        float radius = sim.Settings.EscortRadius;

        // Fight enemies near our Breaker, or ones already in reach. Stick with a target while it stays close.
        Ant target = ant.ChaseTarget is { IsDead: false } current && sim.CanAttack(ant, current)
                     && current.PreviousPosition.DistanceTo(escorted) <= radius + 2f
            ? current
            : Combat.BestTarget(sim, ant, ant.PreviousPosition, filter: other =>
                other.PreviousPosition.DistanceTo(escorted) <= radius || sim.InRange(ant, other));
        ant.ChaseTarget = target;
        if (target != null)
        {
            Combat.ChaseAndBite(ant, target, sim);
            return;
        }

        // Our Breaker is at the enemy nest and nothing is left to fight in sight: help break it.
        Team enemy = Simulation.Opponent(ant.Team);
        if (sim.DistanceFromNest(enemy, escorted) <= sim.Stats(ant).Sight && AreaClear(ant, sim))
        {
            HitNest(ant, sim);
            return;
        }

        // Keep pace: a spot a little ahead of our Breaker toward the enemy nest, spread out by id.
        Pathfinder pathfinder = sim.PathfinderFor(ant);
        Vector2 toward = (board.EnemyNestCenter - escorted).Normalized();
        float lead = sim.Stats(ant).Flies ? FlyerLead : GroundLead;
        float angle = ant.Id * 2.39996f; // golden angle, so neighbours by id end up apart
        Vector2 spread = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 1.5f;
        Vector2I spot = pathfinder.NearestWalkable(escorted + toward * lead + spread);
        ant.GoTo(spot, pathfinder);
    }

    // No enemy this ant would attack is in its sight (for a Bomber, none worth its blast).
    public static bool AreaClear(Ant ant, Simulation sim) =>
        Combat.BestTarget(sim, ant, ant.PreviousPosition, sim.Stats(ant).Sight) == null;

    // Go to the enemy nest and hit it once in reach.
    public static void HitNest(Ant ant, Simulation sim)
    {
        if (sim.InNestRange(ant))
        {
            ant.Stop();
            sim.TryHitNest(ant);
            return;
        }

        Team enemy = Simulation.Opponent(ant.Team);
        List<Vector2I> nest = sim.Map.Nests[enemy];
        if (ant.Destination is not Vector2I goal || !nest.Contains(goal))
        {
            Pathfinder pathfinder = sim.PathfinderFor(ant);
            ant.GoTo(pathfinder.NearestCell(ant.Cell, nest), pathfinder);
        }
    }
}
