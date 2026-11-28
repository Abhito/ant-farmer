namespace AntFarmer.Sim;

// Cheapest to most expensive. See docs/ANTS.md for what each type is for.
public enum AntType
{
    Worker,      // fast gatherer, never fights
    Generalist,  // gathers, guards or fights; average at everything
    Soldier,     // strong ranged fighter, can't gather
    Autonomous,  // a better, ranged generalist that makes its own choices
    Flyer,       // flies over terrain, ranged, raids workers
    Breaker,     // slow, hits the nest hard, can't fight ants
}

/// <summary>
/// One type's numbers. Speed is a multiple of MatchSettings.AntSpeed. BuildSeconds is how long the nest
/// takes to make one. Range is how far its attacks reach, Sight how far it sees.
/// </summary>
public readonly record struct AntStats(int Cost, float BuildSeconds, float Hp, float AntDamage, float NestDamage,
    float Speed, float Range, float Sight, bool Flies = false, bool CanGather = false);

/// <summary>Which orders each type follows. An ant's type is set at spawn and never changes.</summary>
public static class AntTypes
{
    // Every type can rally (wait at a spot); otherwise, whatever its own AI could choose.
    public static bool Accepts(AntType type, Role role) =>
        role == Role.Rally || System.Linq.Enumerable.Contains(AntBrain.Actions(type), role);

    public static RoleOrder DefaultOrder(AntType type) => type switch
    {
        AntType.Soldier => RoleOrder.Defend(),
        AntType.Flyer => RoleOrder.Intercept(),
        AntType.Breaker => RoleOrder.Rally(),
        _ => RoleOrder.Gather(),
    };
}
