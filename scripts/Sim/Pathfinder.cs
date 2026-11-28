using System.Collections.Generic;
using Godot;

namespace AntFarmer.Sim;

/// <summary>
/// Shortest paths using Godot's AStarGrid2D. On the ground, rock blocks movement and climbing costs extra.
/// A flying pathfinder ignores both.
/// </summary>
public partial class Pathfinder
{
    public MapData Map { get; }
    public float ClimbCost { get; }
    public bool Flying { get; }

    private readonly GridAStar _astar;

    public Pathfinder(MapData map, float climbCost, bool flying = false)
    {
        Map = map;
        Flying = flying;
        ClimbCost = flying ? 0f : climbCost;

        _astar = new GridAStar(this)
        {
            Region = new Rect2I(0, 0, map.Width, map.Height),
            CellSize = Vector2.One,
            DiagonalMode = AStarGrid2D.DiagonalModeEnum.OnlyIfNoObstacles,
            // Octile distance never overestimates, so A* still finds the cheapest path.
            DefaultEstimateHeuristic = AStarGrid2D.Heuristic.Octile,
        };
        _astar.Update();

        if (flying)
            return;

        for (int y = 0; y < map.Height; y++)
            for (int x = 0; x < map.Width; x++)
                if (!map[x, y].IsWalkable)
                    _astar.SetPointSolid(new Vector2I(x, y));
    }

    public bool IsWalkable(Vector2I cell) => Map.InBounds(cell) && (Flying || Map[cell].IsWalkable);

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
        var path = new List<Vector2I>();
        if (from == to || !IsWalkable(from) || !IsWalkable(to))
            return path;

        var cells = _astar.GetIdPath(from, to);
        for (int i = 1; i < cells.Count; i++)
            path.Add(cells[i]);

        return path;
    }

    /// <summary>Cost of the cheapest route. Infinity if there is none.</summary>
    public float TravelCost(Vector2I from, Vector2I to)
    {
        if (from == to)
            return 0f;

        List<Vector2I> path = FindPath(from, to);
        return path.Count == 0 ? float.PositiveInfinity : PathCost(from, path);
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

    private partial class GridAStar : AStarGrid2D
    {
        private readonly Pathfinder _owner;

        public GridAStar(Pathfinder owner) => _owner = owner;

        // Godot needs a parameterless constructor.
        public GridAStar() { }

        public override float _ComputeCost(Vector2I fromId, Vector2I toId) => _owner.MoveCost(fromId, toId);
    }
}
