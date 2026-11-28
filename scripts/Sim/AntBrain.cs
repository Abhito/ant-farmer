using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace AntFarmer.Sim;

/// <summary>
/// Each ant's own AI: it scores every action its type allows and takes the best (utility-based selection,
/// Millington §5.7; response curves after Graham, "An Introduction to Utility Theory", Game AI Pro, 2013).
/// The colony's stance multiplies the scores, so the commander steers without giving per-ant orders.
/// Autonomous ants ignore the stance and refuse fights they would lose.
/// An ant finishes its current job first (it delivers food it carries, and a breaker that has set off for
/// the nest keeps going), and keeps a choice for HoldSeconds unless something much better comes up.
/// </summary>
public static class AntBrain
{
    // A new action has to beat the current one by this much...
    private const float SwitchMargin = 0.05f;

    // ...and during the hold time, by this much.
    private const float UrgentMargin = 0.5f;

    // Below this, nothing is worth doing, so the ant waits at home.
    private const float IdleScore = 0.05f;

    // Actions each type can take. Rally doubles as "join the strike group".
    public static IReadOnlyList<Role> Actions(AntType type) => type switch
    {
        AntType.Worker => new[] { Role.Explore, Role.Gather, Role.Flee },
        AntType.Generalist or AntType.Autonomous => new[]
            { Role.Explore, Role.Gather, Role.Flee, Role.Defend, Role.Protect, Role.Intercept, Role.Rally, Role.AttackNest },
        AntType.Soldier => new[] { Role.Defend, Role.Protect, Role.Intercept, Role.Rally, Role.Raid, Role.AttackNest },
        AntType.Flyer => new[] { Role.Explore, Role.Flee, Role.Protect, Role.Intercept, Role.Raid, Role.AttackNest },
        AntType.Breaker => new[] { Role.Rally, Role.AttackNest },
        _ => Array.Empty<Role>(),
    };

    // How much each stance boosts or damps each action. 1 means no change.
    public static float StanceBias(Stance stance, Role action) => stance switch
    {
        Stance.Explore => action switch { Role.Explore => 2f, Role.Protect => 0.8f, Role.Defend => 0.8f, Role.Rally => 0.5f, Role.Raid => 0.5f, Role.AttackNest => 0.2f, _ => 1f },
        Stance.Expand => action switch { Role.Explore => 0.8f, Role.Gather => 1.5f, Role.Protect => 1.5f, Role.Rally => 0.5f, Role.Raid => 0.6f, Role.AttackNest => 0.2f, _ => 1f },
        Stance.Defend => action switch { Role.Explore => 0.3f, Role.Defend => 2f, Role.Protect => 1.5f, Role.Intercept => 1.2f, Role.Rally => 0.3f, Role.Raid => 0.3f, Role.AttackNest => 0.1f, _ => 1f },
        Stance.Amass => action switch { Role.Explore => 0.5f, Role.Protect => 0.8f, Role.Defend => 0.8f, Role.Rally => 2f, Role.Raid => 0.5f, Role.AttackNest => 0.2f, _ => 1f },
        Stance.Raid => action switch { Role.Explore => 0.6f, Role.Defend => 0.8f, Role.Rally => 0.5f, Role.Raid => 2f, Role.AttackNest => 0.3f, _ => 1f },
        Stance.Assault => action switch { Role.Explore => 0.4f, Role.Gather => 0.8f, Role.Protect => 0.6f, Role.Defend => 0.6f, Role.Intercept => 1.2f, Role.Rally => 0.6f, Role.Raid => 0.6f, Role.AttackNest => 2f, _ => 1f },
        _ => 1f,
    };

