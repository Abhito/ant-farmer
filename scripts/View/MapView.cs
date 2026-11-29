using System;
using System.Collections.Generic;
using AntFarmer.Sim;
using Godot;

namespace AntFarmer.View;

/// <summary>
/// Draws the map. All grid-to-screen conversion goes through GridToWorld. The terrain is drawn once per map
/// (thousands of cells); the food piles, which change all the time, are a separate layer on top that
/// redraws on its own.
/// </summary>
public partial class MapView : Node2D
{
    [Export] public int TileSize { get; set; } = 32;

    private static readonly Color LowGround = new(0.36f, 0.25f, 0.16f);
    private static readonly Color HighGround = new(0.80f, 0.68f, 0.46f);
    private static readonly Color RockColor = new(0.42f, 0.42f, 0.45f);
    private static readonly Color RockEdge = new(0.28f, 0.28f, 0.31f);
    private static readonly Color ContourColor = new(0.15f, 0.10f, 0.06f, 0.6f);
    private static readonly Color GridLineColor = new(0f, 0f, 0f, 0.08f);
    private static readonly Color FoodColor = new(0.35f, 0.85f, 0.30f);
    private static readonly Color FoodEdge = new(0.12f, 0.40f, 0.10f);

    public static Color TeamColor(Team team) => team switch
    {
        Team.Red => new Color(0.90f, 0.25f, 0.20f),
        Team.Blue => new Color(0.25f, 0.50f, 0.95f),
        _ => Colors.White,
    };

    public MapData Map { get; private set; }

    public Vector2 WorldSize => Map == null ? Vector2.Zero : new Vector2(Map.Width, Map.Height) * TileSize;

    private int _maxHeight = 1;
    private IReadOnlyList<FoodPile> _food = Array.Empty<FoodPile>();

    // Drawn as a faint circle around each nest; 0 hides it.
    public float DefendLeash { get; set; }

    private readonly FoodLayer _foodLayer;

    // The cell colors, a pixel per cell. Drawn without smoothing so cells keep sharp edges when zoomed in.
    private ImageTexture _terrain;

    public MapView()
    {
        TextureFilter = TextureFilterEnum.Nearest;
        _foodLayer = new FoodLayer { MapView = this };
        AddChild(_foodLayer);
    }

    // Call when a pile's amount changes.
    public void RedrawFood() => _foodLayer.QueueRedraw();

    public void SetMap(MapData map, IReadOnlyList<FoodPile> food)
    {
        Map = map;
        _food = food;

        _maxHeight = 1;
        for (int y = 0; y < map.Height; y++)
            for (int x = 0; x < map.Width; x++)
                _maxHeight = Mathf.Max(_maxHeight, map[x, y].Height);

        QueueRedraw();
        RedrawFood();
    }

    public Vector2 GridToWorld(Vector2I cell) => (cell + new Vector2(0.5f, 0.5f)) * TileSize;

    public Vector2 GridToWorld(Vector2 gridPos) => (gridPos + new Vector2(0.5f, 0.5f)) * TileSize;

    public override void _Draw()
    {
        if (Map == null)
            return;

        DrawTerrain();
        DrawLeash();
        DrawNests();
    }

    private Rect2 CellRect(int x, int y) => new(x * TileSize, y * TileSize, TileSize, TileSize);

