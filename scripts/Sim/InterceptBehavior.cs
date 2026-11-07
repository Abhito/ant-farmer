namespace AntFarmer.Sim;

/// <summary>Hunt enemy ants anywhere: the ordered one, or the nearest.</summary>
public static class InterceptBehavior
{
    public static void Update(Ant ant, Simulation sim)
    {
        Ant target = null;

        if (ant.Order.TargetAntId is int id)
        {
            Ant ordered = sim.AntById(id);
            if (ordered != null && ordered.Team != ant.Team && !ordered.IsDead)
                target = ordered;
        }

        // Stick with the current target rather than switching whenever another gets closer.
        target ??= ant.ChaseTarget is { IsDead: false } current
            ? current
            : Combat.NearestTarget(sim, ant, ant.PreviousPosition);

        ant.ChaseTarget = target;

        if (target == null)
        {
            ant.Stop();
            return;
        }

        Combat.ChaseAndBite(ant, target, sim);
    }
}
