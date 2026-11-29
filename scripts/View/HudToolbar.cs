using System;
using System.Collections.Generic;
using AntFarmer.Sim;
using Godot;

namespace AntFarmer.View;

/// <summary>
/// The bottom toolbar: pause, restart, speed, fog of war view, map choice, fit view, and the legend toggle.
/// Each button has a keyboard shortcut too, shown in its tooltip. The game listens to the events.
/// </summary>
public partial class Hud
{
    public const float BottomMargin = 44f;

    private static readonly float[] Speeds = { 0.5f, 1f, 2f, 4f, 8f };

    // The first choice is the map file; the rest are the generator presets, in MapPreset order.
    private static readonly string[] MapChoices = { "Arena", "Open", "Caves", "Highlands", "Contested" };

    public event Action PauseToggled;
    public event Action RestartPressed;
    public event Action<float> SpeedChosen;
    public event Action<Team?> FogChosen;
    public event Action<int> MapChosen;
    public event Action NewMapPressed;
    public event Action FitViewPressed;
    public event Action<bool> KeepLearningToggled;

    // Whether a Commander keeps what it learned from one match to the next (set by the runner).
    public bool KeepLearning { get; set; }

    public float SimSpeed { get; set; } = 1f;

    // Index into MapChoices of the map being played.
    public int MapChoice { get; set; }

    private Button _pauseButton;
    private readonly Dictionary<float, Button> _speedButtons = new();
    private readonly Dictionary<string, Button> _fogButtons = new();
    private OptionButton _mapPicker;
    private Button _legendButton;
    private Button _keepLearningButton;
    private Label _info;

    private void BuildToolbar()
    {
        var bar = new PanelContainer();
        bar.AddThemeStyleboxOverride("panel", new StyleBoxFlat
        {
            BgColor = new Color(0f, 0f, 0f, 0.6f),
            ContentMarginLeft = 10,
            ContentMarginRight = 10,
            ContentMarginTop = 5,
            ContentMarginBottom = 5,
        });
        bar.SetAnchorsPreset(Control.LayoutPreset.BottomWide);
        bar.OffsetLeft = 0;
        bar.OffsetRight = 0;
        bar.OffsetTop = -BottomMargin;
        bar.OffsetBottom = 0;
        StopWheel(bar);
        AddChild(bar);

        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 4);
        bar.AddChild(row);

        _pauseButton = AddButton(row, "Pause", "Pause or resume (Space)");
        _pauseButton.CustomMinimumSize = new Vector2(70, 0);
        _pauseButton.Pressed += () => PauseToggled?.Invoke();
        AddButton(row, "Restart", "Restart the match (R)").Pressed += () => RestartPressed?.Invoke();

        row.AddChild(new VSeparator());
        row.AddChild(Caption("Speed"));
        var speedGroup = new ButtonGroup();
        foreach (float speed in Speeds)
        {
            Button button = AddButton(row, $"{speed:0.#}×", $"Run at {speed:0.#}× speed", speedGroup);
            button.Pressed += () => SpeedChosen?.Invoke(speed);
            _speedButtons[speed] = button;
        }

        row.AddChild(new VSeparator());
        row.AddChild(Caption("Fog"));
        var fogGroup = new ButtonGroup();
        foreach ((string name, Team? team) in new[] { ("Off", (Team?)null), ("Red", Team.Red), ("Blue", Team.Blue) })
        {
            string tip = team == null ? "Show everything (F cycles)" : $"Show only what {name.ToLower()} knows (F cycles)";
            Button button = AddButton(row, name, tip, fogGroup);
            button.Pressed += () => FogChosen?.Invoke(team);
            _fogButtons[name] = button;
        }

        row.AddChild(new VSeparator());
        _mapPicker = new OptionButton
        {
            FocusMode = Control.FocusModeEnum.None,
            TooltipText = "The arena map, or a generated map with this preset (1-4)",
        };
        _mapPicker.AddThemeFontSizeOverride("font_size", 14);
        foreach (string choice in MapChoices)
            _mapPicker.AddItem(choice);
        _mapPicker.ItemSelected += index => MapChosen?.Invoke((int)index);
        row.AddChild(_mapPicker);
        AddButton(row, "New map", "Generate a new map with the next seed (N)").Pressed += () => NewMapPressed?.Invoke();

        row.AddChild(new VSeparator());
        AddButton(row, "Fit view", "Zoom out to the whole map. Scroll to zoom, drag to move.").Pressed += () => FitViewPressed?.Invoke();
        _legendButton = AddButton(row, "Legend", "Show what each ant shape is (L)", toggle: true);
        _legendButton.Toggled += on => ShowLegend = on;
        _keepLearningButton = AddButton(row, "Keep learning",
            "When on, a Commander keeps the stance weights it learned when you restart or start a new map, instead of starting over", toggle: true);
        _keepLearningButton.Toggled += on => KeepLearningToggled?.Invoke(on);

        _info = MakeLabel(13, new Color(1f, 1f, 1f, 0.7f), HorizontalAlignment.Right);
        _info.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        _info.VerticalAlignment = VerticalAlignment.Center;
        _info.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        row.AddChild(_info);
    }

    // Shows the current state on the buttons, since the keyboard shortcuts can change it too.
    private void UpdateToolbar()
    {
        _pauseButton.Text = Paused ? "Resume" : "Pause";
        foreach ((float speed, Button button) in _speedButtons)
            button.SetPressedNoSignal(Mathf.IsEqualApprox(speed, SimSpeed));

        _fogButtons["Off"].SetPressedNoSignal(FogTeam == null);
        _fogButtons["Red"].SetPressedNoSignal(FogTeam == Team.Red);
        _fogButtons["Blue"].SetPressedNoSignal(FogTeam == Team.Blue);

        if (_mapPicker.Selected != MapChoice)
            _mapPicker.Select(MapChoice);
        _legendButton.SetPressedNoSignal(ShowLegend);
        _keepLearningButton.SetPressedNoSignal(KeepLearning);

        string paused = Paused ? "PAUSED  ·  " : "";
        string map = MapName.Length > 0 ? $"map {MapName}  ·  " : "";
        _info.Text = $"{paused}{map}delivered red {_sim.Deliveries[Team.Red]}, blue {_sim.Deliveries[Team.Blue]}  ·  seed {_sim.Settings.Seed}";
    }

    private static Button AddButton(Container row, string text, string tooltip, ButtonGroup group = null, bool toggle = false)
    {
        var button = new Button
        {
            Text = text,
            TooltipText = tooltip,
            // No keyboard focus, so Space still pauses instead of pressing the last button clicked.
            FocusMode = Control.FocusModeEnum.None,
            ToggleMode = toggle || group != null,
            ButtonGroup = group,
        };
        button.AddThemeFontSizeOverride("font_size", 14);
        row.AddChild(button);
        return button;
    }

    private static Label Caption(string text)
    {
        Label label = MakeLabel(13, new Color(1f, 1f, 1f, 0.7f), HorizontalAlignment.Right);
        label.Text = text;
        label.VerticalAlignment = VerticalAlignment.Center;
        return label;
    }
}