    public static void Decide(Ant ant, Simulation sim)
    {
        // Finish the current job first.
        if (ant.CarryingFood && ant.Order.Role == Role.Gather)
            return;
        if (ant.Type == AntType.Breaker && ant.Order.Role == Role.AttackNest)
            return;

        var context = new Context(ant, sim);
        bool followsStance = ant.Type != AntType.Autonomous;
        Stance stance = sim.Stance(ant.Team);

        Role best = Role.Rally;
        float bestScore = float.NegativeInfinity;
        float currentScore = float.NegativeInfinity;
        var parts = new List<string>();

        foreach (Role action in Actions(ant.Type))
        {
            float score = Score(action, context) * (followsStance ? StanceBias(stance, action) : 1f);

            // Re-scouting is a standing job: information shouldn't wait for the right stance, so it isn't scaled.
            if (action == Role.Explore)
                score += RescoutScore(context);
            parts.Add($"{Name(action)} {score:0.00}");
            if (action == ant.Order.Role)
                currentScore = score;
            if (score > bestScore)
            {
                best = action;
                bestScore = score;
            }
        }

        if (bestScore < IdleScore)
            best = Role.Rally;

        ant.Thought = $"{Name(best)}: {string.Join(", ", parts)}";
        if (best == ant.Order.Role)
            return;

        // Hysteresis (Millington §6.4.2): don't flip for a small gain, and hold a new choice for a while.
        bool holding = sim.Tick - ant.OrderChangedTick < sim.Settings.AntHoldSeconds * sim.Settings.TicksPerSecond;
        float margin = holding ? UrgentMargin : SwitchMargin;
        if (bestScore < currentScore + margin)
            return;

        if (sim.GiveOrder(ant.Team, ant.Id, OrderFor(best, ant, sim), ant.Thought))
            ant.OrderChangedTick = sim.Tick;
    }

    private static RoleOrder OrderFor(Role action, Ant ant, Simulation sim) => action switch
    {
        Role.Rally => RoleOrder.Rally(sim.Blackboard(ant.Team).RallyPoint),
        _ => new RoleOrder(action),
    };

    private static string Name(Role action) => action switch
    {
        Role.Defend => "guard",
        Role.Protect => "protect gatherers",
        Role.Intercept => "fight",
        Role.Rally => "join group",
        Role.AttackNest => "attack nest",
        _ => action.ToString().ToLower(),
    };

    private static float Score(Role action, Context c) => action switch
    {
        // Scouting matters while much is unexplored, and most when we know no food or haven't found the enemy.
        Role.Explore => 0.5f * MathF.Sqrt(c.Unexplored) + (c.Board.EnemyNestKnown ? 0f : 0.35f) + (c.Board.KnownFood == 0 ? 0.3f : 0f),

        // Gathering needs known food, and is less appealing when we're outmatched nearby.
        Role.Gather => c.Board.KnownFood > 0 ? 0.6f * (0.4f + 0.6f * c.Odds) : 0f,

        // Run home when outmatched, more so when hurt. Fighters are braver, except the Autonomous ant.
        Role.Flee => (1f - c.Odds) * (0.6f + 0.6f * (1f - c.HpFraction)) * (c.Fights && c.Ant.Type != AntType.Autonomous ? 0.5f : 1f),

        // Guarding grows with the number of enemy attackers at our nest, and when the enemy army looks stronger
        // than ours. Ants that can gather start lower, so with no threat they keep gathering even in Defend.
        Role.Defend => (c.Stats.CanGather ? 0.15f : 0.3f) + 0.6f * MathF.Min(1f, c.Board.ThreatsAtHome / 3f)
                       + 0.3f * c.Board.DangerLevel,

        Role.Intercept => FightScore(c),

        // Protecting the gatherers grows with our Workers lost away from home. Ants that can hit flyers
        // (most raiders are flyers) are keener.
        Role.Protect => c.ProtectAllowed ? c.Board.RaidLevel * (c.CanHitFlyers ? 0.8f : 0.5f) : 0f,

        Role.Rally => c.Ant.Type == AntType.Breaker ? 0.5f : 0.4f,

        // Raiding needs a known target: enemy gatherers, or at least known food near their nest.
        Role.Raid => c.Board.EnemyGatherers.Count > 0 ? 0.5f : c.Board.KnownFood > 0 && c.Board.EnemyNestKnown ? 0.25f : 0f,

        Role.AttackNest => c.Board.EnemyNestKnown ? (c.Ant.Type == AntType.Breaker ? 0.35f : 0.3f) : 0f,

        _ => 0f,
    };

