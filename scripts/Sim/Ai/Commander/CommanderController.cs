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

    // Off: the weights stay where they started, so only the situation factor shapes the draw among the valid ones.
    public bool Learning { get; init; } = true;

    // The learned stance weights. Pass in the weights of an earlier match's Commander to keep learning across
    // a series of matches (the same object goes on being updated); by default each match starts fresh.
    public StanceWeights Weights { get; init; } = new();
    public BuildUtility Builder { get; init; } = new();

    public float RoundSeconds { get; init; } = 20f;
    // An Assault whose Breakers never set off gives up after this long. Once they have, it lasts until the
    // push is over, so the escorts don't leave mid-push.
    public float AssaultSeconds { get; init; } = 45f;
    public float MinStanceSeconds { get; init; } = 10f;

    // When an enemy push shows up mid-round, the round ends once it has lasted this long (sooner than
    // MinStanceSeconds) and the commander draws a stance again, with Intercept now allowed.
    public float PushRepickSeconds { get; init; } = 5f;

    // Assault only when our army is worth at least this share of the enemy ants seen near their nest.
    public float AssaultRatio { get; init; } = 1f;


    // Once the enemy nest and some food are known, Explore is only allowed below this share explored.
    public float ExploreUntil { get; init; } = 0.7f;

    // A round cut short by an emergency, or still running when the match ends, is only scored if it lasted
    // this long.
    public float MinScoredSeconds { get; init; } = 5f;

    // Rolling window (seconds) used to estimate the colony's recent food income rate.
    public float IncomeWindowSeconds { get; init; } = 60f;

    // Round scoring adjustments: own nest damage in Defend and Intercept rounds (2 in others), a Raid's
    // Worker kills (instead of their cost of 1), credit per food delivered in Expand rounds, and how much of an
    // Assault's result the Amass before it shares.
    public float NestTakenInDefence { get; init; } = 0.5f;
    public float RaidWorkerKillValue { get; init; } = 3f;
    public float ExpandDeliveryCredit { get; init; } = 0.2f;
    public float AmassShare { get; init; } = 0.5f;

    // Divides the round's gain (in food) before the logistic curve turns it into a 0-1 fitness.
    public float FitnessScale { get; init; } = 15f;

    public record Round(int Number, Stance Stance, float Start, float End, float Gain, float Fitness, bool Judged, string Note);

    public List<Round> History { get; } = new();

    private class Running
    {
        public int Number;
        public Stance Stance;
        public float Start;
        public float UsualRate;
        public string Reason;
        public int KillValue, LossValue, Deliveries, PilesKnown, WorkerKills;
        public float EnemyNestHp, MyNestHp;
        public bool EnemyNestKnown;
        public bool Rescout;
        public bool PushSeen;

        // An Assault round's Breakers have set off for the enemy nest.
        public bool OurPushStarted;
    }

    private Running _round;
    private bool _emergency;

    // For the HUD: the round being played (0 before the first), when it started, whether the emergency
    // override is in charge, and each allowed stance's chance at the last pick (empty for forced rounds).
    public int RoundNumber => _round?.Number ?? 0;
    public float RoundStart => _round?.Start ?? 0f;
    public bool InEmergency => _emergency;
    public IReadOnlyList<(Stance Stance, float Chance)> LastPickChances => _lastPickChances;
    private List<(Stance Stance, float Chance)> _lastPickChances = new();

    // How long a round of this stance lasts at most.
    public float RoundLength(Stance stance) => stance == Stance.Assault ? AssaultSeconds : RoundSeconds;

    // The current round is an Assault whose Breakers have set off: it lasts until the push is over.
    public bool AssaultPushing => _round is { Stance: Stance.Assault, OurPushStarted: true };
    private int _rounds;
    private Random _rng;
    private readonly Queue<(float Time, int Deliveries)> _deliveryHistory = new();

    public TeamOrders Decide(WorldSnapshot world)
    {
        _rng ??= new Random(world.Settings.Seed * 7919 + (int)world.Team * 104729 + 1);
        RecordDeliveries(world);
        var orders = new TeamOrders();

        float enemyAtTheirNest = world.Board.EnemyAtTheirNestRecent;
        ChooseStance(world, enemyAtTheirNest, orders);

        if (world.MyBuildQueue.Count == 0 && world.MyPopulation < world.Settings.PopulationCap
            && Builder.Choose(world, orders.Stance ?? world.Stance) is { } build
            && world.MyFood >= world.Settings.Stats(build.Type).Cost)
        {
            orders.Builds.Add(new BuildRequest(build.Type, build.Reason));
        }

        return orders;
    }

    // The round still running when the match ends (often the Assault that won it) is scored too, so the
    // weights, and any learning carried into the next match, see it.
    public void MatchOver(WorldSnapshot world)
    {
        if (_round != null)
            Finish(world, world.ElapsedSeconds - _round.Start >= MinScoredSeconds, "match ended");
    }

    private void ChooseStance(WorldSnapshot world, float enemyAtTheirNest, TeamOrders orders)
    {
        Blackboard board = world.Board;
        float now = world.ElapsedSeconds;

        // Emergency outranks everything (dual utility): defend whatever the plan was.
        if (board.Emergency)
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
        else if (PushInterrupts(world))
        {
            Finish(world, judged: true, note: "cut short by an enemy push");
            Begin(world, PickStance(world, enemyAtTheirNest, out string why), "new enemy push: " + why);
        }
        else if (RoundOver(world))
        {
            Finish(world, judged: true, note: null);
            Begin(world, PickStance(world, enemyAtTheirNest, out string why), why);
        }

        orders.Stance = _round.Stance;
        orders.StanceReason = _round.Reason;
    }

    // An enemy push showed up during this round (it wasn't known when the round began) and the round has
    // lasted PushRepickSeconds: draw again so Intercept gets its chance. Our own Assault carries on, since
    // its breakers keep walking whatever we do; an Intercept round is already meeting it.
    private bool PushInterrupts(WorldSnapshot world) =>
        world.Board.PushBreakers > 0 && !_round.PushSeen
        && _round.Stance is not (Stance.Intercept or Stance.Assault)
        && world.ElapsedSeconds - _round.Start >= PushRepickSeconds;

    private bool RoundOver(WorldSnapshot world)
    {
        if (_round.Stance == Stance.Assault && world.Board.OurPushBreakers > 0)
            _round.OurPushStarted = true;

        // Our push is over (its Breakers are all dead): pick again rather than send new Breakers after it
        // one at a time.
        if (_round.Stance == Stance.Assault && _round.OurPushStarted && world.Board.OurPushBreakers == 0)
            return true;

        // No Breakers at all: nothing to assault with.
        if (_round.Stance == Stance.Assault && world.MyLiving(AntType.Breaker) == 0)
            return true;

        float length = world.ElapsedSeconds - _round.Start;
        if (length < MinStanceSeconds)
            return false;

        return _round.Stance switch
        {
            // The push is over (stopped, or out of sight).
            Stance.Intercept when world.Board.PushBreakers == 0 => true,
            // Found what matters.
            Stance.Explore when !ExploreAllowed(world) => true,
            // The push is underway: no time limit (it ends above, once the push is over).
            Stance.Assault when _round.OurPushStarted => false,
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
        // Amass stages an Assault, which needs Breakers: without one, a strike group would just stand in
        // the field.
        int breakers = world.MyLiving(AntType.Breaker);
        if (world.EnemyNestKnown && breakers > 0)
            allowed.Add(Stance.Amass);
        if (world.EnemyNestKnown || board.EnemyGatherers.Count > 0)
            allowed.Add(Stance.Raid);
        // Never attack blind: we must have looked at the enemy nest recently.
        if (world.EnemyNestKnown && !board.RescoutNeeded && breakers > 0
            && board.MyArmyValue >= AssaultRatio * enemyAtTheirNest)
            allowed.Add(Stance.Assault);
        // Enemy breakers are out of their base.
        if (board.PushBreakers > 0)
            allowed.Add(Stance.Intercept);
        return allowed.OrderBy(s => s).ToList();
    }

    // Scouting is worth a whole round while the enemy nest or food is unknown, much of the map is unseen,
    // or we haven't looked at the enemy nest for a while (a re-scout).
    private bool ExploreAllowed(WorldSnapshot world) =>
        !world.EnemyNestKnown || world.Board.KnownFood == 0 || world.ExploredFraction < ExploreUntil
        || world.Board.RescoutNeeded;

    /// <summary>
    /// How the situation scales a stance's chance on top of its learned weight. Defend becomes more likely
    /// with enemies near our base (home danger h from 0 to 1); enemies at their own base or still out in
    /// the field don't count. Intercept starts at 3x, so it's the likely pick when a push shows up, and grows
    /// further the closer the push is to our nest (closeness c from 0 to 1). Assault gets a boost when Breakers
    /// are already staged at the rally point, so Amass naturally flows into an attack. With the enemy army
    /// stronger than ours (danger level d from 0 to 1), Expand and Raid become less likely.
    /// </summary>
    public static float SituationFactor(Stance stance, Blackboard board) => stance switch
    {
        Stance.Defend => 1f + 2f * board.HomeDanger,
        Stance.Expand or Stance.Raid => 1f / (1f + 2f * board.DangerLevel),
        Stance.Assault => board.StrikeGroupBreakers >= 2f * board.ColonyScale ? 2.5f
            : board.StrikeGroupBreakers >= board.ColonyScale ? 1.5f : 1f,
        Stance.Intercept => 3f + 3f * board.PushCloseness,
        _ => 1f,
    };

    private Stance PickStance(WorldSnapshot world, float enemyAtTheirNest, out string why)
    {
        List<Stance> allowed = AllowedStances(world, enemyAtTheirNest);
        Blackboard board = world.Board;
        Stance pick = Weights.Pick(allowed, _rng, s => SituationFactor(s, board));
        float total = allowed.Sum(s => Weights[s] * SituationFactor(s, board));
        _lastPickChances = allowed.Select(s => (s, Weights[s] * SituationFactor(s, board) / total)).ToList();
        string push = board.PushBreakers > 0 ? $", enemy push of {board.PushBreakers} breakers {board.PushCloseness * 100:0}% of the way to us" : "";
        why = $"danger {board.Danger:0.0}, home danger {board.HomeDanger:0.00}{push}, picked from {string.Join(", ", allowed.Select(s => $"{s} {Weights[s] * SituationFactor(s, board) / total * 100:0}%"))}";
        return pick;
    }

    private void RecordDeliveries(WorldSnapshot world)
    {
        _deliveryHistory.Enqueue((world.ElapsedSeconds, world.MyDeliveries));
        while (_deliveryHistory.Count > 1 && world.ElapsedSeconds - _deliveryHistory.Peek().Time > IncomeWindowSeconds)
            _deliveryHistory.Dequeue();
    }

    private float RecentDeliveryRate(WorldSnapshot world)
    {
        if (_deliveryHistory.Count < 2)
            return world.ElapsedSeconds > 1f ? world.MyDeliveries / world.ElapsedSeconds : 0f;

        (float oldestTime, int oldestDeliveries) = _deliveryHistory.Peek();
        float span = world.ElapsedSeconds - oldestTime;
        return span > 1f ? (world.MyDeliveries - oldestDeliveries) / span : 0f;
    }

    private void Begin(WorldSnapshot world, Stance stance, string reason)
    {
        _rounds++;
        _round = new Running
        {
            Number = _rounds,
            Stance = stance,
            Start = world.ElapsedSeconds,
            UsualRate = RecentDeliveryRate(world),
            Reason = $"round {_rounds}: {reason}",
            KillValue = world.MyKillValue,
            WorkerKills = world.MyWorkerKills,
            LossValue = world.MyLossValue,
            Deliveries = world.MyDeliveries,
            PilesKnown = world.Food.Count,
            EnemyNestHp = world.EnemyNestHp,
            MyNestHp = world.MyNestHp,
            EnemyNestKnown = world.EnemyNestKnown,
            Rescout = world.Board.RescoutNeeded,
            PushSeen = world.Board.PushBreakers > 0,
        };
    }

    /// <summary>
    /// Scores the round and updates the weights. The gain is measured in food:
    /// enemy value killed - our value lost + 2 x nest damage dealt - 2 x nest damage taken (0.5 x in Defend
    /// and Intercept rounds) + 0.5 x (food delivered - what our recent income rate would have brought in);
    /// plus, for Explore rounds, 4 per pile found, 15 for finding the enemy nest and 5 for a finished
    /// re-scout; for Raid rounds, 2 more per enemy Worker killed (3 each in all); for Expand rounds, 0.2 per
    /// food delivered. An Amass just before an Assault shares the Assault's result at half strength.
    /// A logistic curve turns it into a fitness from 0 to 1, with 0.5 for no gain.
    /// Round 1 (the forced opening scout) is never judged, so Explore doesn't start inflated.
    /// </summary>
    private void Finish(WorldSnapshot world, bool judged, string note)
    {
        Running e = _round;
        _round = null;

        float length = world.ElapsedSeconds - e.Start;
        float usualIncome = e.UsualRate * length;
        // Defend and Intercept rounds are thrown at an attack already underway, so the nest damage that gets
        // through counts for less there; otherwise a round that stops most of a push still scores badly.
        float nestTakenWeight = e.Stance is Stance.Defend or Stance.Intercept ? NestTakenInDefence : 2f;
        int delivered = world.MyDeliveries - e.Deliveries;
        float gain = (world.MyKillValue - e.KillValue) - (world.MyLossValue - e.LossValue)
                     + 2f * (e.EnemyNestHp - world.EnemyNestHp) - nestTakenWeight * (e.MyNestHp - world.MyNestHp)
                     + 0.5f * (delivered - usualIncome);
        // A Raid's Worker kills count as RaidWorkerKillValue each (the income the enemy loses), not the
        // Worker's cost of 1.
        if (e.Stance == Stance.Raid)
            gain += (RaidWorkerKillValue - 1f) * (world.MyWorkerKills - e.WorkerKills);
        // A quiet Expand round is measured against our usual income, so it scores about even and would slowly
        // lose weight to rounds with fighting. A small credit for what it delivered keeps it in the mix.
        if (e.Stance == Stance.Expand)
            gain += ExpandDeliveryCredit * delivered;
        if (e.Stance == Stance.Explore)
            gain += 4f * (world.Food.Count - e.PilesKnown) + (world.EnemyNestKnown && !e.EnemyNestKnown ? 15f : 0f)
                    + (e.Rescout && !world.Board.RescoutNeeded ? 5f : 0f);
        float fitness = 1f / (1f + MathF.Exp(-gain / FitnessScale));

        bool updateWeights = judged && Learning && e.Number > 1;
        if (e.Number == 1 && note == null)
            note = "opening scout";

        if (updateWeights)
        {
            Weights.Reward(e.Stance, fitness);

            // An Assault is set up by Amass, so a recent Amass shares the Assault's result, at half strength:
            // a failed push is mostly the Assault's fault, not the staging's.
            if (e.Stance == Stance.Assault && History.TakeLast(2).Any(r => r.Stance == Stance.Amass))
                Weights.Reward(Stance.Amass, Weights.BreakEven + AmassShare * (fitness - Weights.BreakEven));
        }

        History.Add(new Round(e.Number, e.Stance, e.Start, world.ElapsedSeconds, gain, fitness, updateWeights, note));
    }


}
