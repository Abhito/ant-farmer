using System;
using System.Collections.Generic;
using System.Linq;
using AntFarmer.Sim.Ai;
using Godot;

namespace AntFarmer.Sim;

public enum MatchEnd
{
    NestDestroyed,
    TimeUp,
}

/// <summary>
/// The full game state for one match, advanced one fixed tick at a time. It never reads frame time,
/// so a match plays out the same whether drawn, sped up, or run headless.
/// </summary>
public class Simulation
{
    public MapData Map { get; }
    public MatchSettings Settings { get; }
    public Pathfinder Pathfinder { get; }

    // Routes for the two sides can differ in the last decimal places, so costs this close count as a tie.
    public const float TieTolerance = 0.001f;

    public int Tick { get; private set; }
    public float ElapsedSeconds => Tick / (float)Settings.TicksPerSecond;
    public float RemainingSeconds => Mathf.Max(0f, Settings.MatchSeconds - ElapsedSeconds);

    public IReadOnlyList<FoodPile> Food => _food;
    private readonly List<FoodPile> _food;

    public IReadOnlyList<Ant> Ants => _ants;
    private readonly List<Ant> _ants = new();

    public IReadOnlyDictionary<Team, float> NestHp => _nestHp;
    private readonly Dictionary<Team, float> _nestHp = new();

    // All food brought home this match. Breaks ties when time runs out.
    public IReadOnlyDictionary<Team, int> Deliveries => _deliveries;
    private readonly Dictionary<Team, int> _deliveries = new() { [Team.Red] = 0, [Team.Blue] = 0 };

    // Food a team has to spend on new ants.
    public IReadOnlyDictionary<Team, int> FoodBank => _foodBank;
    private readonly Dictionary<Team, int> _foodBank = new();

    // Ants already paid for, built one at a time from the front.
    private readonly Dictionary<Team, List<AntType>> _buildQueue = new() { [Team.Red] = new(), [Team.Blue] = new() };
    private readonly Dictionary<Team, int> _buildTicksLeft = new() { [Team.Red] = 0, [Team.Blue] = 0 };

    // Used to rotate new ants through the nest cells.
    private readonly Dictionary<Team, int> _built = new() { [Team.Red] = 0, [Team.Blue] = 0 };

    public IReadOnlyDictionary<Team, int> Kills => _kills;
    private readonly Dictionary<Team, int> _kills = new() { [Team.Red] = 0, [Team.Blue] = 0 };

    private readonly List<(Ant Biter, Ant Target)> _pendingBites = new();
    private readonly List<Ant> _pendingNestHits = new();

    public IReadOnlyDictionary<Team, int> RoleChanges => _roleChanges;
    private readonly Dictionary<Team, int> _roleChanges = new() { [Team.Red] = 0, [Team.Blue] = 0 };

    private readonly Dictionary<Team, ITeamController> _controllers = new();

    // Fires when an ant's order actually changes, with the AI's reason.
    public event Action<Simulation, Ant, string> RoleChanged;

    public event Action<Simulation, Ant> AntBuilt;

    // Rolled from the seed. Piles near a nest regrow slower than RegrowSeconds.
    public int PileSize { get; }
    public float RegrowSeconds { get; }
    public float DefendLeash { get; }

    // All randomness in a match comes from here, so the same seed replays the same match.
    private readonly Random _rng;

    public bool IsOver { get; private set; }

    // Null for a draw or while the match is running.
    public Team? Winner { get; private set; }
    public MatchEnd? EndReason { get; private set; }

    public event Action<Simulation> MatchEnded;

    public Simulation(MapData map, MatchSettings settings)
    {
        Map = map;
        Settings = settings;
        Pathfinder = new Pathfinder(map, settings.ClimbCost);

        _rng = new Random(settings.Seed);
        PileSize = _rng.Next(settings.MinPileSize, settings.MaxPileSize + 1);
        RegrowSeconds = Mathf.Lerp(settings.MinRegrowSeconds, settings.MaxRegrowSeconds, (float)_rng.NextDouble());
        DefendLeash = Mathf.Lerp(settings.MinDefendLeash, settings.MaxDefendLeash, (float)_rng.NextDouble());

        // Copy the food so the map can be reused for the next match.
        _food = map.Food
            .Select(f => new FoodPile { Id = f.Id, Cell = f.Cell, Amount = PileSize, StartAmount = PileSize })
            .ToList();
        SetRegrowTimes();

        foreach (Team team in Enum.GetValues<Team>())
        {
            _nestHp[team] = settings.NestHp;
            _foodBank[team] = settings.StartFood;
        }

        SpawnAnts();
    }

