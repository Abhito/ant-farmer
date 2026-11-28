using System;
using Godot;

namespace AntFarmer.View;

/// <summary>
/// The map camera. The mouse wheel (or a trackpad pinch) zooms toward the cursor; dragging with any mouse
/// button pans. A left click that isn't a drag is reported through Clicked, so the game can select what's
/// under the mouse. It can also follow a moving target, such as the selected ant.
/// </summary>
public partial class MapCamera : Camera2D
{
    // Each wheel notch zooms by this factor.
    [Export] public float ZoomStep { get; set; } = 1.15f;

    // Zoom limits, relative to the zoom that fits the whole map on screen.
    [Export] public float MinZoomFactor { get; set; } = 0.6f;
    [Export] public float MaxZoomFactor { get; set; } = 8f;

    // A left press that moves farther than this many pixels is a drag, not a click.
    [Export] public float DragThreshold { get; set; } = 6f;

    // A left click on the map that wasn't a drag, with the world position clicked.
    public event Action<Vector2> Clicked;

    // Where to keep the camera centered each frame, in world coordinates; null stops following.
    public Func<Vector2?> FollowTarget
    {
        get => _followTarget;
        set
        {
            _followTarget = value;
            if (value != null)
                _moved = true;
        }
    }

    public bool IsFollowing => FollowTarget != null;

    private Func<Vector2?> _followTarget;

    // Pixels on the left covered by a side panel. The fitted view leaves them free, and EnsureVisible keeps
    // things out from under them.
    public float LeftInset
    {
        get => _leftInset;
        set
        {
            if (Mathf.IsEqualApprox(value, _leftInset))
                return;
            _leftInset = value;
            if (_moved)
                Clamp();
            else
                FitMap();
        }
    }

    private float _leftInset;

    private Rect2 _map;
    private float _topInset;
    private float _bottomInset;
    private float _fill = 1f;
    private float _fitZoom = 1f;

    // True once the player has zoomed or panned; then a window resize keeps their view.
    private bool _moved;

    private MouseButton? _held;
    private Vector2 _pressedAt;
    private bool _dragging;

    public override void _Ready() => GetViewport().SizeChanged += OnResized;

    /// <summary>
    /// Shows this map, fitted into the screen between the top inset and the bottom inset (in pixels).
    /// Fill is how much of the free space the map takes.
    /// </summary>
    public void ShowMap(Rect2 map, float topInset, float bottomInset, float fill)
    {
        _map = map;
        _topInset = topInset;
        _bottomInset = bottomInset;
        _fill = fill;
        FitMap();
    }

    /// <summary>Zooms out to show the whole map again.</summary>
    public void FitMap()
    {
        FollowTarget = null;
        _moved = false;
        UpdateFitZoom();
        SetZoom(_fitZoom);

        // The free area's center sits this many pixels right of and below the window's center.
        var screenOffset = new Vector2(_leftInset / 2f, (_topInset - _bottomInset) / 2f);
        Position = _map.GetCenter() - screenOffset / _fitZoom;
    }

    /// <summary>Pans just enough that this world point isn't under the side panel or off screen.</summary>
    public void EnsureVisible(Vector2 world)
    {
        const float margin = 60f;
        Vector2 view = GetViewportRect().Size;
        float zoom = Zoom.X;
        Vector2 screen = (world - Position) * zoom + view / 2f;
        float minX = _leftInset + margin;
        float maxX = view.X - margin;
        float minY = _topInset + margin;
        float maxY = view.Y - _bottomInset - margin;

        Vector2 shift = new(
            screen.X < minX ? screen.X - minX : screen.X > maxX ? screen.X - maxX : 0f,
            screen.Y < minY ? screen.Y - minY : screen.Y > maxY ? screen.Y - maxY : 0f);
        if (shift == Vector2.Zero)
            return;

        Position += shift / zoom;
        Clamp();
    }

    public void CenterOn(Vector2 world)
    {
        FollowTarget = null;
        _moved = true;
        Position = world;
        Clamp();
    }

