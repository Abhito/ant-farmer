using System;
using Godot;

namespace AntFarmer.Sim;

/// <summary>Helpers for ants that chase and bite other ants.</summary>
public static class Combat
{
    // Ants stop once the target is in reach, so ranged ants keep their distance.
    public static void ChaseAndBite(Ant ant, Ant target, Simulation sim)
    {
        if (sim.InRange(ant, target))
        {
            ant.Stop();
            sim.TryBite(ant, target);
        }
        else
        {
            ant.GoTo(target.PreviousCell, sim.PathfinderFor(ant));
        }
    }

    // The closest enemy this attacker is allowed to bite.
    public static Ant NearestTarget(Simulation sim, Ant attacker, Vector2 point, float maxDistance = float.PositiveInfinity)
        => NearestEnemy(sim, attacker.Team, point, maxDistance, other => sim.CanAttack(attacker, other));

    /// <summary>
    /// The enemy this attacker most wants to hit, within maxDistance of the point: the nearest, except that
    /// Breakers count as closer (they're the real threat) and, for a flyer, ants that can shoot back count
    /// as farther (it picks soft targets).
    /// </summary>
    public static Ant BestTarget(Simulation sim, Ant attacker, Vector2 point, float maxDistance = float.PositiveInfinity,
        Func<Ant, bool> filter = null)
    {
        Ant best = null;
        float bestPriority = float.MaxValue;
        bool explodes = sim.Stats(attacker).Explodes;
        foreach (Ant other in sim.Ants)
        {
            if (other.Team == attacker.Team || other.IsDead || !sim.CanAttack(attacker, other) || (filter != null && !filter(other)))
                continue;

            float distance = point.DistanceTo(other.PreviousPosition);
            if (distance > maxDistance + Simulation.TieTolerance)
                continue;

            // A Bomber only spends itself where the blast catches at least what it cost.
            if (explodes && !WorthBlasting(sim, attacker, other))
                continue;

            float priority = TargetPriority(sim, attacker, other, distance);
            if (priority < bestPriority - Simulation.TieTolerance)
            {
                best = other;
                bestPriority = priority;
            }
        }

        return best;
    }

    // Distance adjusted for how much this attacker wants this target. Lower is better. A Bomber also counts
    // a target as closer by BlastPriority cells per food of enemies its blast there would catch.
    public static float TargetPriority(Simulation sim, Ant attacker, Ant target, float distance)
    {
        float priority = distance;
        if (target.Type == AntType.Breaker)
            priority -= sim.Settings.BreakerPriority;
        if (sim.Stats(attacker).Flies && sim.Settings.IsRanged(target.Type) && sim.Stats(target).AntDamage > 0f)
            priority += sim.Settings.ShootsBackPenalty;
        if (sim.Stats(attacker).Explodes)
            priority -= sim.Settings.BlastPriority * BlastValue(sim, attacker, target);
        return priority;
    }

    // What a Bomber's blast at this target would catch: the cost of the enemy ground ants it can see within
    // the blast radius of the target.
    public static float BlastValue(Simulation sim, Ant bomber, Ant target)
    {
        ColonyKnowledge knowledge = sim.Knowledge(bomber.Team);
        float value = 0f;
        foreach (Ant other in sim.Ants)
        {
            if (other.Team != bomber.Team && !other.IsDead && !sim.Stats(other).Flies && knowledge.IsVisible(other)
                && other.PreviousPosition.DistanceTo(target.PreviousPosition) <= sim.Settings.BlastRadius)
                value += sim.Stats(other).Cost;
        }
        return value;
    }

    public static bool WorthBlasting(Simulation sim, Ant bomber, Ant target) =>
        BlastValue(sim, bomber, target) >= sim.Stats(bomber).Cost;

    public static Ant NearestEnemy(Simulation sim, Team team, Vector2 point, float maxDistance = float.PositiveInfinity, Func<Ant, bool> filter = null)
    {
        Ant best = null;
        float bestDistance = maxDistance + Simulation.TieTolerance;

        // Id order breaks ties the same way for both sides.
        foreach (Ant other in sim.Ants)
        {
            if (other.Team == team || other.IsDead || (filter != null && !filter(other)))
                continue;

            float distance = point.DistanceTo(other.PreviousPosition);
            if (distance < bestDistance - Simulation.TieTolerance)
            {
                best = other;
                bestDistance = distance;
            }
        }

        return best;
    }
}
