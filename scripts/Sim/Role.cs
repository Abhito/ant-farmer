using Godot;

namespace AntFarmer.Sim;

public enum Role
{
    Gather,     // collect food and bring it home
    Defend,     // guard the home area
    Intercept,  // hunt enemy ants anywhere
    AttackNest, // walk to the enemy nest and hit it
    Rally,      // walk to a spot and wait there
    Explore,    // scout unexplored areas
    Flee,       // run home without fighting
    Raid,       // hunt enemy gatherers
    StopPush,   // go and meet an enemy push (breakers outside their base) before it reaches our nest
    Watch,      // stand lookout on the route between the nests, to see pushes early
}

/// <summary>A role, plus where to wait for Rally (our nest if none).</summary>
public readonly record struct RoleOrder(Role Role, Vector2I? Post = null)
{
    public static RoleOrder Gather() => new(Role.Gather);

    public static RoleOrder Defend() => new(Role.Defend);

    public static RoleOrder Intercept() => new(Role.Intercept);

    public static RoleOrder Rally(Vector2I? post = null) => new(Role.Rally, post);

    public override string ToString() => Role == Role.Rally && Post is Vector2I r ? $"Rally({r.X},{r.Y})" : Role.ToString();
}
