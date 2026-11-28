using AntFarmer.Sim;
using Godot;

namespace AntFarmer.View;

/// <summary>
/// Draws the ants (see AntShapes), their health bars, the selected ant's highlight and sight, and fading
/// death marks. Nest health is shown in the top bar (HudTopBar).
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
    private static readonly Color HoverRing = new(1f, 1f, 1f, 0.6f);

    private Simulation _sim;

    // 0 to 1 between ticks, for smooth movement.
    public float TickBlend { get; set; } = 1f;

    // When set, enemies of this team that it can't see aren't drawn.
    public Team? FogTeam { get; set; }

    // The ant clicked on, if any.
    public Ant Selected { get; set; }

    // The ant under the mouse in the inspector's list, if any.
    public Ant Hovered { get; set; }

    // The colony shown in the inspector; its nest gets an outline.
    public Team? SelectedNest { get; set; }

    private bool HiddenByFog(Ant ant) =>
        FogTeam is Team team && ant.Team != team && !_sim.Knowledge(team).IsVisible(ant);

    public void SetSimulation(Simulation sim)
    {
        _sim = sim;
        Selected = null;
        Hovered = null;
        SelectedNest = null;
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

        DrawAttackFlashes(tile);

        if (Selected is { IsDead: false } selected)
        {
            Vector2 center = MapView.GridToWorld(DrawnPosition(selected));
            DrawArc(center, tile * (AntShapes.Size(selected.Type) + 0.45f), 0, Mathf.Tau, 32, SelectedRing, 3f);
            DrawArc(center, tile * _sim.Stats(selected).Sight, 0, Mathf.Tau, 64, SightRing, 2f);
        }

        if (Hovered is { IsDead: false } hovered && hovered != Selected)
            DrawArc(MapView.GridToWorld(DrawnPosition(hovered)), tile * (AntShapes.Size(hovered.Type) + 0.45f), 0, Mathf.Tau, 32, HoverRing, 2f);

        if (SelectedNest is Team nest)
            DrawNestOutline(nest, tile);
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

    // A box around the nest's cells.
    private void DrawNestOutline(Team team, float tile)
    {
        var cells = _sim.Map.Nests[team];
        Vector2 min = MapView.GridToWorld(cells[0]);
        Vector2 max = min;
        foreach (Vector2I c in cells)
        {
            Vector2 p = MapView.GridToWorld(c);
            min = min.Min(p);
            max = max.Max(p);
        }

        var box = new Rect2(min, max - min).Grow(tile * 0.75f);
        DrawRect(box, SelectedRing, filled: false, width: 3f);
    }

    private void DrawBar(Vector2 center, float width, float height, float fraction)
    {
        fraction = Mathf.Clamp(fraction, 0f, 1f);
        var back = new Rect2(center - new Vector2(width / 2, height / 2), new Vector2(width, height));
        DrawRect(back.Grow(1.5f), BarBack);
        DrawRect(new Rect2(back.Position, new Vector2(width * fraction, height)), BarEmpty.Lerp(BarFull, fraction));
    }

    private void DrawAttackFlashes(float tile)
    {
        const float duration = 0.25f;
        float now = _sim.Tick + TickBlend;
        float lifetime = duration * _sim.Settings.TicksPerSecond;

        foreach (AttackFlash flash in _sim.AttackFlashes)
        {
            if (FogTeam is Team fog && flash.AttackerTeam != fog)
            {
                ColonyKnowledge knowledge = _sim.Knowledge(fog);
                var fromCell = new Vector2I(Mathf.RoundToInt(flash.From.X), Mathf.RoundToInt(flash.From.Y));
                var toCell = new Vector2I(Mathf.RoundToInt(flash.To.X), Mathf.RoundToInt(flash.To.Y));
                if (!knowledge.IsSeenNow(fromCell) && !knowledge.IsSeenNow(toCell))
                    continue;
            }

            float alpha = Mathf.Clamp(1f - (now - flash.Tick) / lifetime, 0f, 1f);
            if (alpha <= 0f)
                continue;

            Vector2 from = MapView.GridToWorld(flash.From);
            Vector2 to = MapView.GridToWorld(flash.To);
            Color color = MapView.TeamColor(flash.AttackerTeam).Lightened(0.45f) with { A = alpha * 0.9f };

            if (flash.Blast > 0f)
            {
                // A Bomber's explosion: a filled flash that fades, ringed at the blast radius.
                float radius = flash.Blast * tile;
                DrawCircle(to, radius, AntShapes.BlastColor with { A = alpha * 0.35f });
                DrawArc(to, radius, 0f, Mathf.Tau, 32, AntShapes.BlastColor with { A = alpha }, 2.5f);
            }
            else if (flash.Ranged)
            {
                DrawLine(from, to, color, 2f);
                DrawCircle(to, tile * 0.14f, Colors.White with { A = alpha * 0.85f });
            }
            else
            {
                Vector2 mid = from.Lerp(to, 0.7f);
                DrawLine(from.Lerp(to, 0.25f), to, color, 2.5f);
                DrawCircle(mid, tile * 0.16f, Colors.White with { A = alpha * 0.75f });
            }
        }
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
