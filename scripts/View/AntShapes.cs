using AntFarmer.Sim;
using Godot;

namespace AntFarmer.View;

/// <summary>
/// How each ant type looks. Shared by the map view and the legend, so both always match.
/// Every ant is a body and a head in its team's color; the type adds a size and a mark:
/// Worker small and plain, Generalist plain, Soldier a white ring, Autonomous a yellow diamond,
/// Flyer wings and a shadow (it's in the air), Breaker big with an orange square, Bomber small with a red
/// starburst.
/// </summary>
public static class AntShapes
{
    public static readonly Color FoodColor = new(0.35f, 0.85f, 0.30f);
    private static readonly Color Outline = new(0f, 0f, 0f, 0.65f);
    private static readonly Color SoldierRing = new(1f, 1f, 1f, 0.95f);
    private static readonly Color BreakerSquare = new(1f, 0.6f, 0.15f, 0.95f);
    private static readonly Color AutonomousDiamond = new(1f, 0.9f, 0.2f, 0.95f);
    private static readonly Color FlyerWings = new(0.8f, 0.92f, 1f, 0.9f);
    private static readonly Color Shadow = new(0f, 0f, 0f, 0.35f);
    public static readonly Color BlastColor = new(1f, 0.35f, 0.1f, 0.95f);

    // Body radius for a type, as a share of a tile.
    public static float Size(AntType type) => type switch
    {
        AntType.Worker => 0.32f,
        AntType.Flyer => 0.36f,
        AntType.Breaker => 1.2f,   // three times a Soldier
        AntType.Bomber => 0.34f,
        _ => 0.4f,
    };

    // The largest body drawn in a small icon (legend, inspector), so a Breaker still fits its row.
    public const float IconMaxSize = 0.62f;

    /// <summary>
    /// Draws one ant. Unit is how many pixels a mark's line width and gap scale from. MaxSize caps the body
    /// radius (as a share of a tile), for icons.
    /// </summary>
    public static void Draw(CanvasItem canvas, AntType type, Vector2 center, Vector2 heading, Color teamColor,
        float tile, bool carrying = false, float unit = 1f, float maxSize = float.MaxValue)
    {
        float body = tile * Mathf.Min(Size(type), maxSize);
        float head = body * 0.57f;
        float line = 2.5f * unit;

        if (type == AntType.Flyer)
        {
            // A shadow on the ground below and behind it, so it reads as airborne.
            canvas.DrawCircle(center + new Vector2(body * 0.6f, body * 1.1f), body * 1.1f, Shadow);
        }

        switch (type)
        {
            case AntType.Soldier:
                canvas.DrawArc(center, body + 5f * unit, 0, Mathf.Tau, 24, SoldierRing, line);
                break;
            case AntType.Breaker:
                float half = body + 4f * unit;
                canvas.DrawRect(new Rect2(center - Vector2.One * half, Vector2.One * half * 2), BreakerSquare, filled: false, width: line);
                break;
            case AntType.Autonomous:
                DrawDiamond(canvas, center, body + 6f * unit, AutonomousDiamond, line);
                break;
            case AntType.Flyer:
                DrawWings(canvas, center, heading, body);
                break;
            case AntType.Bomber:
                DrawStarburst(canvas, center, body + 2f * unit, body + 7f * unit, BlastColor, line);
                break;
        }

        Vector2 headCenter = center + heading * (body + head * 0.6f);
        canvas.DrawCircle(center, body + 1.5f * unit, Outline);
        canvas.DrawCircle(headCenter, head + 1.5f * unit, Outline);
        canvas.DrawCircle(center, body, teamColor);
        canvas.DrawCircle(headCenter, head, teamColor.Lightened(0.2f));

        if (carrying)
            canvas.DrawCircle(headCenter + heading * head, head * 0.9f, FoodColor);
    }

    private static void DrawDiamond(CanvasItem canvas, Vector2 center, float radius, Color color, float width)
    {
        var points = new[]
        {
            center + new Vector2(0, -radius), center + new Vector2(radius, 0),
            center + new Vector2(0, radius), center + new Vector2(-radius, 0), center + new Vector2(0, -radius),
        };
        canvas.DrawPolyline(points, color, width);
    }

    // Eight short spikes around the body.
    private static void DrawStarburst(CanvasItem canvas, Vector2 center, float inner, float outer, Color color, float width)
    {
        for (int i = 0; i < 8; i++)
        {
            Vector2 direction = Vector2.Right.Rotated(i * Mathf.Tau / 8f);
            canvas.DrawLine(center + direction * inner, center + direction * outer, color, width);
        }
    }

    // Two wings out to the sides of the body, swept back.
    private static void DrawWings(CanvasItem canvas, Vector2 center, Vector2 heading, float body)
    {
        Vector2 side = heading.Orthogonal();
        Vector2 back = -heading * body * 0.7f;
        foreach (float sign in new[] { 1f, -1f })
        {
            Vector2 tip = center + side * sign * body * 2.6f + back;
            var wing = new[] { center + heading * body * 0.5f, tip, center + back };
            canvas.DrawColoredPolygon(wing, FlyerWings);
            canvas.DrawPolyline(new[] { wing[0], wing[1], wing[2] }, Outline, 1.2f);
        }
    }
}