    public static Team Opponent(Team team) => team == Team.Red ? Team.Blue : Team.Red;

    public AntStats Stats(Ant ant) => Settings.Stats(ant.Type);

    // Scales each pile's regrow time from the base (farthest from any nest) up to NearNestRegrowFactor (closest).
    private void SetRegrowTimes()
    {
        float NestDistance(FoodPile pile) => Enum.GetValues<Team>().Min(team => DistanceFromNest(team, pile.Cell));
        float nearest = _food.Min(NestDistance);
        float farthest = _food.Max(NestDistance);

        foreach (FoodPile pile in _food)
        {
            float closeness = farthest > nearest ? (farthest - NestDistance(pile)) / (farthest - nearest) : 0f;
            pile.RegrowSeconds = RegrowSeconds * Mathf.Lerp(1f, Settings.NearNestRegrowFactor, closeness);
        }
    }

    // Food still in piles, not counting food being carried.
    public int FoodRemaining => _food.Sum(f => f.Amount);

    public Ant AntById(int id) => id >= 0 && id < _ants.Count ? _ants[id] : null;

    public FoodPile FoodById(int id) => _food.FirstOrDefault(f => f.Id == id);

    public int AliveCount(Team team) => _ants.Count(a => a.Team == team && !a.IsDead);

    public IReadOnlyList<AntType> BuildQueue(Team team) => _buildQueue[team];

    public float BuildSecondsLeft(Team team) =>
        _buildQueue[team].Count == 0 ? 0f : _buildTicksLeft[team] / (float)Settings.TicksPerSecond;

    // Living ants plus ants waiting to be built. Can't go over PopulationCap.
    public int Population(Team team) => AliveCount(team) + _buildQueue[team].Count;

    // What the living ants cost. Breaks ties when time runs out.
    public int ArmyValue(Team team) => _ants.Where(a => a.Team == team && !a.IsDead).Sum(a => Stats(a).Cost);

    private int Ticks(float seconds) => Mathf.RoundToInt(seconds * Settings.TicksPerSecond);

    // seconds, plus or minus up to jitter.
    private float Jittered(float seconds, float jitter) => seconds + ((float)_rng.NextDouble() * 2f - 1f) * jitter;

    private void SpawnAnts()
    {
        var army = new List<AntType>();
        army.AddRange(Enumerable.Repeat(AntType.Worker, Settings.StartWorkers));
        army.AddRange(Enumerable.Repeat(AntType.Soldier, Settings.StartSoldiers));
        army.AddRange(Enumerable.Repeat(AntType.Breaker, Settings.StartBreakers));

        foreach (Team team in Enum.GetValues<Team>())
        {
            List<Vector2I> nest = Map.Nests[team];
            List<Vector2I> cells = Enumerable.Range(0, army.Count).Select(i => nest[i % nest.Count])
                .OrderBy(_ => _rng.Next()).ToList();

            for (int i = 0; i < army.Count; i++)
                _ants.Add(new Ant(_ants.Count, team, army[i], Settings.Stats(army[i]).Hp, cells[i]));
        }
    }

    public void Step()
    {
        if (IsOver)
            return;

        Tick++;

        float distancePerTick = Settings.AntSpeed / Settings.TicksPerSecond;

        foreach (FoodPile pile in _food)
        {
            if (pile.IsRegrowing && --pile.RegrowTicksLeft == 0)
                pile.Amount = Math.Max(pile.Amount, pile.StartAmount);
        }

        foreach (Team team in Enum.GetValues<Team>())
            ProgressBuild(team);

        // Ants sense each other from these start-of-tick values, so update order doesn't matter.
        foreach (Ant ant in _ants)
        {
            ant.PreviousPosition = ant.Position;
            ant.PreviousCell = ant.Cell;
            ant.WasCarrying = ant.CarryingFood;
        }

        if ((Tick - 1) % Settings.DecisionTicks == 0)
            RunControllers();

        // Earlier ants win ties (like the last unit of food), so flip the order each tick.
        bool reverse = Tick % 2 == 1;
        for (int i = 0; i < _ants.Count; i++)
        {
            Ant ant = _ants[reverse ? _ants.Count - 1 - i : i];

            if (ant.IsDead)
                continue;

            if (ant.BiteCooldownLeft > 0)
                ant.BiteCooldownLeft--;

            float speed = distancePerTick * Stats(ant).Speed * (ant.CarryingFood ? Settings.CarrySpeedFactor : 1f);
            ant.Advance(speed, Pathfinder);
            RunBehavior(ant);
        }

        ResolveAttacks();
        CheckForEnd();
    }

