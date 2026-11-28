using System;
using System.Collections.Generic;
using Godot;

namespace AntFarmer.Sim;

/// <summary>
/// Shortest paths on the grid. On the ground, rock blocks movement and climbing costs extra; a flying
/// pathfinder ignores both. Ants move in 8 directions, but a diagonal step can't cut the corner of a
/// blocked cell.
///
/// Two tools, both plain C# (calling into the engine for every step cost was the slowest part of the game):
/// - A* (Millington §4.3) with the octile distance as the heuristic, for paths to arbitrary cells.
/// - Cost maps for fixed goals such as food piles and nest cells: one Dijkstra search backwards from the
///   goal (Millington §4.2) gives the cost from every cell to it. They are built the first time a goal is
///   asked about and kept, since the map never changes. After that, "how far is this pile?" is a lookup,
///   and the path there is found by stepping downhill on the map.
/// </summary>
public class Pathfinder
{
    public MapData Map { get; }
    public float ClimbCost { get; }
    public bool Flying { get; }

    // At most this many cost maps are kept (each is one float per cell); past that they're rebuilt as needed.
    private const int MaxCostMaps = 256;

    private static readonly Vector2I[] Directions =
    {
        new(1, 0), new(-1, 0), new(0, 1), new(0, -1), new(1, 1), new(1, -1), new(-1, 1), new(-1, -1),
    };

    private readonly int _width;
    private readonly int _height;
    private readonly bool[] _walkable;

    // A* working arrays, reused between searches. A cell's entries count only if its stamp matches the
    // current search, so nothing needs clearing.
    private readonly float[] _g;
    private readonly int[] _parent;
    private readonly int[] _openStamp;
    private readonly int[] _closedStamp;
    private int _search;
    private readonly PriorityQueue<int, float> _open = new();

    // Goal cell index -> cost from every cell to that goal.
    private readonly Dictionary<int, float[]> _costMaps = new();

    public Pathfinder(MapData map, float climbCost, bool flying = false)
    {
        Map = map;
        Flying = flying;
        ClimbCost = flying ? 0f : climbCost;
        _width = map.Width;
        _height = map.Height;

        int cells = _width * _height;
        _walkable = new bool[cells];
        for (int y = 0; y < _height; y++)
            for (int x = 0; x < _width; x++)
                _walkable[y * _width + x] = flying || map[x, y].IsWalkable;

        _g = new float[cells];
        _parent = new int[cells];
        _openStamp = new int[cells];
        _closedStamp = new int[cells];
    }

    public bool IsWalkable(Vector2I cell) =>
        cell.X >= 0 && cell.Y >= 0 && cell.X < _width && cell.Y < _height && _walkable[cell.Y * _width + cell.X];

    // Ants use this for movement too.
    public float MoveCost(Vector2I from, Vector2I to) => StepCost(Map, from, to, ClimbCost);

    // Step distance times (1 + climbCost per level climbed).
    public static float StepCost(MapData map, Vector2I from, Vector2I to, float climbCost)
    {
        float distance = ((Vector2)(to - from)).Length();
        int climb = Mathf.Max(0, map[to].Height - map[from].Height);
        return distance * (1f + climbCost * climb);
    }

    /// <summary>Cells to walk through, not including the start. Empty if there is no route.</summary>
    public List<Vector2I> FindPath(Vector2I from, Vector2I to)
    {
        if (from == to || !IsWalkable(from) || !IsWalkable(to))
            return new List<Vector2I>();

        if (Flying)
            return StraightAirPath(from, to);

        // A goal we already have a cost map for needs no search.
        return _costMaps.TryGetValue(Index(to), out float[] costs) ? Downhill(from, to, costs) : AStar(from, to);
    }

    /// <summary>Cost of the cheapest route. Infinity if there is none.</summary>
    public float TravelCost(Vector2I from, Vector2I to)
    {
        if (from == to)
            return 0f;
        if (!IsWalkable(from) || !IsWalkable(to))
            return float.PositiveInfinity;

        if (Flying)
            return Heuristic(from, to);

        return CostMap(to)[Index(from)];
    }

    // Flyers ignore rock and height, so an octile step-by-step walk is always an exact shortest path.
    private static List<Vector2I> StraightAirPath(Vector2I from, Vector2I to)
    {
        int steps = Math.Max(Math.Abs(to.X - from.X), Math.Abs(to.Y - from.Y));
        var path = new List<Vector2I>(steps);
        Vector2I current = from;
        while (current != to)
        {
            current += new Vector2I(Math.Sign(to.X - current.X), Math.Sign(to.Y - current.Y));
            path.Add(current);
        }
        return path;
    }

    /// <summary>The cell with the cheapest route from here. The first cell if none can be reached.</summary>
    public Vector2I NearestCell(Vector2I from, IReadOnlyList<Vector2I> cells)
    {
        Vector2I? best = null;
        float bestCost = float.MaxValue;

        foreach (Vector2I cell in cells)
        {
            float cost = TravelCost(from, cell);
            if (IsCloser(from, cell, cost, best, bestCost))
            {
                bestCost = cost;
                best = cell;
            }
        }

        return best ?? cells[0];
    }

    // Near-equal path costs are broken by straight-line distance, so both sides choose alike.
    public static bool IsCloser(Vector2I from, Vector2I candidate, float cost, Vector2I? best, float bestCost)
    {
        if (float.IsPositiveInfinity(cost))
            return false;
        if (best == null || cost < bestCost - Simulation.TieTolerance)
            return true;
        if (cost > bestCost + Simulation.TieTolerance)
            return false;

        return ((Vector2)from).DistanceSquaredTo(candidate) < ((Vector2)from).DistanceSquaredTo(best.Value);
    }

