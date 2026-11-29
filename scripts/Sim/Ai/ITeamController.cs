using System.Collections.Generic;

namespace AntFarmer.Sim.Ai;

// Reason is only used for logging.
public readonly record struct BuildRequest(AntType Type, string Reason = null);

/// <summary>What a team's AI decided this turn: the colony's stance, and ants to add to the build queue.</summary>
public class TeamOrders
{
    // Requests the team can't pay for, or that would go over the cap, are skipped.
    public List<BuildRequest> Builds { get; } = new();

    // The colony's stance. Its ants choose their own actions, weighted by it. Left unset, the stance stays
    // as it was. The reason goes to the logs, and the HUD shows it for scripted controllers.
    public Stance? Stance { get; set; }
    public string StanceReason { get; set; }
}

/// <summary>
/// A team's AI. Decide is called every DecisionSeconds. It steers only through the stance and what to
/// build; each ant decides for itself (AntBrain).
/// </summary>
public interface ITeamController
{
    string Name { get; }

    TeamOrders Decide(WorldSnapshot world);

    // Called once when the match ends, with a last look at the board (for example to score the round that
    // was still running). Most controllers have nothing to do.
    void MatchOver(WorldSnapshot world) { }
}
