using System;
using AntFarmer.Sim;
using Godot;

namespace AntFarmer.View;

/// <summary>
/// The heads-up display and the end-of-match banner. The top bar, the toolbar, the inspector (with its
/// commander section) and the legend are in the other Hud files.
/// </summary>
public partial class Hud : CanvasLayer
{
    public const float BarHeight = 64f;

    private Simulation _sim;

    private Control _banner;
    private Label _bannerTitle;
    private Label _bannerDetail;

    public bool Paused { get; set; }

    public string MapName { get; set; } = "";

    // The team whose fog of war is shown, if any.
    public Team? FogTeam { get; set; }

    public void SetSimulation(Simulation sim)
    {
        EnsureBuilt();
        _sim = sim;
        SelectedAnt = null;
        SelectedColony = null;
        HoveredAnt = null;
        _listedKey = "";
        foreach (TeamCard card in _cards.Values)
        {
            card.LastHp = -1f;
            card.FlashUntil = 0;
        }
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
        BuildInspector();
        BuildToolbar();
        BuildBanner();
    }

    public override void _Process(double delta)
    {
        if (_sim == null)
            return;

        UpdateTopBar();
        UpdateToolbar();
        UpdatePanels();
        UpdateInspector();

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
                             $"ants left: red {_sim.AliveCount(Team.Red)}  –  {_sim.AliveCount(Team.Blue)} blue\n";
        _banner.Visible = true;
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

        var restart = new Button { Text = "Play again", FocusMode = Control.FocusModeEnum.None, SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter };
        restart.AddThemeFontSizeOverride("font_size", 18);
        restart.Pressed += () => RestartPressed?.Invoke();
        column.AddChild(restart);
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
