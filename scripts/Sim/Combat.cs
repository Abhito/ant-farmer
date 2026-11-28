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
