using System;
using System.Collections.Generic;
using System.Linq;
using AntFarmer.Sim;
using Godot;

namespace AntFarmer.View;

/// <summary>
/// The inspector on the left. Click a nest to see that colony: its nest, commander and a list of its ants.
/// Click an ant (in the list or on the map) to see what it's doing, its stats, and how it scored each of
/// its options.
/// </summary>
public partial class Hud
{
    public const float InspectorWidth = 330f;

    public event Action<Ant> AntPicked;
    public event Action<Team> ColonyPicked;
    public event Action SelectionCleared;
    public event Action<bool> FollowToggled;
    public event Action GoToSelection;

    // The ant shown, if any. With an ant selected, the back button returns to its colony.
    public Ant SelectedAnt { get; set; }

    // The colony shown when no ant is selected.
    public Team? SelectedColony { get; set; }

    // The ant under the mouse in the colony list, so the map can highlight it.
    public Ant HoveredAnt { get; private set; }

    // Whether the camera is following the selected ant.
    public bool Following { get; set; }

    private static readonly Color Dim = new(1f, 1f, 1f, 0.65f);
    private static readonly Color Doing = new(1f, 0.85f, 0.35f);

    private PanelContainer _inspector;
    private Button _backButton;
    private Label _inspectorTitle;
    private ScrollContainer _inspectorScroll;
    private VBoxContainer _inspectorBody;
    private Label _inspectorText;
    private Button _goToButton;
    private Button _followButton;
    private Label _scoresTitle;
    private GridContainer _scores;
    private VBoxContainer _antList;
    private Label _commanderText;

    // The ants listed now, so the list is only rebuilt when ants are born, die or go out of sight.
    private string _listedKey = "";
    private readonly Dictionary<int, Button> _antRows = new();

    private void BuildInspector()
    {
        _inspector = new PanelContainer { Visible = false };
        _inspector.AddThemeStyleboxOverride("panel", new StyleBoxFlat
        {
            BgColor = new Color(0.05f, 0.04f, 0.03f, 0.85f),
            CornerRadiusTopLeft = 6,
            CornerRadiusTopRight = 6,
            CornerRadiusBottomLeft = 6,
            CornerRadiusBottomRight = 6,
            ContentMarginLeft = 12,
            ContentMarginRight = 8,
            ContentMarginTop = 8,
            ContentMarginBottom = 10,
        });
        _inspector.CustomMinimumSize = new Vector2(InspectorWidth, 0);
        _inspector.Position = new Vector2(10, BarHeight + 8);
        StopWheel(_inspector);
        AddChild(_inspector);

        var column = new VBoxContainer();
        column.AddThemeConstantOverride("separation", 6);
        _inspector.AddChild(column);

        // Header: back, title, close.
        var header = new HBoxContainer();
        column.AddChild(header);
        _backButton = SmallButton("‹ Colony", "Back to this ant's colony");
        _backButton.Pressed += () =>
        {
            if (SelectedAnt != null)
                ColonyPicked?.Invoke(SelectedAnt.Team);
        };
        header.AddChild(_backButton);
        _inspectorTitle = MakeLabel(17, Colors.White, HorizontalAlignment.Left);
        _inspectorTitle.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        _inspectorTitle.VerticalAlignment = VerticalAlignment.Center;
        header.AddChild(_inspectorTitle);
        Button close = SmallButton("×", "Close (Esc)");
        close.Pressed += () => SelectionCleared?.Invoke();
        header.AddChild(close);

        _inspectorScroll = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        column.AddChild(_inspectorScroll);
        _inspectorBody = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        _inspectorBody.AddThemeConstantOverride("separation", 6);
        _inspectorScroll.AddChild(_inspectorBody);

        _inspectorText = MakeLabel(13, Colors.White, HorizontalAlignment.Left);
        _inspectorText.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _inspectorText.CustomMinimumSize = new Vector2(InspectorWidth - 40, 0);
        _inspectorBody.AddChild(_inspectorText);

        var actions = new HBoxContainer();
        _inspectorBody.AddChild(actions);
        _goToButton = SmallButton("Show on map", "Move the camera here");
        _goToButton.Pressed += () => GoToSelection?.Invoke();
        actions.AddChild(_goToButton);
        _followButton = SmallButton("Follow", "Keep the camera on this ant; drag the map to stop");
        _followButton.ToggleMode = true;
        _followButton.Toggled += on => FollowToggled?.Invoke(on);
        actions.AddChild(_followButton);

        _scoresTitle = MakeLabel(13, Dim, HorizontalAlignment.Left);
        _scoresTitle.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _scoresTitle.CustomMinimumSize = new Vector2(InspectorWidth - 40, 0);
        _inspectorBody.AddChild(_scoresTitle);
        _scores = new GridContainer { Columns = 3 };
        _scores.AddThemeConstantOverride("h_separation", 14);
        _inspectorBody.AddChild(_scores);

        _antList = new VBoxContainer();
        _antList.AddThemeConstantOverride("separation", 0);
        _inspectorBody.AddChild(_antList);

        // Below the ant list on the colony page: what the commander is doing and why.
        _commanderText = MakeLabel(13, Colors.White, HorizontalAlignment.Left);
        _commanderText.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _commanderText.CustomMinimumSize = new Vector2(InspectorWidth - 40, 0);
        _inspectorBody.AddChild(_commanderText);
    }

