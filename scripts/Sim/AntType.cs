namespace AntFarmer.Sim;

public enum AntType
{
    Worker,   // gathers food, never fights
    Soldier,  // fights other ants, can chip the nest
    Breaker,  // slow, hits the nest hard, can't fight ants
}

// Speed is a multiple of MatchSettings.AntSpeed. BuildSeconds is how long the nest takes to make one.
public readonly record struct AntStats(int Cost, float BuildSeconds, float Hp, float AntDamage, float NestDamage, float Speed);

/// <summary>Which orders each type follows. An ant's type is set at spawn and never changes.</summary>
public static class AntTypes
{
    public static bool Accepts(AntType type, Role role) => type switch
    {
        _ when role == Role.Rally => true,
        AntType.Worker => role == Role.Gather,
        AntType.Soldier => role is Role.Defend or Role.Intercept or Role.AttackNest,
        AntType.Breaker => role == Role.AttackNest,
        _ => false,
    };

    public static RoleOrder DefaultOrder(AntType type) => type switch
    {
        AntType.Soldier => RoleOrder.Defend(),
        AntType.Breaker => RoleOrder.Rally(),
        _ => RoleOrder.Gather(),
    };
}
