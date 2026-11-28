using Godot;

namespace AntFarmer.Sim;

public enum Role
{
    Gather,     // collect food and bring it home
    Defend,     // guard a spot near the nest
    Intercept,  // hunt enemy ants anywhere
    AttackNest, // walk to the enemy nest and hit it
    Rally,      // walk to a spot and wait there
    Explore,    // scout unexplored areas
    Flee,       // run home without fighting
    Raid,       // hunt enemy gatherers
    Protect,    // guard our gatherers where they're being raided
    StopPush,   // go and meet an enemy push (breakers outside their base) before it reaches our nest
    Watch,      // stand lookout on the route between the nests, to see pushes early
}

/// <summary>A role plus an optional target. Null targets are picked by the behavior.</summary>
public readonly record struct RoleOrder(Role Role, int? FoodId = null, Vector2I? Post = null, int? TargetAntId = null)
{
    public static RoleOrder Gather(int? foodId = null) => new(Role.Gather, FoodId: foodId);

    public static RoleOrder Defend(Vector2I? post = null) => new(Role.Defend, Post: post);

    public static RoleOrder Intercept(int? targetAntId = null) => new(Role.Intercept, TargetAntId: targetAntId);

    public static RoleOrder AttackNest() => new(Role.AttackNest);

    public static RoleOrder Rally(Vector2I? post = null) => new(Role.Rally, Post: post);

    public static RoleOrder Explore() => new(Role.Explore);

    public static RoleOrder Flee() => new(Role.Flee);

    public static RoleOrder Raid() => new(Role.Raid);

    public static RoleOrder Protect() => new(Role.Protect);

    public override string ToString() => Role switch
    {
        Role.Gather => FoodId is int f ? $"Gather(pile {f})" : "Gather(nearest)",
        Role.Defend => Post is Vector2I p ? $"Defend({p.X},{p.Y})" : "Defend(nest)",
        Role.Intercept => TargetAntId is int a ? $"Intercept(ant {a})" : "Intercept(nearest)",
        Role.Rally => Post is Vector2I r ? $"Rally({r.X},{r.Y})" : "Rally(nest)",
        _ => Role.ToString(),
    };
}
