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
        {
            Role.Explore, Role.Gather, Role.Flee, Role.Defend, Role.Protect, Role.Intercept, Role.Rally, Role.AttackNest,
            Role.StopPush, Role.Watch,
        },
        AntType.Soldier => new[]
        {
            Role.Defend, Role.Protect, Role.Intercept, Role.Rally, Role.Raid, Role.AttackNest, Role.StopPush, Role.Watch,
        },
        AntType.Flyer => new[]
        {
            Role.Explore, Role.Flee, Role.Protect, Role.Intercept, Role.Rally, Role.Raid, Role.AttackNest, Role.StopPush,
            Role.Watch,
        },
        AntType.Breaker => new[] { Role.Rally, Role.AttackNest },
        AntType.Bomber => new[] { Role.Flee, Role.Defend, Role.Intercept, Role.Rally, Role.AttackNest, Role.StopPush },
        _ => Array.Empty<Role>(),
    };

    // How much each stance boosts or damps each action. 1 means no change.
    public static float StanceBias(Stance stance, Role action) => stance switch
    {
        Stance.Explore => action switch { Role.Explore => 2f, Role.Protect => 0.8f, Role.Defend => 0.8f, Role.Rally => 0.5f, Role.Raid => 0.5f, Role.AttackNest => 0.2f, Role.StopPush => 0.6f, _ => 1f },
        Stance.Expand => action switch { Role.Explore => 0.8f, Role.Gather => 1.5f, Role.Protect => 1.5f, Role.Rally => 0.5f, Role.Raid => 0.6f, Role.AttackNest => 0.2f, _ => 1f },
        Stance.Defend => action switch { Role.Explore => 0.3f, Role.Defend => 2f, Role.Protect => 1.5f, Role.Intercept => 1.2f, Role.Rally => 0.3f, Role.Raid => 0.3f, Role.AttackNest => 0.1f, Role.StopPush => 1.2f, _ => 1f },
        Stance.Amass => action switch { Role.Explore => 0.5f, Role.Protect => 0.8f, Role.Defend => 0.8f, Role.Rally => 2f, Role.Raid => 0.5f, Role.AttackNest => 0.2f, _ => 1f },
        Stance.Raid => action switch { Role.Explore => 0.6f, Role.Defend => 0.8f, Role.Rally => 0.5f, Role.Raid => 2f, Role.AttackNest => 0.3f, Role.StopPush => 0.6f, _ => 1f },
        Stance.Assault => action switch { Role.Explore => 0.4f, Role.Gather => 0.8f, Role.Protect => 0.6f, Role.Defend => 0.6f, Role.Intercept => 1.2f, Role.Rally => 0.6f, Role.Raid => 0.6f, Role.AttackNest => 2f, Role.StopPush => 0.3f, _ => 1f },
        Stance.Intercept => action switch { Role.Explore => 0.3f, Role.Gather => 0.6f, Role.Protect => 0.8f, Role.Defend => 0.8f, Role.Intercept => 1.2f, Role.Rally => 0.3f, Role.Raid => 0.3f, Role.AttackNest => 0.1f, Role.StopPush => 2.5f, _ => 1f },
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
        IReadOnlyList<Role> actions = Actions(ant.Type);
        var scored = new List<(Role Action, float Score)>(actions.Count);

        foreach (Role action in actions)
        {
            float score = Score(action, context) * (followsStance ? StanceBias(stance, action) : 1f);

            // Re-scouting and keeping watch are standing jobs: information shouldn't wait for the right stance,
            // so they aren't scaled.
            if (action == Role.Explore)
                score += RescoutScore(context);
            if (action == Role.Watch)
                score = WatchScore(context);
            scored.Add((action, score));
            if (action == ant.Order.Role)
                currentScore = score;
            if (score > bestScore)
            {
                best = action;
                bestScore = score;
            }
        }

        // Nothing worth doing: wait at home (not at the forward rally point).
        bool idle = bestScore < IdleScore;
        if (idle)
            best = Role.Rally;

        ant.SetDecision(best, scored);
        RoleOrder order = OrderFor(best, ant, sim, idle);
        if (order == ant.Order)
            return;

        // Hysteresis (Millington §6.4.2): don't flip for a small gain, and hold a new choice for a while.
        // Running away is the exception: it can't wait out the hold. Switching between waiting at home and
        // waiting at the rally point is the same action, so it needs no margin.
        bool holding = sim.Tick - ant.OrderChangedTick < sim.Settings.AntHoldSeconds * sim.Settings.TicksPerSecond;
        float margin = holding && best != Role.Flee ? UrgentMargin : SwitchMargin;
        if (best != ant.Order.Role && bestScore < currentScore + margin)
            return;

        string reason = sim.HasRoleChangedListeners ? ant.Thought : null;
        if (sim.GiveOrder(ant.Team, ant.Id, order, reason))
        {
            ant.OrderChangedTick = sim.Tick;
            if (best == Role.Watch)
                context.Board.ClaimWatcher(ant.Id);
        }
    }

    private static RoleOrder OrderFor(Role action, Ant ant, Simulation sim, bool idle)
    {
        Blackboard board = sim.Blackboard(ant.Team);
        return action switch
        {
            Role.Rally => RoleOrder.Rally(idle ? board.HomePoint : board.RallyPoint),
            _ => new RoleOrder(action),
        };
    }

    // The short name used in an ant's reasoning and in the inspector.
    public static string ActionName(Role action) => action switch
    {
        Role.Defend => "guard",
        Role.Protect => "protect gatherers",
        Role.Intercept => "fight",
        Role.Rally => "join group",
        Role.AttackNest => "attack nest",
        Role.StopPush => "stop push",
        Role.Watch => "keep watch",
        _ => action.ToString().ToLower(),
    };

    private static float Score(Role action, Context c) => action switch
    {
        // Scouting matters while much is unexplored, and most when we know no food or haven't found the enemy.
        Role.Explore => 0.5f * MathF.Sqrt(c.Unexplored) + (c.Board.EnemyNestKnown ? 0f : 0.35f) + (c.Board.KnownFood == 0 ? 0.3f : 0f),

        // Gathering needs known food, and is less appealing when we're outmatched nearby.
        Role.Gather => c.Board.KnownFood > 0 ? 0.6f * (0.4f + 0.6f * c.Odds) : 0f,

        // Run home when outmatched, more so when hurt. Fighters are braver, except the Autonomous ant and the
        // Flyer (fragile and fast, it lives by getting away).
        Role.Flee => (1f - c.Odds) * (0.6f + 0.6f * (1f - c.HpFraction))
                     * (c.Fights && c.Ant.Type is not (AntType.Autonomous or AntType.Flyer) ? 0.5f : 1f),

        // Guarding grows with the number of enemy attackers at our nest, and when the enemy army looks stronger
        // than ours. Ants that can gather start lower, so with no threat they keep gathering even in Defend.
        Role.Defend => (c.Stats.CanGather ? 0.15f : 0.3f) + 0.6f * MathF.Min(1f, c.Board.ThreatsAtHome / (3f * c.Board.ColonyScale))
                       + 0.3f * c.Board.DangerLevel,

        Role.Intercept => FightScore(c),

        // Protecting the gatherers grows with our Workers lost away from home. Ants that can hit flyers
        // (most raiders are flyers) are keener.
        Role.Protect => c.ProtectAllowed ? c.Board.RaidLevel * (c.CanHitFlyers ? 0.8f : 0.5f) : 0f,

        Role.Rally => c.Ant.Type == AntType.Breaker ? 0.5f : 0.4f,

        // Raiding needs a known target: enemy gatherers, or at least known food near their nest. Flyers
        // back off when outmatched where they are.
        Role.Raid => (c.Board.EnemyGatherers.Count > 0 ? 0.5f : c.Board.KnownFood > 0 && c.Board.EnemyNestKnown ? 0.25f : 0f)
                     * FlyerCaution(c),

        // When our Breakers are pushing, non-Breaker attackers escort them (higher base score keeps them
        // with the push during Assault rather than chasing stray enemies).
        // A Breaker only sets off from the strike group at the rally point, never alone from wherever it is.
        Role.AttackNest => !c.Board.EnemyNestKnown ? 0f
            : c.Ant.Type == AntType.Breaker ? (c.InStrikeGroup ? 0.35f : 0f)
            : c.Board.OurPushBreakers > 0 ? 0.55f : 0.3f,

        // Meet an enemy push, more urgently the closer it is to our nest, and much more for ants already near
        // it. Ants far from it keep the plain score.
        Role.StopPush => c.Board.PushBreakers > 0
            ? 0.35f * (0.5f + 0.5f * c.Board.PushCloseness) * (1f + c.NearBoost * c.PushProximity)
            : 0f,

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

    // One lookout on the route between the nests during quiet stances. Scores below Raid (0.5+), Fight (0.7+),
    // Assault (0.6+), and active Defend (0.6+), so Flyers and Soldiers actually raid/fight/push when called
    // instead of staying pinned at the midpoint.
    private static float WatchScore(Context c)
    {
        bool mine = c.Ant.Order.Role == Role.Watch;
        if (mine ? c.Board.WatcherId != c.Ant.Id : !c.Board.WatchNeeded)
            return 0f;
        float score = c.Stats.Flies ? 0.48f : c.Board.MyFlyers == 0 ? 0.45f : 0f;
        return score * MathF.Min(1f, c.Odds / 0.5f);
    }

    // Fight when an enemy we can hit is in sight. Soldiers are keenest. The Autonomous ant won't take a
    // fight it would lose, unless it can finish off a weak enemy. A Bomber only sees prey worth its blast
    // (see Combat.BestTarget), and is as keen as a Soldier on it.
    private static float FightScore(Context c)
    {
        if (c.Prey == null)
            return 0f;
        if (c.Stats.Explodes)
            return 0.9f;

        float keenness = c.Ant.Type == AntType.Soldier ? 0.9f : 0.7f;
        if (c.Ant.Type == AntType.Autonomous && c.Odds < 0.45f && c.Prey.Hp > c.Stats.AntDamage)
            return 0.1f;

        return keenness * FlyerCaution(c);
    }

    // Flyers take fights and raids in proportion to their odds: full keenness at even odds or better,
    // less when outmatched, so running away can win. Other types: 1.
    private static float FlyerCaution(Context c) => c.Stats.Flies ? MathF.Min(1f, c.Odds / 0.5f) : 1f;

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

        // The enemy in sight this ant most wants to attack: the nearest, but Breakers first, and for a flyer,
        // ants that can't shoot back first (see Combat.TargetPriority).
        public readonly Ant Prey;

        // How near this ant is to a known enemy push: 1 at its centre, 0 at StopPushReach or farther (and with
        // no push). NearBoost: how much that raises the Stop push score.
        public readonly float PushProximity;
        public readonly float NearBoost;

        // Within StrikeGroupRadius of the rally point.
        public readonly bool InStrikeGroup;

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
            NearBoost = sim.Settings.StopPushNearBoost;
            InStrikeGroup = ant.PreviousPosition.DistanceTo(Board.RallyPoint) <= sim.Settings.StrikeGroupRadius;
            PushProximity = Board.PushBreakers > 0
                ? Math.Clamp(1f - ant.PreviousPosition.DistanceTo(Board.PushCenter) / sim.Settings.StopPushReach, 0f, 1f)
                : 0f;

            // Flyers judge their odds over a wider area, since they move fast and get shot from range.
            float nearby = Stats.Flies ? 8f : 6f;
            ColonyKnowledge knowledge = sim.Knowledge(ant.Team);
            // Our strength against ground enemies (every fighter) and against flyers (only ranged ants),
            // and their strength split the same way.
            float oursAll = 0f, oursRanged = 0f, theirsGround = 0f, theirsFlying = 0f;
            float preyPriority = float.MaxValue;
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

                if (distance <= Stats.Sight && sim.CanAttack(ant, other)
                    && (!Stats.Explodes || Combat.WorthBlasting(sim, ant, other)))
                {
                    float priority = Combat.TargetPriority(sim, ant, other, distance);
                    if (priority < preyPriority - Simulation.TieTolerance)
                    {
                        prey = other;
                        preyPriority = priority;
                    }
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
