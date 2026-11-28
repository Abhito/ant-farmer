using System.Collections.Generic;
using Godot;

namespace AntFarmer.Sim;

/// <summary>Walk to the enemy nest and hit it. Every hit also hurts the attacker.</summary>
public static class AttackNestBehavior
{
    public static void Update(Ant ant, Simulation sim)
    {
        Team enemy = Simulation.Opponent(ant.Team);

        if (!sim.Knowledge(ant.Team).EnemyNestKnown)
        {
            ExploreBehavior.Update(ant, sim);
            return;
        }

        if (sim.DistanceFromNest(enemy, ant.Position) <= sim.Stats(ant).Range)
        {
            ant.Stop();
            sim.TryHitNest(ant);
            return;
        }

        List<Vector2I> nest = sim.Map.Nests[enemy];
        if (ant.Destination is not Vector2I goal || !nest.Contains(goal))
        {
            Pathfinder pathfinder = sim.PathfinderFor(ant);
            ant.GoTo(pathfinder.NearestCell(ant.Cell, nest), pathfinder);
        }
    }
}