    private void UpdateInspector()
    {
        bool showAnt = SelectedAnt != null;
        bool showColony = !showAnt && SelectedColony != null;
        _inspector.Visible = showAnt || showColony;
        if (!_inspector.Visible)
        {
            HoveredAnt = null;
            return;
        }

        _backButton.Visible = showAnt;
        _followButton.Visible = showAnt && !SelectedAnt.IsDead;
        _followButton.SetPressedNoSignal(Following);
        _goToButton.Visible = !showAnt || !SelectedAnt.IsDead;
        _scoresTitle.Visible = showAnt;
        _scores.Visible = showAnt;
        _antList.Visible = showColony;
        _commanderText.Visible = showColony;

        if (showAnt)
            ShowAnt(SelectedAnt);
        else
            ShowColony(SelectedColony.Value);

        FitInspectorHeight();
    }

    // The panel grows with its content, up to the space between the bars; past that the body scrolls.
    private void FitInspectorHeight()
    {
        float available = GetViewport().GetVisibleRect().Size.Y - BarHeight - BottomMargin - 16f;
        float header = _inspector.GetCombinedMinimumSize().Y - _inspectorScroll.CustomMinimumSize.Y;
        float wanted = Mathf.Min(_inspectorBody.GetCombinedMinimumSize().Y, available - header);
        if (Mathf.IsEqualApprox(wanted, _inspectorScroll.CustomMinimumSize.Y))
            return;

        _inspectorScroll.CustomMinimumSize = new Vector2(0, Mathf.Max(0f, wanted));
        _inspector.Size = Vector2.Zero; // shrink back to the new minimum
    }

    private void ShowColony(Team team)
    {
        _inspectorTitle.Text = $"{team.ToString().ToUpper()} COLONY";
        _inspectorTitle.AddThemeColorOverride("font_color", MapView.TeamColor(team));
        _goToButton.Text = "Show nest";

        int lost = _sim.Ants.Count(a => a.Team == team && a.IsDead);
        string text = $"Nest {NestHp(team)} / {_sim.Settings.NestHp:0}  ·  {_sim.FoodBank[team]} food  ·  " +
                      $"{_sim.AliveCount(team)} of {_sim.Settings.PopulationCap} ants\n" +
                      $"{Building(team)}  ·  lost {lost}, killed {_sim.Kills[team]}";
        _commanderText.Text = $"\n{ControllerName(team).ToUpper()}\n{CommanderDetails(team)}";

        // Under fog, an enemy colony's ants are listed only while they're in sight.
        List<Ant> ants = _sim.Ants
            .Where(a => a.Team == team && !a.IsDead && (FogTeam is not Team fog || fog == team || _sim.Knowledge(fog).IsVisible(a)))
            .OrderBy(a => a.Type).ThenBy(a => a.Id).ToList();
        int hidden = _sim.AliveCount(team) - ants.Count;
        if (hidden > 0)
            text += $"\n{hidden} more not in {FogTeam.ToString().ToLower()}'s sight.";
        _inspectorText.Text = text;

        string key = team + ":" + string.Join(",", ants.Select(a => a.Id));
        if (key != _listedKey)
            RebuildAntList(ants, team);
        _listedKey = key;

        foreach (Ant ant in ants)
            _antRows[ant.Id].Text = RowText(ant);
    }

