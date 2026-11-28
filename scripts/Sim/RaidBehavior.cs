using System.Linq;
using Godot;

namespace AntFarmer.Sim;

/// <summary>
/// Hunt enemy gatherers: the nearest one in sight, else the last one seen outside the enemy's guard area,
/// else wait at the known food closest to the enemy nest but outside its guard area (where their gatherers
/// will come, away from their defenders), else scout.
/// </summary>
public static class RaidBehavior
{
    public static void Update(Ant ant, Simulation sim)
    {
        Pathfinder pathfinder = sim.PathfinderFor(ant);

        Ant target = Combat.NearestEnemy(sim, ant.Team, ant.PreviousPosition,
            filter: other => (other.Type == AntType.Worker || other.CarryingFood) && sim.CanAttack(ant, other));
        ant.ChaseTarget = target;
        if (target != null)
        {
            Combat.ChaseAndBite(ant, target, sim);
            return;
        }

        Blackboard board = sim.Blackboard(ant.Team);
        ColonyKnowledge knowledge = sim.Knowledge(ant.Team);
        Team enemy = Simulation.Opponent(ant.Team);
        bool OutsideTheirGuard(Vector2 point) => !knowledge.EnemyNestKnown || sim.DistanceFromNest(enemy, point) > sim.DefendLeash;
        Sighting? lastSeen = board.EnemyGatherers
            .Where(e => pathfinder.IsWalkable(e.Cell) && e.Cell != ant.Cell && OutsideTheirGuard(e.Position))
            .OrderBy(e => ant.PreviousPosition.DistanceSquaredTo(e.Position))
            .ThenBy(e => e.Id)
            .Select(e => (Sighting?)e)
            .FirstOrDefault();
        if (lastSeen is Sighting prey)
        {
            ant.GoTo(prey.Cell, pathfinder);
            return;
        }

        if (knowledge.EnemyNestKnown && knowledge.Piles.Count > 0)
        {
            // Outside their guard area if any such pile is known.
            KnownPile ambush = knowledge.Piles
                .OrderBy(p => OutsideTheirGuard(p.Cell) ? 0 : 1)
                .ThenBy(p => sim.DistanceFromNest(enemy, p.Cell))
                .ThenBy(p => p.Id)
                .First();
            ant.GoTo(ambush.Cell, pathfinder);
            return;
        }

        ExploreBehavior.Update(ant, sim);
    }
}