    // Going to look at the enemy nest again when it hasn't been seen for a while, if fewer than MaxRescouts
    // others are already scouting. High enough to beat almost any job, but only a couple of ants go.
    // Flyers see farther and fly over everything, so they're keener.
    private static float RescoutScore(Context c)
    {
        if (!c.Board.RescoutNeeded)
            return 0f;

        int othersScouting = c.Board.Explorers - (c.Ant.Order.Role == Role.Explore ? 1 : 0);
        if (othersScouting >= c.MaxRescouts)
            return 0f;

        return c.Stats.Flies ? 1.1f : 1f;
    }

    // Fight when an enemy we can hit is in sight. Soldiers are keenest. The Autonomous ant won't take a
    // fight it would lose, unless it can finish off a weak enemy.
    private static float FightScore(Context c)
    {
        if (c.Prey == null)
            return 0f;

        float keenness = c.Ant.Type == AntType.Soldier ? 0.9f : 0.7f;
        if (c.Ant.Type == AntType.Autonomous && c.Odds < 0.45f && c.Prey.Hp > c.Stats.AntDamage)
            return 0.1f;

        return keenness;
    }

    /// <summary>What one ant considers, worked out once per decision.</summary>
    private readonly struct Context
    {
        public readonly Ant Ant;
        public readonly AntStats Stats;
        public readonly Blackboard Board;
        public readonly float Unexplored;
        public readonly float HpFraction;
        public readonly bool Fights;
        public readonly int MaxRescouts;
        public readonly bool CanHitFlyers;
        public readonly bool ProtectAllowed;

        // Our fighting strength nearby as a share of all fighting strength nearby. 1 with no enemies near.
        public readonly float Odds;

        // The nearest enemy in sight that this ant can attack.
        public readonly Ant Prey;

        public Context(Ant ant, Simulation sim)
        {
            Ant = ant;
            Stats = sim.Stats(ant);
            Board = sim.Blackboard(ant.Team);
            Unexplored = 1f - sim.Knowledge(ant.Team).ExploredFraction;
            HpFraction = ant.Hp / ant.MaxHp;
            Fights = Stats.AntDamage > 0f;
            MaxRescouts = sim.Settings.MaxRescouts;
            CanHitFlyers = Fights && sim.Settings.IsRanged(ant.Type);
            ProtectAllowed = sim.Settings.ProtectAction;

            const float nearby = 6f;
            ColonyKnowledge knowledge = sim.Knowledge(ant.Team);
            // Our strength against ground enemies (every fighter) and against flyers (only ranged ants),
            // and their strength split the same way.
            float oursAll = 0f, oursRanged = 0f, theirsGround = 0f, theirsFlying = 0f;
            float preyDistance = float.MaxValue;
            Ant prey = null;
            bool flies = Stats.Flies;

            foreach (Ant other in sim.Ants)
            {
                if (other.IsDead)
                    continue;

                float distance = ant.PreviousPosition.DistanceTo(other.PreviousPosition);
                if (other.Team == ant.Team)
                {
                    if (distance <= nearby)
                    {
                        float power = Blackboard.Power(sim.Stats(other), other.Hp);
                        oursAll += power;
                        if (sim.Settings.IsRanged(other.Type))
                            oursRanged += power;
                    }
                    continue;
                }

                if (!knowledge.IsVisible(other))
                    continue;

                // Only enemies that could hurt this ant count against it.
                bool canHurtMe = sim.Stats(other).AntDamage > 0f && (!flies || sim.Settings.IsRanged(other.Type));
                if (canHurtMe && distance <= nearby)
                {
                    float power = Blackboard.Power(sim.Stats(other), other.Hp);
                    if (sim.Stats(other).Flies)
                        theirsFlying += power;
                    else
                        theirsGround += power;
                }

                if (distance <= Stats.Sight && distance < preyDistance - Simulation.TieTolerance && sim.CanAttack(ant, other))
                {
                    prey = other;
                    preyDistance = distance;
                }
            }

            // Only our ants that can hit the enemies present count: against flyers, only ranged ones.
            float theirs = theirsGround + theirsFlying;
            float ours = theirs <= 0f ? 0f
                : sim.Settings.FlyerAwareOdds ? (oursAll * theirsGround + oursRanged * theirsFlying) / theirs
                : oursAll;
            Odds = theirs <= 0f ? 1f : ours / (ours + theirs);
            Prey = prey;
        }
    }
}
