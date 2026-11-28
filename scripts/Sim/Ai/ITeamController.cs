using System.Collections.Generic;

namespace AntFarmer.Sim.Ai;

// Reason is only used for logging.
public readonly record struct AntCommand(int AntId, RoleOrder Order, string Reason = null);

public readonly record struct BuildRequest(AntType Type, string Reason = null);

/// <summary>What a team's AI decided this turn: orders for its ants or a stance, and ants to add to the build queue.</summary>
public class TeamOrders
{
    public List<AntCommand> Commands { get; } = new();

    // Requests the team can't pay for, or that would go over the cap, are skipped.
    public List<BuildRequest> Builds { get; } = new();

    // Set to steer the colony by stance. Once a side has set a stance, its ants choose their own actions
    // and per-ant Commands are ignored. The reason is only used for logging.
    public Stance? Stance { get; set; }
    public string StanceReason { get; set; }
}

/// <summary>
/// A team's AI. Decide is called every DecisionSeconds.
/// Ants left out keep their current order.
/// </summary>
public interface ITeamController
{
    string Name { get; }

    TeamOrders Decide(WorldSnapshot world);
}
