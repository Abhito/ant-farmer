namespace AntFarmer.Sim;

// See docs/ANTS.md for what each type is for and what it costs.
public enum AntType
{
    Worker,      // fast gatherer, never fights
    Generalist,  // gathers, guards or fights; average at everything
    Soldier,     // strong ranged fighter, can't gather
    Autonomous,  // a Generalist that ignores the stance and makes its own choices
    Flyer,       // flies over terrain, ranged, raids workers
    Breaker,     // slow, hits the nest hard, can't fight ants
    Bomber,      // explodes on its first bite, hurting every enemy ground ant nearby; dies doing it
}

/// <summary>
/// One type's numbers. Speed is a multiple of MatchSettings.AntSpeed. BuildSeconds is how long the nest
/// takes to make one. Range is how far its attacks reach, Sight how far it sees. CarrySpeed multiplies
/// its speed while it carries food, and Carry is how much food it can hold at once. Explodes: its first bite is a blast (AntDamage to every enemy ground ant
/// within MatchSettings.BlastRadius of the target) and its first nest hit deals NestDamage; either kills it.
/// </summary>
public readonly record struct AntStats(int Cost, float BuildSeconds, float Hp, float AntDamage, float NestDamage,
    float Speed, float Range, float Sight, bool Flies = false, bool CanGather = false, float CarrySpeed = 1f,
    bool Explodes = false, int Carry = 1);

/// <summary>Which orders each type follows. An ant's type is set at spawn and never changes.</summary>
public static class AntTypes
{
    // Every type can rally (wait at a spot); otherwise, whatever its own AI could choose.
    public static bool Accepts(AntType type, Role role) =>
        role == Role.Rally || System.Linq.Enumerable.Contains(AntBrain.Actions(type), role);

    public static RoleOrder DefaultOrder(AntType type) => type switch
    {
        AntType.Soldier or AntType.Bomber => RoleOrder.Defend(),
        AntType.Flyer => RoleOrder.Intercept(),
        AntType.Breaker => RoleOrder.Rally(),
        _ => RoleOrder.Gather(),
    };
}
