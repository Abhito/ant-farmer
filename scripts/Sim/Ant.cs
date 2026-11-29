using System.Collections.Generic;
using Godot;

namespace AntFarmer.Sim;

/// <summary>One ant: type, health, position, path, and what it carries. Its behavior decides what it does.</summary>
public class Ant
{
    public int Id { get; }
    public Team Team { get; }
    public AntType Type { get; }

    public float Hp { get; set; }
    public float MaxHp { get; }

    // How much food it's carrying (at most its type's Carry).
    public int CarriedFood { get; set; }
    public bool CarryingFood => CarriedFood > 0;
    public FoodPile TargetFood { get; set; }

    // Where the carried food goes back to if the ant is killed.
    public FoodPile CarriedFrom { get; set; }

    public RoleOrder Order { get; private set; }

    public Ant ChaseTarget { get; set; }

    // The pushing Breaker this ant is escorting, if any. It sticks with that one until it dies.
    public Ant EscortedBreaker { get; set; }

    // Where this ant is scouting to, if it's exploring.
    public Vector2I? ExploreTarget { get; set; }

    // Its own AI's last scored options, for logs and the inspector.
    public Role? BestScoredAction { get; private set; }
    public IReadOnlyList<(Role Action, float Score)> DecisionScores => _decisionScores;
    private readonly List<(Role Action, float Score)> _decisionScores = new();

    public string Thought => BestScoredAction is not Role best
        ? ""
        : $"{AntBrain.ActionName(best)}: {string.Join(", ", _decisionScores.ConvertAll(s => $"{AntBrain.ActionName(s.Action)} {s.Score:0.00}"))}";

    public void SetDecision(Role best, List<(Role Action, float Score)> scores)
    {
        BestScoredAction = best;
        _decisionScores.Clear();
        _decisionScores.AddRange(scores);
    }

    public int OrderChangedTick { get; set; } = -1000;

    // The tick it died, or -1 while alive.
    public int DiedTick { get; set; } = -1;

    public int BiteCooldownLeft { get; set; }
    public int Kills { get; set; }

    // Dead ants stay dead.
    public bool IsDead => Hp <= 0f;

    // The last cell the ant fully reached.
    public Vector2I Cell { get; private set; }
    public Vector2I? Destination { get; private set; }

    public Vector2 Position => IsMidStep ? ((Vector2)Cell).Lerp(_path[_pathIndex], _stepProgress) : Cell;

    // State at the start of the tick. Other ants sense these, so update order doesn't matter.
    public Vector2 PreviousPosition { get; set; }
    public Vector2I PreviousCell { get; set; }
    public bool WasCarrying { get; set; }

    public Vector2 Heading { get; private set; } = Vector2.Right;

    public bool Arrived => _pathIndex >= _path.Count;

    private List<Vector2I> _path = new();
    private int _pathIndex;
    private float _stepProgress; // 0 to 1 along the step from Cell to the next path cell

    private bool IsMidStep => _pathIndex < _path.Count && _stepProgress > 0f;

    public Ant(int id, Team team, AntType type, float hp, Vector2I cell)
    {
        Id = id;
        Team = team;
        Type = type;
        Hp = hp;
        MaxHp = hp;
        Order = AntTypes.DefaultOrder(type);
        Cell = cell;
        PreviousPosition = cell;
        PreviousCell = cell;
    }

    /// <summary>Applies an order now. Returns true if the order changed.</summary>
    public bool SetOrder(RoleOrder order)
    {
        if (order == Order)
            return false;

        Order = order;
        ChaseTarget = null;
        ExploreTarget = null;
        EscortedBreaker = null;

        if (!CarryingFood)
            TargetFood = null;

        return true;
    }

    /// <summary>
    /// Heads for the nearest of these cells (a nest), unless it's already going to one of them.
    /// </summary>
    public void HeadForAny(List<Vector2I> cells, Pathfinder pathfinder)
    {
        if (Destination is not Vector2I goal || !cells.Contains(goal))
            GoTo(pathfinder.NearestCell(Cell, cells), pathfinder);
    }

    /// <summary>Plans a path to the goal, finishing any half-taken step first.</summary>
    public void GoTo(Vector2I goal, Pathfinder pathfinder)
    {
        if (Destination == goal)
            return;

        Destination = goal;

        if (IsMidStep)
        {
            Vector2I next = _path[_pathIndex];
            _path = new List<Vector2I> { next };
            _path.AddRange(pathfinder.FindPath(next, goal));
        }
        else
        {
            _path = pathfinder.FindPath(Cell, goal);
            _stepProgress = 0f;
        }

        _pathIndex = 0;
    }

    /// <summary>The ant dies where it stands. The caller handles carried food.</summary>
    public void Kill()
    {
        Hp = 0f;
        CarriedFood = 0;
        CarriedFrom = null;
        TargetFood = null;
        ChaseTarget = null;
        ExploreTarget = null;
        EscortedBreaker = null;
        Stop();
    }

    // The ant stops at the end of its current step.
    public void Stop()
    {
        Destination = null;
        _path = IsMidStep ? new List<Vector2I> { _path[_pathIndex] } : new List<Vector2I>();
        _pathIndex = 0;
    }

    /// <summary>Walks along the path. Climbing steps cost more, so the ant covers less ground.</summary>
    public void Advance(float distance, Pathfinder pathfinder)
    {
        while (distance > 0f && _pathIndex < _path.Count)
        {
            Vector2I next = _path[_pathIndex];
            float stepCost = pathfinder.MoveCost(Cell, next);
            float costLeft = (1f - _stepProgress) * stepCost;

            Heading = ((Vector2)(next - Cell)).Normalized();

            if (distance >= costLeft)
            {
                distance -= costLeft;
                Cell = next;
                _pathIndex++;
                _stepProgress = 0f;
            }
            else
            {
                _stepProgress += distance / stepCost;
                distance = 0f;
            }
        }
    }
}
