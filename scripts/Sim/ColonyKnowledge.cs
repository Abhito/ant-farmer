using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace AntFarmer.Sim;

/// <summary>An enemy ant as we last saw it.</summary>
public readonly record struct Sighting(int Id, AntType Type, float Hp, Vector2 Position, Vector2I Cell, bool Carrying,
    int SeenTick);

/// <summary>A food pile as we last saw it.</summary>
public readonly record struct KnownPile(int Id, Vector2I Cell, int Amount, int StartAmount, int RegrowTicksLeft,
    int SeenTick);

/// <summary>
/// What one colony knows (fog of war). It starts knowing the terrain and its own nest. Everything its ants
/// see is shared at once: explored cells, food piles, the enemy nest, and enemy ants. Enemies out of sight
/// are remembered where they were last seen until the memory fades.
/// Based on region sensing (Millington §11.4.4): each ant senses everything within its sight radius.
/// </summary>
public class ColonyKnowledge
{
    public Team Team { get; }

    // The tick each cell was last seen, or -1 if never.
    private readonly int[,] _lastSeen;
    private int _exploredCount;
    private readonly int _walkableCount;

    private readonly Dictionary<int, KnownPile> _piles = new();
    private readonly Dictionary<int, Sighting> _enemies = new();
    private readonly HashSet<int> _visibleNow = new();

    // Where each explorer is heading, so explorers spread out.
    private readonly Dictionary<int, Vector2I> _exploreTargets = new();

    // A remembered enemy is forgotten once the spot it was last seen in is at least this far inside one of
    // our ants' sight and it isn't there.
    private const float ForgetMargin = 1.5f;

    // Ants whose reachable area is already completely explored (explored cells never revert).
    private readonly HashSet<int> _exploreExhausted = new();

    private readonly MapData _map;
    private int _tick;

    public bool EnemyNestKnown { get; private set; }

    // The tick the enemy nest was last in sight, or -1 if never.
    public int EnemyNestSeenTick { get; private set; } = -1;

    // The enemy nest's HP when we last saw it. Full until then.
    public float EnemyNestHp { get; private set; }

    public IReadOnlyCollection<KnownPile> Piles => _piles.Values;

    // Enemies seen now or remembered.
    public IReadOnlyCollection<Sighting> Enemies => _enemies.Values;

    public float ExploredFraction => _walkableCount == 0 ? 1f : _exploredCount / (float)_walkableCount;

    public ColonyKnowledge(Team team, MapData map, float startingEnemyNestHp)
    {
        Team = team;
        _map = map;
        EnemyNestHp = startingEnemyNestHp;
        _lastSeen = new int[map.Width, map.Height];
        for (int x = 0; x < map.Width; x++)
            for (int y = 0; y < map.Height; y++)
            {
                _lastSeen[x, y] = -1;
                if (map[x, y].IsWalkable)
                    _walkableCount++;
            }
    }

    public bool IsExplored(Vector2I cell) => _map.InBounds(cell) && _lastSeen[cell.X, cell.Y] >= 0;

    public bool IsSeenNow(Vector2I cell) => _map.InBounds(cell) && _lastSeen[cell.X, cell.Y] == _tick;

    public bool IsVisible(Ant enemy) => _visibleNow.Contains(enemy.Id);

    public bool IsVisible(int enemyId) => _visibleNow.Contains(enemyId);

    public KnownPile? Pile(int pileId) => _piles.TryGetValue(pileId, out KnownPile pile) ? pile : null;

    // Seconds since we last saw this enemy.
    public float SecondsSinceSeen(Sighting enemy, int ticksPerSecond) => (_tick - enemy.SeenTick) / (float)ticksPerSecond;

    /// <summary>Updates everything our ants and nest can see this tick.</summary>
    public void Update(Simulation sim)
    {
        _tick = sim.Tick;
        _visibleNow.Clear();

        var eyes = new List<(Vector2 Point, float Radius, float RadiusSq)>();
        float nestSightSq = sim.Settings.NestSight * sim.Settings.NestSight;
        foreach (Vector2I cell in sim.Map.Nests[Team])
            eyes.Add((cell, sim.Settings.NestSight, nestSightSq));
        foreach (Ant ant in sim.LivingAnts)
            if (ant.Team == Team)
            {
                float sight = sim.Stats(ant).Sight;
                eyes.Add((ant.Position, sight, sight * sight));
            }

        foreach ((Vector2 point, float radius, _) in eyes)
            MarkSeen(point, radius);

        foreach (FoodPile pile in sim.Food)
            if (IsSeenNow(pile.Cell))
                _piles[pile.Id] = new KnownPile(pile.Id, pile.Cell, pile.Amount, pile.StartAmount, pile.RegrowTicksLeft, _tick);

        Team enemyTeam = Simulation.Opponent(Team);
        if (sim.Map.Nests[enemyTeam].Any(IsSeenNow))
        {
            EnemyNestKnown = true;
            EnemyNestSeenTick = _tick;
            EnemyNestHp = sim.NestHp[enemyTeam];
        }

        foreach (Ant enemy in sim.Ants)
        {
            if (enemy.Team == Team || (enemy.IsDead && !_enemies.ContainsKey(enemy.Id)))
                continue;

            bool seen = false;
            Vector2 pos = enemy.Position;
            for (int i = 0; i < eyes.Count; i++)
            {
                if (eyes[i].Point.DistanceSquaredTo(pos) <= eyes[i].RadiusSq)
                {
                    seen = true;
                    break;
                }
            }
            if (!seen)
                continue;

            if (enemy.IsDead)
                _enemies.Remove(enemy.Id);
            else
                See(enemy);
        }

        // Forget enemies whose last-seen spot is clearly in view (not just at the edge of sight, which an enemy
        // walking away has only just left) and empty: they've moved on.
        foreach (int id in _enemies.Values
                     .Where(e => !_visibleNow.Contains(e.Id) && eyes.Any(eye => eye.Point.DistanceTo(e.Position) <= eye.Radius - ForgetMargin))
                     .Select(e => e.Id).ToList())
            _enemies.Remove(id);

        // And enemies not seen for a while.
        int forgetAfter = (int)(sim.Settings.MemorySeconds * sim.Settings.TicksPerSecond);
        foreach (int id in _enemies.Values.Where(e => _tick - e.SeenTick > forgetAfter).Select(e => e.Id).ToList())
            _enemies.Remove(id);

        foreach (int id in _exploreTargets.Keys.Where(id => sim.AntById(id) is not { IsDead: false, ExploreTarget: not null }).ToList())
            _exploreTargets.Remove(id);
    }

