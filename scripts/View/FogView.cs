using AntFarmer.Sim;
using Godot;

namespace AntFarmer.View;

/// <summary>
/// Shows what one colony knows: unexplored cells dark, explored cells out of sight dimmed, and enemies
/// it remembers but can't see as faded outlines. Off when Team is null. The cells are one small texture
/// (a pixel per cell) stretched over the map and updated once per tick, not a rectangle per cell.
/// </summary>
public partial class FogView : Node2D
{
    [Export] public MapView MapView { get; set; }

    public Team? Team { get; set; }

    // Dark enough to hide what's there, including food piles the colony hasn't found.
    private static readonly Color Unexplored = new(0.02f, 0.02f, 0.03f, 0.93f);
    private static readonly Color OutOfSight = new(0.02f, 0.02f, 0.03f, 0.35f);

    private Simulation _sim;

    private Image _image;
    private ImageTexture _texture;
    private byte[] _pixels;

    // What the texture shows now, so it's only rebuilt when the tick or the team changes.
    private int _drawnTick = -1;
    private Team? _drawnTeam;

    public FogView() => TextureFilter = TextureFilterEnum.Nearest;

    public void SetSimulation(Simulation sim)
    {
        _sim = sim;
        _image = null;
        _drawnTick = -1;
        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        if (_sim == null || (_sim.Tick == _drawnTick && Team == _drawnTeam))
            return;

        _drawnTick = _sim.Tick;
        _drawnTeam = Team;
        if (Team is Team team)
            UpdateTexture(_sim.Knowledge(team));
        QueueRedraw();
    }

    private void UpdateTexture(ColonyKnowledge knowledge)
    {
        int width = _sim.Map.Width;
        int height = _sim.Map.Height;
        _pixels ??= new byte[width * height * 4];
        if (_pixels.Length != width * height * 4)
            _pixels = new byte[width * height * 4];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var cell = new Vector2I(x, y);
                Color color = knowledge.IsSeenNow(cell) ? Colors.Transparent
                    : knowledge.IsExplored(cell) ? OutOfSight : Unexplored;
                int i = (y * width + x) * 4;
                _pixels[i] = (byte)(color.R * 255);
                _pixels[i + 1] = (byte)(color.G * 255);
                _pixels[i + 2] = (byte)(color.B * 255);
                _pixels[i + 3] = (byte)(color.A * 255);
            }
        }

        if (_image == null || _image.GetWidth() != width || _image.GetHeight() != height)
        {
            _image = Image.CreateFromData(width, height, false, Image.Format.Rgba8, _pixels);
            _texture = ImageTexture.CreateFromImage(_image);
        }
        else
        {
            _image.SetData(width, height, false, Image.Format.Rgba8, _pixels);
            _texture.Update(_image);
        }
    }

    public override void _Draw()
    {
        if (_sim == null || MapView == null || Team is not Team team)
            return;

        ColonyKnowledge knowledge = _sim.Knowledge(team);
        float tile = MapView.TileSize;

        if (_texture != null)
            DrawTextureRect(_texture, new Rect2(Vector2.Zero, new Vector2(_sim.Map.Width, _sim.Map.Height) * tile), false);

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
