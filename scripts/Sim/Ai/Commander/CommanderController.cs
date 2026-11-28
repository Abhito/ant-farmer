using System;
using System.Collections.Generic;
using System.Linq;

namespace AntFarmer.Sim.Ai.Commander;

/// <summary>
/// The colony's top-level AI (Millington §6.4.1, multi-tier AI). It never orders single ants. It decides
/// what to build (BuildUtility) and sets the colony's stance, and each ant chooses its own actions within
/// that stance (AntBrain).
///
/// The stance is chosen in rounds. An emergency at our nest forces Defend. Otherwise the commander picks
/// a stance among the ones that make sense right now, with chances from learned weights (dynamic scripting,
/// see StanceWeights), and holds it for a round. At the end of the round it scores how things went
/// and updates that stance's weight. All numbers are documented in docs/AI.md.
/// </summary>
public class CommanderController : ITeamController
{
    public string Name => (Learning ? "Commander" : "Commander, no learning") + (Builder.UseAutonomous ? ", autonomous" : "");

    // Off: the weights stay where they started, so stances are picked at random among the valid ones.
    public bool Learning { get; init; } = true;

    public StanceWeights Weights { get; } = new();
    public BuildUtility Builder { get; init; } = new();

    public float RoundSeconds { get; init; } = 20f;
    public float AssaultSeconds { get; init; } = 45f;
    public float MinStanceSeconds { get; init; } = 10f;

    // Assault only when our army is worth at least this share of the enemy ants seen near their nest.
    public float AssaultRatio { get; init; } = 1f;


    // Once the enemy nest and some food are known, Explore is only allowed below this share explored.
    public float ExploreUntil { get; init; } = 0.7f;

    // A round cut short by an emergency is only scored if it lasted this long.
    public float MinScoredSeconds { get; init; } = 5f;

    // Divides the round's gain (in food) before the logistic curve turns it into a 0-1 fitness.
    public float FitnessScale { get; init; } = 15f;

    public record Round(int Number, Stance Stance, float Start, float End, float Gain, float Fitness, bool Judged, string Note);

    public List<Round> History { get; } = new();

    private class Running
    {
        public int Number;
        public Stance Stance;
        public float Start;
        public string Reason;
        public int KillValue, LossValue, Deliveries, PilesKnown;
        public float EnemyNestHp, MyNestHp;
        public bool EnemyNestKnown;
        public bool Rescout;
    }

    private Running _round;
    private bool _emergency;
    private int _rounds;
    private Random _rng;

    public TeamOrders Decide(WorldSnapshot world)
    {
        _rng ??= new Random(world.Settings.Seed * 7919 + (int)world.Team * 104729 + 1);
        var orders = new TeamOrders();

        float enemyAtTheirNest = world.Board.EnemyAtTheirNestRecent;
        ChooseStance(world, enemyAtTheirNest, orders);

        if (world.MyBuildQueue.Count == 0 && world.MyPopulation < world.Settings.PopulationCap
            && Builder.Choose(world) is { } build
            && world.MyFood >= world.Settings.Stats(build.Type).Cost)
        {
            orders.Builds.Add(new BuildRequest(build.Type, build.Reason));
        }

        return orders;
    }

    private void ChooseStance(WorldSnapshot world, float enemyAtTheirNest, TeamOrders orders)
    {
        Blackboard board = world.Board;
        float now = world.ElapsedSeconds;

        // Emergency outranks everything (dual utility): defend whatever the plan was.
        if (board.ThreatsAtHome > 0 && board.ThreatValueAtHome > board.FightersValueAtHome)
        {
            if (!_emergency)
            {
                _emergency = true;
                if (_round != null)
                    Finish(world, now - _round.Start >= MinScoredSeconds, "cut short by an emergency");
            }
            orders.Stance = Stance.Defend;
            orders.StanceReason = $"emergency: enemy worth {board.ThreatValueAtHome:0} at our nest, our fighters there {board.FightersValueAtHome:0}";
            return;
        }
        _emergency = false;

        if (_round == null)
        {
            // Every match starts by scouting.
            if (History.Count == 0)
                Begin(world, Stance.Explore, "every match starts by scouting");
            else
                Begin(world, PickStance(world, enemyAtTheirNest, out string why), why);
        }
        else if (RoundOver(world))
        {
            Finish(world, judged: true, note: null);
            Begin(world, PickStance(world, enemyAtTheirNest, out string why), why);
        }

        orders.Stance = _round.Stance;
        orders.StanceReason = _round.Reason;
    }

    private bool RoundOver(WorldSnapshot world)
    {
        float length = world.ElapsedSeconds - _round.Start;
        if (length < MinStanceSeconds)
            return false;

        return _round.Stance switch
        {
            // Found what matters.
            Stance.Explore when !ExploreAllowed(world) => true,
            // The breakers are spent.
            Stance.Assault when world.Board.MyBreakers == 0 => true,
            Stance.Assault => length >= AssaultSeconds,
            _ => length >= RoundSeconds,
        };
    }