    private void RebuildAntList(List<Ant> ants, Team team)
    {
        foreach (Node child in _antList.GetChildren())
            child.QueueFree();
        _antRows.Clear();
        HoveredAnt = null;

        foreach (IGrouping<AntType, Ant> group in ants.GroupBy(a => a.Type))
        {
            var heading = new HBoxContainer();
            heading.AddChild(new AntIcon { Type = group.Key, Color = MapView.TeamColor(team) });
            Label name = MakeLabel(14, Colors.White, HorizontalAlignment.Left);
            name.Text = $"{Plural(group.Key)} ({group.Count()})";
            name.VerticalAlignment = VerticalAlignment.Center;
            heading.AddChild(name);
            _antList.AddChild(heading);

            foreach (Ant ant in group)
            {
                Button row = SmallButton(RowText(ant), "Show this ant");
                row.Flat = true;
                row.Alignment = HorizontalAlignment.Left;
                row.Pressed += () => AntPicked?.Invoke(ant);
                row.MouseEntered += () => HoveredAnt = ant;
                row.MouseExited += () =>
                {
                    if (HoveredAnt == ant)
                        HoveredAnt = null;
                };
                _antList.AddChild(row);
                _antRows[ant.Id] = row;
            }
        }
    }

    private static string RowText(Ant ant) =>
        $"    #{ant.Id}   {Describe(ant.Order.Role)}{(ant.CarryingFood ? ", with food" : "")}   ·   HP {ant.Hp:0.#}/{ant.MaxHp:0.#}";

    private void ShowAnt(Ant ant)
    {
        _listedKey = "";
        HoveredAnt = null;
        _inspectorTitle.Text = $"{ant.Team} {ant.Type.ToString().ToLower()} #{ant.Id}";
        _inspectorTitle.AddThemeColorOverride("font_color", MapView.TeamColor(ant.Team));
        _backButton.Text = $"‹ {ant.Team}";
        _goToButton.Text = "Show on map";

        AntStats stats = _sim.Stats(ant);
        string about = $"{TypeBlurb(ant.Type)}\n" +
                       $"cost {stats.Cost}  ·  HP {stats.Hp:0.#}  ·  damage {stats.AntDamage:0.##} to ants, {stats.NestDamage:0.##} to nests\n" +
                       $"speed {stats.Speed * _sim.Settings.AntSpeed:0.##} cells/s" + (stats.CarrySpeed < 1f ? $" ({stats.CarrySpeed * 100:0}% carrying)" : "") + $"  ·  range {stats.Range:0.#}  ·  sight {stats.Sight:0.#}" +
                       (stats.Flies ? "  ·  flies" : "") + (stats.CanGather ? "  ·  gathers" : "");

        if (ant.IsDead)
        {
            float died = ant.DiedTick / (float)_sim.Settings.TicksPerSecond;
            _inspectorText.Text = $"Died at {(int)died / 60}:{(int)died % 60:00}, after {ant.Kills} kills.\n\n{about}";
            ShowScores(null, null, "");
            return;
        }

        _inspectorText.Text = $"Now: {Describe(ant.Order.Role)}{(ant.CarryingFood ? ", carrying food" : "")}\n" +
                              $"HP {ant.Hp:0.#} / {ant.MaxHp:0.#}  ·  kills {ant.Kills}  ·  cell {ant.Cell.X}, {ant.Cell.Y}\n\n{about}";

        if (ant.BestScoredAction is not Role bestRole || ant.DecisionScores.Count == 0)
        {
            ShowScores(null, null, _sim.UsesAntAi(ant.Team) ? "No decision yet." : "Follows its controller's orders.");
            return;
        }

        string best = AntBrain.ActionName(bestRole);
        var scores = ant.DecisionScores
            .OrderByDescending(s => s.Score)
            .Select(s => (AntBrain.ActionName(s.Action), s.Score))
            .ToList();

        string scaled = ant.Type == AntType.Autonomous
            ? "It ignores the colony's stance."
            : $"Includes the {_sim.Stance(ant.Team).ToString().ToUpper()} stance's multipliers.";
        string doing = AntBrain.ActionName(ant.Order.Role);
        string note = best == doing ? "" : $" It scores {best} higher, but keeps its current job until the gain is big enough or the job is done.";
        ShowScores(scores, doing,
            $"How it scores its options (checked twice a second). {scaled}{note}");
    }

