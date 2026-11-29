using System;
using Godot;

namespace AntFarmer.Sim;

/// <summary>Helpers for ants that chase and bite other ants.</summary>
public static class Combat
{
    /// <summary>
    /// The ant's current target if it's still alive, attackable and passes keep; otherwise pick() chooses a
    /// new one (or null). Sticking with a target stops ants switching whenever another gets slightly closer.
    /// The result becomes the ant's ChaseTarget.
    /// </summary>
    public static Ant KeepOrPick(Simulation sim, Ant ant, Func<Ant, bool> keep, Func<Ant> pick)
    {
        Ant target = ant.ChaseTarget is { IsDead: false } current && sim.CanAttack(ant, current) && keep(current)
            ? current
            : pick();
        ant.ChaseTarget = target;
        return target;
    }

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
            // A Flyer can be over rock; a ground ant then heads for the nearest cell it can stand on.
            Pathfinder pathfinder = sim.PathfinderFor(ant);
            Vector2I goal = pathfinder.IsWalkable(target.PreviousCell)
                ? target.PreviousCell
                : pathfinder.NearestWalkable(target.PreviousPosition);
            ant.GoTo(goal, pathfinder);
        }
    }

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
        foreach (Ant other in sim.LivingAnts)
        {
            if (other.Team == attacker.Team || other.IsDead || !sim.CanAttack(attacker, other) || (filter != null && !filter(other)))
                continue;

            float distance = point.DistanceTo(other.PreviousPosition);
            if (distance > maxDistance + Simulation.TieTolerance)
                continue;

            // A Bomber only spends itself where the blast catches at least what it cost.
            float blast = explodes ? BlastValue(sim, attacker, other) : 0f;
            if (explodes && blast < sim.Stats(attacker).Cost)
                continue;

            float priority = TargetPriority(sim, attacker, other, distance, blast);
            if (priority < bestPriority - Simulation.TieTolerance)
            {
                best = other;
                bestPriority = priority;
            }
        }

        return best;
    }

    // Distance adjusted for how much this attacker wants this target. Lower is better. A Bomber also counts
    // a target as closer by BlastPriority cells per food its blast there would destroy, from BlastValue (pass the
    // blast value if it's already known, to save working it out again).
    public static float TargetPriority(Simulation sim, Ant attacker, Ant target, float distance, float? blast = null)
    {
        float priority = distance;
        if (target.Type == AntType.Breaker)
            priority -= sim.Settings.BreakerPriority;
        if (sim.Stats(attacker).Flies && sim.Settings.IsRanged(target.Type) && sim.Stats(target).AntDamage > 0f)
            priority += sim.Settings.ShootsBackPenalty;
        if (sim.Stats(attacker).Explodes)
            priority -= sim.Settings.BlastPriority * (blast ?? BlastValue(sim, attacker, target));
        return priority;
    }

    // What a Bomber's blast at this target would destroy, in food: for each enemy ground ant it can see within
    // the blast radius of the target, its cost times the share of its HP the blast would take (all of it if
    // the blast kills it). So a lone Breaker (12 HP) is worth less than two Generalists caught together.
    public static float BlastValue(Simulation sim, Ant bomber, Ant target)
    {
        ColonyKnowledge knowledge = sim.Knowledge(bomber.Team);
        float damage = sim.Stats(bomber).AntDamage;
        float value = 0f;
        foreach (Ant other in sim.LivingAnts)
        {
            if (other.Team != bomber.Team && !other.IsDead && !sim.Stats(other).Flies && knowledge.IsVisible(other)
                && other.PreviousPosition.DistanceTo(target.PreviousPosition) <= sim.Settings.BlastRadius)
                value += sim.Stats(other).Cost * MathF.Min(1f, damage / other.Hp);
        }
        return value;
    }

    public static Ant NearestEnemy(Simulation sim, Team team, Vector2 point, float maxDistance = float.PositiveInfinity, Func<Ant, bool> filter = null)
    {
        Ant best = null;
        float bestDistance = maxDistance + Simulation.TieTolerance;

        // Id order breaks ties the same way for both sides.
        foreach (Ant other in sim.LivingAnts)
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