    // The stances that make sense right now.
    public List<Stance> AllowedStances(WorldSnapshot world, float enemyAtTheirNest)
    {
        Blackboard board = world.Board;
        var allowed = new List<Stance> { Stance.Defend };
        if (ExploreAllowed(world))
            allowed.Add(Stance.Explore);
        if (board.KnownFood > 0)
            allowed.Add(Stance.Expand);
        if (world.EnemyNestKnown)
            allowed.Add(Stance.Amass);
        if (world.EnemyNestKnown || board.EnemyGatherers.Count > 0)
            allowed.Add(Stance.Raid);
        // Never attack blind: we must have looked at the enemy nest recently.
        if (world.EnemyNestKnown && !board.RescoutNeeded && board.MyBreakers > 0
            && board.MyArmyValue >= AssaultRatio * enemyAtTheirNest)
            allowed.Add(Stance.Assault);
        return allowed.OrderBy(s => s).ToList();
    }

    // Scouting is worth a whole round while the enemy nest or food is unknown, much of the map is unseen,
    // or we haven't looked at the enemy nest for a while (a re-scout).
    private bool ExploreAllowed(WorldSnapshot world) =>
        !world.EnemyNestKnown || world.Board.KnownFood == 0 || world.ExploredFraction < ExploreUntil
        || world.Board.RescoutNeeded;

    /// <summary>
    /// How the situation scales a stance's chance on top of its learned weight. With the enemy stronger
    /// than us (danger level d from 0 to 1), Defend becomes more likely and Expand and Raid less likely.
    /// </summary>
    public static float SituationFactor(Stance stance, float dangerLevel) => stance switch
    {
        Stance.Defend => 1f + 2f * dangerLevel,
        Stance.Expand or Stance.Raid => 1f / (1f + 2f * dangerLevel),
        _ => 1f,
    };

    private Stance PickStance(WorldSnapshot world, float enemyAtTheirNest, out string why)
    {
        List<Stance> allowed = AllowedStances(world, enemyAtTheirNest);
        float danger = world.Board.DangerLevel;
        Stance pick = Weights.Pick(allowed, _rng, s => SituationFactor(s, danger));
        float total = allowed.Sum(s => Weights[s] * SituationFactor(s, danger));
        why = $"danger {world.Board.Danger:0.0}, picked from {string.Join(", ", allowed.Select(s => $"{s} {Weights[s] * SituationFactor(s, danger) / total * 100:0}%"))}";
        return pick;
    }

    private void Begin(WorldSnapshot world, Stance stance, string reason)
    {
        _rounds++;
        _round = new Running
        {
            Number = _rounds,
            Stance = stance,
            Start = world.ElapsedSeconds,
            Reason = $"round {_rounds}: {reason}",
            KillValue = world.MyKillValue,
            LossValue = world.MyLossValue,
            Deliveries = world.MyDeliveries,
            PilesKnown = world.Food.Count,
            EnemyNestHp = world.EnemyNestHp,
            MyNestHp = world.MyNestHp,
            EnemyNestKnown = world.EnemyNestKnown,
            Rescout = world.Board.RescoutNeeded,
        };
    }

    /// <summary>
    /// Scores the round and updates the weights. The gain is measured in food:
    /// enemy value killed - our value lost + 2 x (nest damage dealt - nest damage taken)
    /// + 0.5 x (food delivered - what our usual income rate would have brought in)
    /// and, for Explore rounds only, + 4 per pile found + 15 for finding the enemy nest.
    /// A logistic curve turns it into a fitness from 0 to 1, with 0.5 for no gain.
    /// </summary>
    private void Finish(WorldSnapshot world, bool judged, string note)
    {
        Running e = _round;
        _round = null;

        float length = world.ElapsedSeconds - e.Start;
        float usualIncome = e.Start > 0f ? e.Deliveries / e.Start * length : 0f;
        float gain = (world.MyKillValue - e.KillValue) - (world.MyLossValue - e.LossValue)
                     + 2f * (e.EnemyNestHp - world.EnemyNestHp) - 2f * (e.MyNestHp - world.MyNestHp)
                     + 0.5f * (world.MyDeliveries - e.Deliveries - usualIncome);
        if (e.Stance == Stance.Explore)
            gain += 4f * (world.Food.Count - e.PilesKnown) + (world.EnemyNestKnown && !e.EnemyNestKnown ? 15f : 0f)
                    + (e.Rescout && !world.Board.RescoutNeeded ? 5f : 0f);
        float fitness = 1f / (1f + MathF.Exp(-gain / FitnessScale));

        if (judged && Learning)
        {
            Weights.Reward(e.Stance, fitness);

            // An Assault is only possible after an Amass, so the Amass right before it shares the result.
            if (e.Stance == Stance.Assault && History.Count > 0 && History[^1].Stance == Stance.Amass)
                Weights.Reward(Stance.Amass, fitness);
        }

        History.Add(new Round(e.Number, e.Stance, e.Start, world.ElapsedSeconds, gain, fitness, judged && Learning, note));
    }


}