    private void RunBehavior(Ant ant)
    {
        switch (ant.Order.Role)
        {
            case Role.Gather:
                GatherBehavior.Update(ant, this);
                break;
            case Role.Defend:
                DefendBehavior.Update(ant, this);
                break;
            case Role.Intercept:
                InterceptBehavior.Update(ant, this);
                break;
            case Role.AttackNest:
                AttackNestBehavior.Update(ant, this);
                break;
            case Role.Rally:
                RallyBehavior.Update(ant, this);
                break;
        }
    }

    // Null leaves the side's ants on their current orders.
    public void SetController(Team team, ITeamController controller)
    {
        if (controller == null)
            _controllers.Remove(team);
        else
            _controllers[team] = controller;
    }

    public ITeamController Controller(Team team) => _controllers.GetValueOrDefault(team);

    private void RunControllers()
    {
        // Take both snapshots first so neither side sees the other's new orders.
        var snapshots = _controllers.Keys.ToDictionary(team => team, team => WorldSnapshot.Capture(this, team));

        foreach (Team team in Enum.GetValues<Team>())
        {
            if (!_controllers.TryGetValue(team, out ITeamController controller))
                continue;

            TeamOrders orders = controller.Decide(snapshots[team]);
            foreach (AntCommand command in orders.Commands)
                GiveOrder(team, command.AntId, command.Order, command.Reason);
            foreach (BuildRequest build in orders.Builds)
                RequestBuild(team, build.Type);
        }
    }

    /// <summary>Pays for an ant and adds it to the build queue. False if the team can't pay or is at the cap.</summary>
    public bool RequestBuild(Team team, AntType type)
    {
        int cost = Settings.Stats(type).Cost;
        if (IsOver || _foodBank[team] < cost || Population(team) >= Settings.PopulationCap)
            return false;

        _foodBank[team] -= cost;
        _buildQueue[team].Add(type);
        if (_buildQueue[team].Count == 1)
            _buildTicksLeft[team] = BuildTicks(type);

        return true;
    }

    private int BuildTicks(AntType type) => Math.Max(1, Ticks(Settings.Stats(type).BuildSeconds));

    private void ProgressBuild(Team team)
    {
        List<AntType> queue = _buildQueue[team];
        if (queue.Count == 0 || --_buildTicksLeft[team] > 0)
            return;

        AntType type = queue[0];
        queue.RemoveAt(0);
        if (queue.Count > 0)
            _buildTicksLeft[team] = BuildTicks(queue[0]);

        // Nest cells are sorted center-out, so both sides place new ants alike.
        List<Vector2I> nest = Map.Nests[team];
        var ant = new Ant(_ants.Count, team, type, Settings.Stats(type).Hp, nest[_built[team]++ % nest.Count]);
        _ants.Add(ant);
        AntBuilt?.Invoke(this, ant);
    }

    /// <summary>
    /// Gives an ant a new order, which applies at once. Orders the ant's type doesn't follow,
    /// and orders for dead or enemy ants, are ignored.
    /// </summary>
    public bool GiveOrder(Team team, int antId, RoleOrder order, string reason = null)
    {
        Ant ant = AntById(antId);
        if (ant == null || ant.Team != team || ant.IsDead || !AntTypes.Accepts(ant.Type, order.Role))
            return false;

        if (ant.SetOrder(order))
        {
            _roleChanges[ant.Team]++;
            RoleChanged?.Invoke(this, ant, reason);
        }

        return true;
    }

    public bool IsAtNest(Ant ant) => Map.Nests[ant.Team].Contains(ant.Cell);

    public float DistanceFromNest(Team team, Vector2 point) => Map.Nests[team].Min(cell => point.DistanceTo(cell));

    public bool CanAttack(Ant biter, Ant target) =>
        biter.Team != target.Team && !target.IsDead && Stats(biter).AntDamage > 0f;