    /// <summary>Records direct knowledge of the enemy nest's HP (e.g. when our ant hits it).</summary>
    public void SeeEnemyNestHp(float hp, int tick)
    {
        EnemyNestKnown = true;
        EnemyNestSeenTick = tick;
        EnemyNestHp = hp;
    }

    /// <summary>An enemy that attacks us gives away where it is.</summary>
    public void Reveal(Ant enemy)
    {
        if (enemy.Team == Team || enemy.IsDead)
            return;
        See(enemy);
    }

    // The enemy is known to be dead (we watched it die, or killed it).
    public void Forget(int enemyId) => _enemies.Remove(enemyId);

    private void See(Ant enemy)
    {
        _visibleNow.Add(enemy.Id);
        _enemies[enemy.Id] = new Sighting(enemy.Id, enemy.Type, enemy.Hp, enemy.Position, enemy.Cell,
            enemy.CarryingFood, _tick);
    }

    private void MarkSeen(Vector2 point, float radius)
    {
        var center = new Vector2I(Mathf.RoundToInt(point.X), Mathf.RoundToInt(point.Y));
        foreach (Vector2I offset in CircleOffsets(radius))
        {
            Vector2I cell = center + offset;
            if (!_map.InBounds(cell))
                continue;
            if (_lastSeen[cell.X, cell.Y] < 0 && _map[cell].IsWalkable)
                _exploredCount++;
            _lastSeen[cell.X, cell.Y] = _tick;
        }
    }

    private static readonly Dictionary<float, List<Vector2I>> Circles = new();

    private static List<Vector2I> CircleOffsets(float radius)
    {
        if (Circles.TryGetValue(radius, out var offsets))
            return offsets;

        offsets = new List<Vector2I>();
        int r = Mathf.CeilToInt(radius);
        for (int dx = -r; dx <= r; dx++)
            for (int dy = -r; dy <= r; dy++)
                if (dx * dx + dy * dy <= radius * radius)
                    offsets.Add(new Vector2I(dx, dy));

        Circles[radius] = offsets;
        return offsets;
    }

    /// <summary>
    /// The nearest unexplored cell this ant can reach, keeping away from cells other explorers are heading to.
    /// Null once everything reachable is explored.
    /// </summary>
    public Vector2I? FindExploreTarget(Ant ant, Pathfinder pathfinder, float spacing)
    {
        if (_exploreExhausted.Contains(ant.Id))
            return null;

        var others = _exploreTargets.Where(p => p.Key != ant.Id).Select(p => p.Value).ToList();
        Vector2I? fallback = null;

        var seen = new bool[_map.Width, _map.Height];
        var queue = new Queue<Vector2I>();
        queue.Enqueue(ant.Cell);
        seen[ant.Cell.X, ant.Cell.Y] = true;

        while (queue.Count > 0)
        {
            Vector2I cell = queue.Dequeue();
            if (!IsExplored(cell))
            {
                if (others.All(o => ((Vector2)o).DistanceTo(cell) >= spacing))
                    return Claim(ant.Id, cell);
                fallback ??= cell;
            }

            foreach (Vector2I step in Steps)
            {
                Vector2I next = cell + step;
                if (!pathfinder.CanStep(cell, step) || seen[next.X, next.Y])
                    continue;
                seen[next.X, next.Y] = true;
                queue.Enqueue(next);
            }
        }

        if (fallback is Vector2I f)
            return Claim(ant.Id, f);

        _exploreExhausted.Add(ant.Id);
        return null;
    }

    private Vector2I Claim(int antId, Vector2I cell)
    {
        _exploreTargets[antId] = cell;
        return cell;
    }

    private static readonly Vector2I[] Steps =
    {
        new(1, 0), new(-1, 0), new(0, 1), new(0, -1), new(1, 1), new(-1, -1), new(1, -1), new(-1, 1),
    };
}