    public override void _Process(double delta)
    {
        if (FollowTarget == null)
            return;

        if (FollowTarget() is Vector2 target)
        {
            Position = target;
            Clamp();
        }
        else
        {
            FollowTarget = null;
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        switch (@event)
        {
            case InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.WheelUp or MouseButton.WheelDown } wheel:
                // Trackpads send fractional notches.
                float notches = wheel.Factor > 0f ? wheel.Factor : 1f;
                float step = Mathf.Pow(ZoomStep, notches);
                ZoomAt(wheel.Position, wheel.ButtonIndex == MouseButton.WheelUp ? step : 1f / step);
                GetViewport().SetInputAsHandled();
                break;

            case InputEventMouseButton { ButtonIndex: MouseButton.Left or MouseButton.Right or MouseButton.Middle } button:
                if (button.Pressed && _held == null)
                {
                    _held = button.ButtonIndex;
                    _pressedAt = button.Position;
                    // Right and middle only ever drag; left is a click unless it moves.
                    _dragging = button.ButtonIndex != MouseButton.Left;
                }
                else if (!button.Pressed && button.ButtonIndex == _held)
                {
                    if (!_dragging && _held == MouseButton.Left)
                        Clicked?.Invoke(ScreenToWorld(button.Position));
                    _held = null;
                    _dragging = false;
                }
                GetViewport().SetInputAsHandled();
                break;

            case InputEventMouseMotion motion when _held != null:
                if (!_dragging && motion.Position.DistanceTo(_pressedAt) > DragThreshold)
                    _dragging = true;
                if (_dragging)
                    Pan(-motion.Relative / Zoom.X);
                GetViewport().SetInputAsHandled();
                break;

            case InputEventMagnifyGesture pinch:
                ZoomAt(pinch.Position, pinch.Factor);
                GetViewport().SetInputAsHandled();
                break;

            case InputEventPanGesture swipe:
                Pan(swipe.Delta * 16f / Zoom.X);
                GetViewport().SetInputAsHandled();
                break;
        }
    }

    // Zooms keeping the world point under the cursor in place (or the center, while following).
    private void ZoomAt(Vector2 screenPosition, float factor)
    {
        float before = Zoom.X;
        float after = Mathf.Clamp(before * factor, _fitZoom * MinZoomFactor, _fitZoom * MaxZoomFactor);
        if (Mathf.IsEqualApprox(before, after))
            return;

        Vector2 offset = IsFollowing ? Vector2.Zero : screenPosition - GetViewportRect().Size / 2f;
        Vector2 world = Position + offset / before;
        SetZoom(after);
        Position = world - offset / after;
        _moved = true;
        Clamp();
    }

    private void Pan(Vector2 worldDelta)
    {
        FollowTarget = null;
        Position += worldDelta;
        _moved = true;
        Clamp();
    }

    // Keeps the screen's center over the map, allowing for the HUD bars.
    private void Clamp()
    {
        float zoom = Zoom.X;
        Position = new Vector2(
            Mathf.Clamp(Position.X, _map.Position.X - _leftInset / zoom, _map.End.X),
            Mathf.Clamp(Position.Y, _map.Position.Y - _topInset / zoom, _map.End.Y + _bottomInset / zoom));
    }

    private void UpdateFitZoom()
    {
        if (_map.Size.X <= 0 || _map.Size.Y <= 0)
            return;

        Vector2 free = GetViewportRect().Size - new Vector2(_leftInset, _topInset + _bottomInset);
        _fitZoom = Mathf.Min(free.X / _map.Size.X, free.Y / _map.Size.Y) * _fill;
    }

    public Vector2 ScreenToWorld(Vector2 screen) => Position + (screen - GetViewportRect().Size / 2f) / Zoom.X;

    private void SetZoom(float zoom) => Zoom = new Vector2(zoom, zoom);

    private void OnResized()
    {
        if (!_moved)
        {
            FitMap();
            return;
        }

        UpdateFitZoom();
        SetZoom(Mathf.Clamp(Zoom.X, _fitZoom * MinZoomFactor, _fitZoom * MaxZoomFactor));
        Clamp();
    }
}
