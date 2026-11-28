using AntFarmer.Sim;
using Godot;

namespace AntFarmer.View;

/// <summary>
/// Shows what one colony knows: unexplored cells dark, explored cells out of sight dimmed, and enemies
/// it remembers but can't see as faded outlines. Off when Team is null.
/// </summary>
public partial class FogView : Node2D
{
    [Export] public MapView MapView { get; set; }

    public Team? Team { get; set; }

    // Dark enough to hide what's there, including food piles the colony hasn't found.
    private static readonly Color Unexplored = new(0.02f, 0.02f, 0.03f, 0.93f);
    private static readonly Color OutOfSight = new(0.02f, 0.02f, 0.03f, 0.35f);

    private Simulation _sim;

    public void SetSimulation(Simulation sim)
    {
        _sim = sim;
        QueueRedraw();
    }

    public override void _Process(double delta) => QueueRedraw();

    public override void _Draw()
    {
        if (_sim == null || MapView == null || Team is not Team team)
            return;

        ColonyKnowledge knowledge = _sim.Knowledge(team);
        float tile = MapView.TileSize;

        for (int y = 0; y < _sim.Map.Height; y++)
        {
            for (int x = 0; x < _sim.Map.Width; x++)
            {
                var cell = new Vector2I(x, y);
                if (knowledge.IsSeenNow(cell))
                    continue;

                var rect = new Rect2(new Vector2(x, y) * tile, Vector2.One * tile);
                DrawRect(rect, knowledge.IsExplored(cell) ? OutOfSight : Unexplored);
            }
        }

        // Remembered enemies: an outline where we last saw them, fading as the memory gets old.
        Color enemyColor = MapView.TeamColor(Simulation.Opponent(team));
        foreach (Sighting enemy in knowledge.Enemies)
        {
            if (knowledge.IsVisible(enemy.Id))
                continue;

            float age = knowledge.SecondsSinceSeen(enemy, _sim.Settings.TicksPerSecond) / _sim.Settings.MemorySeconds;
            Color color = enemyColor with { A = Mathf.Lerp(0.9f, 0.15f, Mathf.Clamp(age, 0f, 1f)) };
            DrawArc(MapView.GridToWorld(enemy.Position), tile * 0.3f, 0, Mathf.Tau, 16, color, 2f);
        }
    }
}