    // The whole terrain in a handful of draw calls, since the renderer handles every call again each frame:
    // the cell colors as one texture (a pixel per cell, kept sharp), then the grid lines, rock edges and
    // height contours each as one batch of lines.
    private void DrawTerrain()
    {
        var pixels = new byte[Map.Width * Map.Height * 4];
        var gridLines = new List<Vector2>();
        var rockEdges = new List<Vector2>();
        var contours = new List<Vector2>();

        for (int y = 0; y < Map.Height; y++)
        {
            for (int x = 0; x < Map.Width; x++)
            {
                Cell cell = Map[x, y];
                Rect2 rect = CellRect(x, y);
                Color color;

                if (cell.Terrain == Terrain.Rock)
                {
                    color = RockColor;
                    AddOutline(rockEdges, rect.Grow(-1));
                }
                else
                {
                    // Higher ground is drawn lighter, like a relief map.
                    color = LowGround.Lerp(HighGround, (float)cell.Height / _maxHeight);
                    AddOutline(gridLines, rect);
                }

                int i = (y * Map.Width + x) * 4;
                pixels[i] = (byte)(color.R * 255);
                pixels[i + 1] = (byte)(color.G * 255);
                pixels[i + 2] = (byte)(color.B * 255);
                pixels[i + 3] = 255;

                // Dark lines where the height changes.
                if (!cell.IsWalkable)
                    continue;
                float left = rect.Position.X;
                float top = rect.Position.Y;
                if (x + 1 < Map.Width && Map[x + 1, y].IsWalkable && Map[x + 1, y].Height != cell.Height)
                {
                    contours.Add(new Vector2(left + TileSize, top));
                    contours.Add(new Vector2(left + TileSize, top + TileSize));
                }
                if (y + 1 < Map.Height && Map[x, y + 1].IsWalkable && Map[x, y + 1].Height != cell.Height)
                {
                    contours.Add(new Vector2(left, top + TileSize));
                    contours.Add(new Vector2(left + TileSize, top + TileSize));
                }
            }
        }

        Image image = Image.CreateFromData(Map.Width, Map.Height, false, Image.Format.Rgba8, pixels);
        _terrain = ImageTexture.CreateFromImage(image);
        DrawTextureRect(_terrain, new Rect2(Vector2.Zero, WorldSize), false);

        if (gridLines.Count > 0)
            DrawMultiline(gridLines.ToArray(), GridLineColor, 1f);
        if (rockEdges.Count > 0)
            DrawMultiline(rockEdges.ToArray(), RockEdge, 2f);
        if (contours.Count > 0)
            DrawMultiline(contours.ToArray(), ContourColor, 2f);
    }

    // The four sides of a rectangle as line segments (pairs of points).
    private static void AddOutline(List<Vector2> segments, Rect2 rect)
    {
        Vector2 a = rect.Position;
        Vector2 b = new(rect.End.X, rect.Position.Y);
        Vector2 c = rect.End;
        Vector2 d = new(rect.Position.X, rect.End.Y);
        segments.Add(a); segments.Add(b);
        segments.Add(b); segments.Add(c);
        segments.Add(c); segments.Add(d);
        segments.Add(d); segments.Add(a);
    }

    private void DrawNests()
    {
        foreach ((Team team, var cells) in Map.Nests)
        {
            Color color = TeamColor(team);
            foreach (Vector2I c in cells)
            {
                Rect2 rect = CellRect(c.X, c.Y);
                DrawRect(rect, color with { A = 0.55f });
                DrawRect(rect.Grow(-2), color, filled: false, width: 2);
            }
        }
    }

    private void DrawLeash()
    {
        if (DefendLeash <= 0f)
            return;

        foreach ((Team team, var cells) in Map.Nests)
        {
            Vector2 center = Vector2.Zero;
            foreach (Vector2I c in cells)
                center += GridToWorld(c);
            center /= cells.Count;

            float radius = (DefendLeash + 0.5f) * TileSize;
            DrawCircle(center, radius, TeamColor(team) with { A = 0.06f });
            DrawArc(center, radius, 0, Mathf.Tau, 96, TeamColor(team) with { A = 0.35f }, 2f);
        }
    }

    /// <summary>The food piles, drawn above the terrain.</summary>
    private partial class FoodLayer : Node2D
    {
        public MapView MapView { get; set; }

        public override void _Draw()
        {
            if (MapView?.Map == null)
                return;

            float maxRadius = MapView.TileSize * 0.38f;
            foreach (FoodPile food in MapView._food)
            {
                Vector2 center = MapView.GridToWorld(food.Cell);

                // An empty pile shows as a faint ring until it regrows.
                if (food.Amount <= 0)
                {
                    DrawArc(center, maxRadius, 0, Mathf.Tau, 24, FoodEdge, 2);
                    continue;
                }

                // The circle shrinks as the pile is used up.
                float t = Mathf.Clamp(food.Amount / (float)food.StartAmount, 0.25f, 1f);
                DrawCircle(center, maxRadius * t, FoodColor);
                DrawArc(center, maxRadius * t, 0, Mathf.Tau, 24, FoodEdge, 2);
            }
        }
    }
}