    public float PathCost(Vector2I from, IReadOnlyList<Vector2I> path)
    {
        float cost = 0f;
        Vector2I current = from;
        foreach (Vector2I next in path)
        {
            cost += MoveCost(current, next);
            current = next;
        }
        return cost;
    }

    /// <summary>The walkable cell nearest a point, searching outward a few cells. The rounded point if none.</summary>
    public Vector2I NearestWalkable(Vector2 point, int searchRadius = 6)
    {
        var center = new Vector2I(Mathf.RoundToInt(point.X), Mathf.RoundToInt(point.Y));
        Vector2I? best = null;
        float bestDistance = float.MaxValue;
        for (int dy = -searchRadius; dy <= searchRadius; dy++)
        {
            for (int dx = -searchRadius; dx <= searchRadius; dx++)
            {
                var cell = new Vector2I(center.X + dx, center.Y + dy);
                float distance = point.DistanceSquaredTo(cell);
                if (IsWalkable(cell) && distance < bestDistance - Simulation.TieTolerance)
                {
                    best = cell;
                    bestDistance = distance;
                }
            }
        }

        return best ?? center;
    }

    private int Index(Vector2I cell) => cell.Y * _width + cell.X;

    private Vector2I CellAt(int index) => new(index % _width, index / _width);

    // Whether an ant can step from this cell in this direction: the next cell is walkable, and a diagonal
    // step doesn't cut the corner of a blocked cell.
    private bool CanStep(Vector2I from, Vector2I direction)
    {
        if (!IsWalkable(from + direction))
            return false;
        if (direction.X == 0 || direction.Y == 0)
            return true;
        return IsWalkable(new Vector2I(from.X + direction.X, from.Y)) && IsWalkable(new Vector2I(from.X, from.Y + direction.Y));
    }

    // Octile distance: the cost with no climbing and no obstacles, so it never overestimates.
    private static float Heuristic(Vector2I a, Vector2I b)
    {
        int dx = Math.Abs(a.X - b.X);
        int dy = Math.Abs(a.Y - b.Y);
        return Math.Max(dx, dy) + (Mathf.Sqrt2 - 1f) * Math.Min(dx, dy);
    }

    private List<Vector2I> AStar(Vector2I from, Vector2I to)
    {
        _search++;
        _open.Clear();

        int start = Index(from);
        int goal = Index(to);
        _g[start] = 0f;
        _parent[start] = -1;
        _openStamp[start] = _search;
        _open.Enqueue(start, Heuristic(from, to));

        while (_open.TryDequeue(out int current, out _))
        {
            if (current == goal)
                return BuildPath(start, goal);
            if (_closedStamp[current] == _search)
                continue; // an older, worse entry for a cell already expanded
            _closedStamp[current] = _search;

            Vector2I cell = CellAt(current);
            foreach (Vector2I direction in Directions)
            {
                if (!CanStep(cell, direction))
                    continue;

                Vector2I next = cell + direction;
                int n = Index(next);
                if (_closedStamp[n] == _search)
                    continue;

                float g = _g[current] + MoveCost(cell, next);
                if (_openStamp[n] == _search && g >= _g[n])
                    continue;

                _openStamp[n] = _search;
                _g[n] = g;
                _parent[n] = current;
                _open.Enqueue(n, g + Heuristic(next, to));
            }
        }

        return new List<Vector2I>();
    }

    private List<Vector2I> BuildPath(int start, int goal)
    {
        var path = new List<Vector2I>();
        for (int i = goal; i != start; i = _parent[i])
            path.Add(CellAt(i));
        path.Reverse();
        return path;
    }

    // The cost from every cell to this goal: Dijkstra run backwards from the goal, so each step is costed
    // in the direction an ant would walk it (climbing up costs more than going down).
    private float[] CostMap(Vector2I goal)
    {
        int goalIndex = Index(goal);
        if (_costMaps.TryGetValue(goalIndex, out float[] costs))
            return costs;

        if (_costMaps.Count >= MaxCostMaps)
            _costMaps.Clear();

        costs = new float[_width * _height];
        Array.Fill(costs, float.PositiveInfinity);
        costs[goalIndex] = 0f;
        var open = new PriorityQueue<int, float>();
        open.Enqueue(goalIndex, 0f);

        while (open.TryDequeue(out int current, out float cost))
        {
            if (cost > costs[current])
                continue;

            Vector2I cell = CellAt(current);
            foreach (Vector2I direction in Directions)
            {
                // A neighbor that can step onto this cell.
                Vector2I before = cell - direction;
                if (!IsWalkable(before) || !CanStep(before, direction))
                    continue;

                int b = Index(before);
                float total = cost + MoveCost(before, cell);
                if (total < costs[b])
                {
                    costs[b] = total;
                    open.Enqueue(b, total);
                }
            }
        }

        _costMaps[goalIndex] = costs;
        return costs;
    }

    // Follows the cost map downhill from the start: each step goes to the neighbor with the cheapest
    // step-plus-remaining cost, which is a step along a cheapest path.
    private List<Vector2I> Downhill(Vector2I from, Vector2I to, float[] costs)
    {
        var path = new List<Vector2I>();
        if (float.IsPositiveInfinity(costs[Index(from)]))
            return path;

        Vector2I current = from;
        for (int steps = 0; current != to && steps < costs.Length; steps++)
        {
            Vector2I best = current;
            float bestCost = float.PositiveInfinity;
            foreach (Vector2I direction in Directions)
            {
                if (!CanStep(current, direction))
                    continue;

                Vector2I next = current + direction;
                float cost = MoveCost(current, next) + costs[Index(next)];
                if (cost < bestCost)
                {
                    bestCost = cost;
                    best = next;
                }
            }

            if (best == current)
                break;
            path.Add(best);
            current = best;
        }

        return path;
    }
}
