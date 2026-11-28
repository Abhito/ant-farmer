using AntFarmer.Sim;
using Godot;

namespace AntFarmer.View;

/// <summary>
/// Draws the ants (see AntShapes), health bars, the selected ant's highlight and sight, fading death marks,
/// and each nest's health bar.
/// </summary>
public partial class AntView : Node2D
{
    [Export] public MapView MapView { get; set; }

    // Death marks fade out over this long, so long matches don't fill the map with them.
    [Export] public float DeathMarkSeconds { get; set; } = 30f;

    private static readonly Color DeadColor = new(0.55f, 0.55f, 0.55f);
    private static readonly Color BarBack = new(0f, 0f, 0f, 0.7f);
    private static readonly Color BarFull = new(0.3f, 0.9f, 0.3f);
    private static readonly Color BarEmpty = new(0.95f, 0.2f, 0.15f);
    private static readonly Color SelectedRing = new(1f, 1f, 1f, 1f);
    private static readonly Color SightRing = new(1f, 1f, 1f, 0.25f);

    private Simulation _sim;

    // 0 to 1 between ticks, for smooth movement.
    public float TickBlend { get; set; } = 1f;

    // When set, enemies of this team that it can't see aren't drawn.
    public Team? FogTeam { get; set; }

    // The ant clicked on, if any.
    public Ant Selected { get; set; }

    private bool HiddenByFog(Ant ant) =>
        FogTeam is Team team && ant.Team != team && !_sim.Knowledge(team).IsVisible(ant);

    public void SetSimulation(Simulation sim)
    {
        _sim = sim;
        Selected = null;
        QueueRedraw();
    }

    public Vector2 DrawnPosition(Ant ant) => ant.PreviousPosition.Lerp(ant.Position, TickBlend);

    public override void _Process(double delta) => QueueRedraw();

    public override void _Draw()
    {
        if (_sim == null || MapView == null)
            return;

        float tile = MapView.TileSize;

        foreach (Ant ant in _sim.Ants)
        {
            if (ant.IsDead)
                DrawDeathMark(ant, tile * 0.28f);
        }

        // Flyers last, so they show above ground ants and terrain.
        foreach (bool flyers in new[] { false, true })
        {
            foreach (Ant ant in _sim.Ants)
            {
                if (!ant.IsDead && (ant.Type == AntType.Flyer) == flyers && !HiddenByFog(ant))
                    DrawAnt(ant, tile);
            }
        }

        if (Selected is { IsDead: false } selected)
        {
            Vector2 center = MapView.GridToWorld(DrawnPosition(selected));
            DrawArc(center, tile * (AntShapes.Size(selected.Type) + 0.45f), 0, Mathf.Tau, 32, SelectedRing, 3f);
            DrawArc(center, tile * _sim.Stats(selected).Sight, 0, Mathf.Tau, 64, SightRing, 2f);
        }

        foreach (Team team in new[] { Team.Red, Team.Blue })
            DrawNestBar(team, tile);
    }

    private void DrawAnt(Ant ant, float tile)
    {
        Vector2 center = MapView.GridToWorld(DrawnPosition(ant));
        AntShapes.Draw(this, ant.Type, center, ant.Heading, MapView.TeamColor(ant.Team), tile, ant.CarryingFood);

        if (ant.Hp < ant.MaxHp)
        {
            float body = tile * AntShapes.Size(ant.Type);
            DrawBar(center + new Vector2(0, -body - 10f), tile * 0.8f, 4f, ant.Hp / ant.MaxHp);
        }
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

    private void DrawDeathMark(Ant ant, float size)
    {
        float age = (_sim.Tick - ant.DiedTick) / (float)_sim.Settings.TicksPerSecond;
        float alpha = 0.5f * (1f - age / DeathMarkSeconds);
        if (alpha <= 0f)
            return;

        Vector2 center = MapView.GridToWorld(ant.Position);
        Color color = MapView.TeamColor(ant.Team).Lerp(DeadColor, 0.5f) with { A = alpha };
        Vector2 a = new(size, size);
        Vector2 b = new(size, -size);
        DrawLine(center - a, center + a, color, 3f);
        DrawLine(center - b, center + b, color, 3f);
    }
}
