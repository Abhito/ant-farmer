using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace AntFarmer.Sim;

/// <summary>
/// Walk to a pile, take as much food as the ant can carry (if the pile has it), carry it home, repeat.
/// </summary>
public static class GatherBehavior
{
    public static void Update(Ant ant, Simulation sim)
    {
        if (ant.CarryingFood)
            CarryHome(ant, sim);
        else
            SeekFood(ant, sim);
    }

    public static void CarryHome(Ant ant, Simulation sim)
    {
        HeadToNest(ant, sim);

        // Any nest cell counts, even one it's just passing through.
        if (sim.IsAtNest(ant))
            sim.DeliverCarried(ant);
    }

    private static void HeadToNest(Ant ant, Simulation sim)
    {
        List<Vector2I> nest = sim.Map.Nests[ant.Team];
        if (ant.Destination is not Vector2I goal || !nest.Contains(goal))
            ant.GoTo(sim.PathfinderFor(ant).NearestCell(ant.Cell, nest), sim.PathfinderFor(ant));
    }

    private static void SeekFood(Ant ant, Simulation sim)
    {
        if (ant.TargetFood == null || !WorthVisiting(ant, ant.TargetFood, sim))
        {
            ant.TargetFood = ChooseFood(ant, sim);
            if (ant.TargetFood == null)
            {
                // No known food: go and look for some.
                ExploreBehavior.Update(ant, sim);
                return;
            }
        }

        ant.GoTo(ant.TargetFood.Cell, sim.PathfinderFor(ant));

        // An empty pile means waiting for it to regrow, or picking another one next tick. An ant that can
        // carry more fills up from the same pile, but doesn't wait for more to grow.
        if (ant.Arrived && ant.Cell == ant.TargetFood.Cell && sim.TakeFood(ant.TargetFood))
        {
            ant.CarriedFood = 1;
            int capacity = sim.Stats(ant).Carry;
            while (ant.CarriedFood < capacity && sim.TakeFood(ant.TargetFood))
                ant.CarriedFood++;
            ant.CarriedFrom = ant.TargetFood;
            CarryHome(ant, sim);
        }
    }

    // Piles near where a gatherer was recently killed get a detour penalty, so gatherers shift to safer piles.
    private const float DangerRadius = 8f;
    private const float DangerCostPenalty = 30f;
    private const float DangerWaitPenalty = 6f;

    // A known pile that we last saw with food, or, while regrowing, the ordered pile or the one this ant
    // chose to wait at because no known pile has food. Uses colony knowledge so fog of war is never leaked.
    private static bool WorthVisiting(Ant ant, FoodPile pile, Simulation sim)
    {
        ColonyKnowledge knowledge = sim.Knowledge(ant.Team);
        if (knowledge.Pile(pile.Id) is not KnownPile known)
            return false;

        if (known.Amount > 0)
            return true;

        return known.RegrowTicksLeft > 0 && (ant.Order.FoodId == pile.Id
            || (ant.TargetFood == pile && !knowledge.Piles.Any(p => p.Amount > 0)));
    }

    // The ordered pile if it's worth visiting and reachable, otherwise the nearest pile with food.
    private static FoodPile ChooseFood(Ant ant, Simulation sim)
    {
        if (ant.Order.FoodId is int id)
        {
            FoodPile ordered = sim.FoodById(id);
            if (ordered != null && sim.Knowledge(ant.Team).KnowsPile(id) && WorthVisiting(ant, ordered, sim) &&
                !float.IsPositiveInfinity(sim.PathfinderFor(ant).TravelCost(ant.Cell, ordered.Cell)))
                return ordered;
        }

        return NearestFood(ant, sim) ?? SoonestRegrowing(ant, sim);
    }

    // With no known food, the known pile that will have food again soonest after the ant gets there.
    private static FoodPile SoonestRegrowing(Ant ant, Simulation sim)
    {
        ColonyKnowledge knowledge = sim.Knowledge(ant.Team);
        Pathfinder pathfinder = sim.PathfinderFor(ant);
        Vector2I? raided = sim.Blackboard(ant.Team).RaidedSpot;
        float speed = sim.Settings.AntSpeed * sim.Stats(ant).Speed;
        FoodPile best = null;
        float bestWait = float.MaxValue;

        foreach (KnownPile known in knowledge.Piles.OrderBy(p => p.Id))
        {
            float regrowLeft = Math.Max(0, known.RegrowTicksLeft - (sim.Tick - known.SeenTick)) / (float)sim.Settings.TicksPerSecond;
            float walk = pathfinder.TravelCost(ant.Cell, known.Cell) / speed;
            float wait = Math.Max(walk, regrowLeft);
            if (raided is Vector2I spot && ((Vector2)known.Cell).DistanceTo(spot) <= DangerRadius)
                wait += DangerWaitPenalty;
            if (wait < bestWait - Simulation.TieTolerance)
            {
                bestWait = wait;
                best = sim.FoodById(known.Id);
            }
        }

        return best;
    }

    private static FoodPile NearestFood(Ant ant, Simulation sim)
    {
        FoodPile best = null;
        float bestCost = float.MaxValue;

        ColonyKnowledge knowledge = sim.Knowledge(ant.Team);
        Vector2I? raided = sim.Blackboard(ant.Team).RaidedSpot;
        foreach (FoodPile pile in sim.Food)
        {
            // Only piles we know about and last saw with food.
            if (knowledge.Pile(pile.Id) is not { Amount: > 0 })
                continue;

            float cost = sim.PathfinderFor(ant).TravelCost(ant.Cell, pile.Cell);
            if (raided is Vector2I spot && ((Vector2)pile.Cell).DistanceTo(spot) <= DangerRadius)
                cost += DangerCostPenalty;
            if (Pathfinder.IsCloser(ant.Cell, pile.Cell, cost, best?.Cell, bestCost))
            {
                bestCost = cost;
                best = pile;
            }
        }

        return best;
    }
}