    // Fills the scores grid: action, score, and a marker on the one it's doing.
    private void ShowScores(List<(string Action, float Score)> scores, string doing, string title)
    {
        _scoresTitle.Text = title;
        int rows = scores?.Count ?? 0;
        while (_scores.GetChildCount() < rows * 3)
        {
            Label cell = MakeLabel(13, Colors.White, HorizontalAlignment.Left);
            _scores.AddChild(cell);
        }

        for (int i = 0; i < _scores.GetChildCount(); i++)
        {
            var cell = (Label)_scores.GetChild(i);
            int row = i / 3;
            cell.Visible = row < rows;
            if (row >= rows)
                continue;

            (string action, float score) = scores[row];
            bool current = action == doing;
            cell.AddThemeColorOverride("font_color", current ? Doing : Colors.White);
            cell.Text = (i % 3) switch
            {
                0 => action,
                1 => $"{score:0.00}",
                _ => current ? "◀ doing" : "",
            };
        }
    }

    private static string Plural(AntType type) => type == AntType.Autonomous ? "Autonomous" : $"{type}s";

    private static string TypeBlurb(AntType type) => type switch
    {
        AntType.Worker => "Gathers food and never fights.",
        AntType.Generalist => "Gathers, scouts, guards and fights, as the stance asks.",
        AntType.Soldier => "Ranged fighter that can hit flyers.",
        AntType.Autonomous => "Ranged, can hit flyers, and ignores the stance.",
        AntType.Flyer => "Flies over terrain; raids gatherers.",
        AntType.Breaker => "Slow and tough; breaks nests.",
        AntType.Bomber => "Explodes on its first bite, hurting every enemy ground ant nearby.",
        _ => "",
    };

    private static string Describe(Role role) => role switch
    {
        Role.Gather => "gathering",
        Role.Defend => "guarding the nest",
        Role.Intercept => "fighting",
        Role.AttackNest => "attacking the nest",
        Role.Rally => "waiting with the group",
        Role.Explore => "exploring",
        Role.Flee => "fleeing home",
        Role.Raid => "raiding",
        Role.Protect => "protecting gatherers",
        Role.StopPush => "going to stop an enemy push",
        Role.Watch => "keeping watch for enemy pushes",
        _ => role.ToString().ToLower(),
    };

    // The mouse wheel over a panel shouldn't fall through and zoom the map. A list long enough to scroll
    // takes the wheel first.
    private static void StopWheel(Control panel) =>
        panel.GuiInput += e =>
        {
            if (e is InputEventMouseButton { ButtonIndex: MouseButton.WheelUp or MouseButton.WheelDown or MouseButton.WheelLeft or MouseButton.WheelRight })
                panel.AcceptEvent();
        };

    private static Button SmallButton(string text, string tooltip)
    {
        var button = new Button { Text = text, TooltipText = tooltip, FocusMode = Control.FocusModeEnum.None };
        button.AddThemeFontSizeOverride("font_size", 13);
        return button;
    }

    /// <summary>A small picture of an ant type, for the colony list.</summary>
    private partial class AntIcon : Control
    {
        public AntType Type { get; set; }
        public Color Color { get; set; } = Colors.White;

        public AntIcon()
        {
            CustomMinimumSize = new Vector2(26, 26);
            MouseFilter = MouseFilterEnum.Ignore;
        }

        public override void _Draw() => AntShapes.Draw(this, Type, Size / 2f, Vector2.Right, Color, 18f, unit: 0.6f);
    }
}
