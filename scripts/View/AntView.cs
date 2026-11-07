using AntFarmer.Sim;
using Godot;

namespace AntFarmer.View;

/// <summary>Draws the ants (a look per type, health bars, food dots, death marks) and each nest's health bar.</summary>
public partial class AntView : Node2D
{
    [Export] public MapView MapView { get; set; }

    private static readonly Color FoodColor = new(0.35f, 0.85f, 0.30f);
    private static readonly Color Outline = new(0f, 0f, 0f, 0.6f);
    private static readonly Color SoldierRing = new(1f, 1f, 1f, 0.9f);
    private static readonly Color BreakerRing = new(1f, 0.6f, 0.15f, 0.95f);
    private static readonly Color DeadColor = new(0.55f, 0.55f, 0.55f);
    private static readonly Color BarBack = new(0f, 0f, 0f, 0.7f);
    private static readonly Color BarFull = new(0.3f, 0.9f, 0.3f);
    private static readonly Color BarEmpty = new(0.95f, 0.2f, 0.15f);

    private Simulation _sim;

    // 0 to 1 between ticks, for smooth movement.
    public float TickBlend { get; set; } = 1f;

    public void SetSimulation(Simulation sim)
    {
        _sim = sim;
        QueueRedraw();
    }

    public override void _Process(double delta) => QueueRedraw();

    public override void _Draw()
    {
        if (_sim == null || MapView == null)
            return;

        float tile = MapView.TileSize;

        foreach (Ant ant in _sim.Ants)
        {
            if (ant.IsDead)
                DrawDeathMark(MapView.GridToWorld(ant.Position), tile * 0.28f, MapView.TeamColor(ant.Team));
        }

        foreach (Ant ant in _sim.Ants)
        {
            if (!ant.IsDead)
                DrawAnt(ant, tile);
        }

        foreach (Team team in new[] { Team.Red, Team.Blue })
            DrawNestBar(team, tile);
    }

    private void DrawAnt(Ant ant, float tile)
    {
        // Breakers are bigger, workers smaller.
        float size = ant.Type switch { AntType.Breaker => 1.25f, AntType.Worker => 0.85f, _ => 1f };
        float bodyRadius = tile * 0.28f * size;
        float headRadius = tile * 0.16f * size;

        Vector2 center = MapView.GridToWorld(ant.PreviousPosition.Lerp(ant.Position, TickBlend));
        Vector2 headCenter = center + ant.Heading * (bodyRadius + headRadius * 0.6f);
        Color color = MapView.TeamColor(ant.Team);

        if (ant.Type == AntType.Soldier)
            DrawArc(center, bodyRadius + 5f, 0, Mathf.Tau, 24, SoldierRing, 2.5f);
        else if (ant.Type == AntType.Breaker)
            DrawRect(new Rect2(center - Vector2.One * (bodyRadius + 5f), Vector2.One * (bodyRadius + 5f) * 2), BreakerRing, filled: false, width: 2.5f);

        DrawCircle(center, bodyRadius + 1.5f, Outline);
        DrawCircle(headCenter, headRadius + 1.5f, Outline);
        DrawCircle(center, bodyRadius, color);
        DrawCircle(headCenter, headRadius, color.Lightened(0.2f));

        if (ant.CarryingFood)
            DrawCircle(headCenter + ant.Heading * headRadius, headRadius * 0.9f, FoodColor);

        if (ant.Hp < ant.MaxHp)
            DrawBar(center + new Vector2(0, -bodyRadius - 10f), tile * 0.7f, 4f, ant.Hp / ant.MaxHp);
    }

    private void DrawNestBar(Team team, float tile)
    {
        var cells = _sim.Map.Nests[team];
        Vector2 top = new(0, float.MaxValue);
        Vector2 sum = Vector2.Zero;
        foreach (Vector2I c in cells)
        {
            Vector2 p = MapView.GridToWorld(c);
            sum += p;
            top.Y = Mathf.Min(top.Y, p.Y);
        }

        top.X = sum.X / cells.Count;
        DrawBar(top + new Vector2(0, -tile * 1.1f), tile * 2.5f, 8f, _sim.NestHp[team] / _sim.Settings.NestHp);
    }

    private void DrawBar(Vector2 center, float width, float height, float fraction)
    {
        fraction = Mathf.Clamp(fraction, 0f, 1f);
        var back = new Rect2(center - new Vector2(width / 2, height / 2), new Vector2(width, height));
        DrawRect(back.Grow(1.5f), BarBack);
        DrawRect(new Rect2(back.Position, new Vector2(width * fraction, height)), BarEmpty.Lerp(BarFull, fraction));
    }

    private void DrawDeathMark(Vector2 center, float size, Color teamColor)
    {
        Color color = teamColor.Lerp(DeadColor, 0.5f) with { A = 0.5f };
        Vector2 a = new(size, size);
        Vector2 b = new(size, -size);
        DrawLine(center - a, center + a, color, 3f);
        DrawLine(center - b, center + b, color, 3f);
    }
}
