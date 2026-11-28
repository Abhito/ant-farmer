using AntFarmer.Sim;
using Godot;

namespace AntFarmer.View;

/// <summary>Nest health, ants, food, what each nest is building, the clock, and the end-of-match banner.</summary>
public partial class Hud : CanvasLayer
{
    public const float BarHeight = 64f;

    public const float BottomMargin = 30f;

    private Simulation _sim;

    private Label _redScore;
    private Label _blueScore;
    private Label _clock;
    private Label _info;
    private Control _banner;
    private Label _bannerTitle;
    private Label _bannerDetail;

    public bool Paused { get; set; }

    public string MapName { get; set; } = "";

    // The team whose fog of war is shown, if any.
    public Team? FogTeam { get; set; }

    private string Explored(Team team) => $"explored {_sim.Knowledge(team).ExploredFraction * 100f:0}%";

    // The colony's stance, once its controller steers by stance.
    private string StanceText(Team team, bool after)
    {
        if (!_sim.UsesAntAi(team))
            return "";
        string stance = _sim.Stance(team).ToString().ToUpper();
        return after ? $"  ·  {stance}" : $"{stance}  ·  ";
    }

    public void SetSimulation(Simulation sim)
    {
        EnsureBuilt();
        _sim = sim;
        SelectedAnt = null;
        _banner.Visible = false;
    }

    public override void _Ready() => EnsureBuilt();

    // Not in _Ready: the runner may hand us a simulation before our _Ready runs.
    private void EnsureBuilt()
    {
        if (_banner != null)
            return;

        BuildTopBar();
        BuildPanels();
        BuildBanner();
    }

    public override void _Process(double delta)
    {
        if (_sim == null)
            return;

        _redScore.Text = $"RED ({ControllerName(Team.Red)})  nest {NestHp(Team.Red)}{StanceText(Team.Red, after: true)}\n" +
                         $"{_sim.AliveCount(Team.Red)} ants  ·  {_sim.FoodBank[Team.Red]} food  ·  {Explored(Team.Red)}  ·  {Building(Team.Red)}";
        _blueScore.Text = $"{StanceText(Team.Blue, after: false)}nest {NestHp(Team.Blue)}  ({ControllerName(Team.Blue)}) BLUE\n" +
                          $"{Building(Team.Blue)}  ·  {Explored(Team.Blue)}  ·  {_sim.FoodBank[Team.Blue]} food  ·  {_sim.AliveCount(Team.Blue)} ants";

        int seconds = Mathf.CeilToInt(_sim.RemainingSeconds);
        _clock.Text = $"{seconds / 60}:{seconds % 60:00}";

        string paused = Paused ? "PAUSED  ·  " : "";
        string map = MapName.Length > 0 ? $"map {MapName}  ·  " : "";
        string fog = FogTeam is Team fogTeam ? $"{fogTeam.ToString().ToLower()}'s view" : "no fog view";
        _info.Text = $"{paused}{map}delivered red {_sim.Deliveries[Team.Red]}, blue {_sim.Deliveries[Team.Blue]}  ·  seed {_sim.Settings.Seed}  ·  " +
                     $"click an ant  ·  F {fog}  ·  C commanders  ·  L legend  ·  Space pause  ·  R restart";

        UpdatePanels();

        if (_sim.IsOver && !_banner.Visible)
            ShowBanner();
    }

    private string ControllerName(Team team) => _sim.Controller(team)?.Name ?? "no AI";

    private string NestHp(Team team) => Mathf.CeilToInt(_sim.NestHp[team]).ToString();

    private string Building(Team team)
    {
        var queue = _sim.BuildQueue(team);
        if (queue.Count == 0)
            return "idle";

        string more = queue.Count > 1 ? $" (+{queue.Count - 1})" : "";
        return $"building {queue[0].ToString().ToLower()} {_sim.BuildSecondsLeft(team):0.0}s{more}";
    }

    private void ShowBanner()
    {
        if (_sim.Winner is Team winner)
        {
            _bannerTitle.Text = $"{winner.ToString().ToUpper()} WINS";
            _bannerTitle.AddThemeColorOverride("font_color", MapView.TeamColor(winner));
        }
        else
        {
            _bannerTitle.Text = "DRAW";
            _bannerTitle.AddThemeColorOverride("font_color", Colors.White);
        }

        string how = _sim.EndReason == MatchEnd.NestDestroyed ? "nest destroyed" : "time up";
        _bannerDetail.Text = $"{how} after {_sim.ElapsedSeconds:0.0} s\n" +
                             $"nest HP: red {NestHp(Team.Red)}  –  {NestHp(Team.Blue)} blue\n" +
                             $"ants left: red {_sim.AliveCount(Team.Red)}  –  {_sim.AliveCount(Team.Blue)} blue\n\nR to restart";
        _banner.Visible = true;
    }

    private void BuildTopBar()
    {
        var background = new ColorRect
        {
            Color = new Color(0f, 0f, 0f, 0.55f),
        };
        background.SetAnchorsPreset(Control.LayoutPreset.TopWide);
        background.OffsetBottom = BarHeight;
        AddChild(background);

        var row = new HBoxContainer();
        row.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        row.OffsetLeft = 16;
        row.OffsetRight = -16;
        background.AddChild(row);

        _redScore = MakeLabel(20, MapView.TeamColor(Team.Red), HorizontalAlignment.Left);
        _clock = MakeLabel(28, Colors.White, HorizontalAlignment.Center);
        _blueScore = MakeLabel(20, MapView.TeamColor(Team.Blue), HorizontalAlignment.Right);
        foreach (Label label in new[] { _redScore, _clock, _blueScore })
        {
            label.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            label.VerticalAlignment = VerticalAlignment.Center;
            row.AddChild(label);
        }

        _info = MakeLabel(14, new Color(1f, 1f, 1f, 0.75f), HorizontalAlignment.Center);
        _info.SetAnchorsPreset(Control.LayoutPreset.BottomWide);
        _info.OffsetTop = -26;
        _info.OffsetBottom = -6;
        AddChild(_info);
    }

    private void BuildBanner()
    {
        var center = new CenterContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        center.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        AddChild(center);
        _banner = center;
        _banner.Visible = false;

        var panel = new PanelContainer();
        panel.AddThemeStyleboxOverride("panel", new StyleBoxFlat
        {
            BgColor = new Color(0.05f, 0.04f, 0.03f, 0.85f),
            CornerRadiusTopLeft = 10,
            CornerRadiusTopRight = 10,
            CornerRadiusBottomLeft = 10,
            CornerRadiusBottomRight = 10,
            ContentMarginLeft = 48,
            ContentMarginRight = 48,
            ContentMarginTop = 24,
            ContentMarginBottom = 24,
        });
        center.AddChild(panel);

        var column = new VBoxContainer();
        panel.AddChild(column);

        _bannerTitle = MakeLabel(48, Colors.White, HorizontalAlignment.Center);
        _bannerDetail = MakeLabel(20, Colors.White, HorizontalAlignment.Center);
        column.AddChild(_bannerTitle);
        column.AddChild(_bannerDetail);
    }

    private static Label MakeLabel(int fontSize, Color color, HorizontalAlignment align)
    {
        var label = new Label { HorizontalAlignment = align };
        label.AddThemeFontSizeOverride("font_size", fontSize);
        label.AddThemeColorOverride("font_color", color);
        label.AddThemeColorOverride("font_outline_color", Colors.Black);
        label.AddThemeConstantOverride("outline_size", 6);
        return label;
    }
}