    /// <summary>Declares a bite if it's allowed. All attacks resolve together at the end of the tick.</summary>
    public bool TryBite(Ant biter, Ant target)
    {
        if (IsOver || target == null || biter.IsDead || biter.BiteCooldownLeft > 0 || !CanAttack(biter, target))
            return false;
        if (biter.PreviousPosition.DistanceTo(target.PreviousPosition) > Settings.BiteRange)
            return false;

        _pendingBites.Add((biter, target));
        return true;
    }

    /// <summary>Declares a hit on the enemy nest if the ant is close enough and can damage it.</summary>
    public bool TryHitNest(Ant ant)
    {
        if (IsOver || ant.IsDead || ant.BiteCooldownLeft > 0 || Stats(ant).NestDamage <= 0f)
            return false;
        if (DistanceFromNest(Opponent(ant.Team), ant.PreviousPosition) > Settings.BiteRange)
            return false;

        _pendingNestHits.Add(ant);
        return true;
    }

    // All damage this tick lands at once, so an ant killed this tick still gets its own attack in.
    private void ResolveAttacks()
    {
        var damage = new Dictionary<Ant, float>();
        var firstBiter = new Dictionary<Ant, Ant>();

        foreach ((Ant biter, Ant target) in _pendingBites)
        {
            biter.BiteCooldownLeft = Ticks(Jittered(Settings.BiteCooldownSeconds, Settings.BiteCooldownJitter));
            damage[target] = damage.GetValueOrDefault(target) + Stats(biter).AntDamage;
            firstBiter.TryAdd(target, biter);
        }

        foreach (Ant ant in _pendingNestHits)
        {
            ant.BiteCooldownLeft = Ticks(Jittered(Settings.BiteCooldownSeconds, Settings.BiteCooldownJitter));
            Team enemy = Opponent(ant.Team);
            _nestHp[enemy] = Mathf.Max(0f, _nestHp[enemy] - Stats(ant).NestDamage);
            damage[ant] = damage.GetValueOrDefault(ant) + Settings.NestRecoil;
        }

        foreach ((Ant ant, float amount) in damage)
        {
            ant.Hp -= amount;
            if (!ant.IsDead)
                continue;

            // Only deaths from bites count as kills, not ants worn down by hitting the nest.
            if (firstBiter.TryGetValue(ant, out Ant killer))
            {
                killer.Kills++;
                _kills[killer.Team]++;
            }

            if (ant.CarryingFood && ant.CarriedFrom != null)
                ant.CarriedFrom.Amount++;

            ant.Kill();
        }

        _pendingBites.Clear();
        _pendingNestHits.Clear();
    }

    public bool TakeFood(FoodPile pile)
    {
        if (IsOver || pile.Amount <= 0)
            return false;

        pile.Amount--;
        if (pile.Amount == 0 && !pile.IsRegrowing)
            pile.RegrowTicksLeft = Ticks(pile.RegrowSeconds);

        return true;
    }

    public void DeliverCarried(Ant ant)
    {
        if (!ant.CarryingFood)
            return;

        ant.CarryingFood = false;
        ant.CarriedFrom = null;
        ant.TargetFood = null;
        if (IsOver)
            return;

        _deliveries[ant.Team]++;
        _foodBank[ant.Team]++;
    }

    private void CheckForEnd()
    {
        bool redDown = _nestHp[Team.Red] <= 0f;
        bool blueDown = _nestHp[Team.Blue] <= 0f;

        if (redDown || blueDown)
            End(redDown && blueDown ? null : redDown ? Team.Blue : Team.Red, MatchEnd.NestDestroyed);
        else if (Tick >= Settings.MatchTicks)
            End(TiebreakWinner(), MatchEnd.TimeUp);
    }

    // More nest HP, then more army value alive, then more food delivered.
    private Team? TiebreakWinner()
    {
        int Compare(float red, float blue) => Mathf.Abs(red - blue) < TieTolerance ? 0 : red > blue ? 1 : -1;

        int result = Compare(_nestHp[Team.Red], _nestHp[Team.Blue]);
        if (result == 0)
            result = Compare(ArmyValue(Team.Red), ArmyValue(Team.Blue));
        if (result == 0)
            result = Compare(_deliveries[Team.Red], _deliveries[Team.Blue]);

        return result == 0 ? null : result > 0 ? Team.Red : Team.Blue;
    }

    private void End(Team? winner, MatchEnd reason)
    {
        IsOver = true;
        Winner = winner;
        EndReason = reason;
        MatchEnded?.Invoke(this);
    }
}
