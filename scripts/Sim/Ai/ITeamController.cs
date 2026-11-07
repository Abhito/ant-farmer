using System.Collections.Generic;

namespace AntFarmer.Sim.Ai;

// Reason is only used for logging.
public readonly record struct AntCommand(int AntId, RoleOrder Order, string Reason = null);

public readonly record struct BuildRequest(AntType Type, string Reason = null);

/// <summary>What a team's AI decided this turn: orders for its ants, and ants to add to the build queue.</summary>
public class TeamOrders
{
    public List<AntCommand> Commands { get; } = new();

    // Requests the team can't pay for, or that would go over the cap, are skipped.
    public List<BuildRequest> Builds { get; } = new();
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
