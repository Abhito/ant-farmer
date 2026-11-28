using System.Collections.Generic;
using AntFarmer.Sim;
using Godot;

namespace AntFarmer.View;

/// <summary>
/// The top bar: one card per colony, mirrored on each side of the clock. Each card has the colony's name
/// and AI, its nest's health bar, and a row with its stance, ants, food, map explored, and what it's building.
/// </summary>
public partial class Hud
{
    private const float FlashSeconds = 0.3f;
    private static readonly Color StatColor = new(1f, 1f, 1f, 0.92f);

    private sealed class TeamCard
    {
        public Label Controller;
        public ProgressBar Hp;
        public StyleBoxFlat HpFill;
        public Label HpText;
        public PanelContainer StanceBadge;
        public Label Stance;
        public Label Ants, Food, Explored, BuildName;
        public ProgressBar Build;
        public float LastHp = -1f;
        public ulong FlashUntil;
    }

    private readonly Dictionary<Team, TeamCard> _cards = new();
    private Label _clock;
    private Label _clockCaption;

    private void BuildTopBar()
    {
        var background = new PanelContainer();
        background.AddThemeStyleboxOverride("panel", new StyleBoxFlat
        {
            BgColor = new Color(0.04f, 0.035f, 0.03f, 0.85f),
            BorderWidthBottom = 1,
            BorderColor = new Color(1f, 1f, 1f, 0.1f),
            ContentMarginLeft = 14,
            ContentMarginRight = 14,
            ContentMarginTop = 6,
            ContentMarginBottom = 6,
        });
        background.SetAnchorsPreset(Control.LayoutPreset.TopWide);
        background.OffsetBottom = BarHeight;
        AddChild(background);

        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", 18);
        background.AddChild(row);

        row.AddChild(BuildCard(Team.Red));
        row.AddChild(BuildClock());
        row.AddChild(BuildCard(Team.Blue));
    }

    private Control BuildClock()
    {
        var column = new VBoxContainer
        {
            CustomMinimumSize = new Vector2(110, 0),
            Alignment = BoxContainer.AlignmentMode.Center,
        };
        column.AddThemeConstantOverride("separation", -4);
        _clock = MakeLabel(28, Colors.White, HorizontalAlignment.Center);
        _clockCaption = MakeLabel(12, Dim, HorizontalAlignment.Center);
        _clockCaption.AddThemeConstantOverride("outline_size", 0);
        column.AddChild(_clock);
        column.AddChild(_clockCaption);
        return column;
    }

    // Red's card reads left to right from the screen edge; Blue's is its mirror image.
    private Control BuildCard(Team team)
    {
        bool mirrored = team == Team.Blue;
        Color color = MapView.TeamColor(team);
        var card = new TeamCard();
        _cards[team] = card;

        var column = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            Alignment = BoxContainer.AlignmentMode.Center,
        };
        column.AddThemeConstantOverride("separation", 5);

        // Name, AI and nest health.
        var top = new HBoxContainer();
        top.AddThemeConstantOverride("separation", 8);
        var name = MakeLabel(20, color, HorizontalAlignment.Left);
        name.Text = team.ToString().ToUpper();
        card.Controller = MakeLabel(14, Dim, HorizontalAlignment.Left);
        card.Controller.AddThemeConstantOverride("outline_size", 0);
        card.Controller.VerticalAlignment = VerticalAlignment.Center;
        card.Controller.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        (card.Hp, card.HpFill, card.HpText) = MakeHealthBar(color, mirrored);
        AddInOrder(top, mirrored, name, card.Controller, card.Hp);
        column.AddChild(top);

        // Stance, numbers and the build queue.
        var bottom = new HBoxContainer { Alignment = mirrored ? BoxContainer.AlignmentMode.End : BoxContainer.AlignmentMode.Begin };
        bottom.AddThemeConstantOverride("separation", 14);
        (card.StanceBadge, card.Stance) = MakeBadge(color);
        card.Ants = MakeStat();
        card.Food = MakeStat();
        card.Explored = MakeStat();
        card.Explored.AddThemeColorOverride("font_color", Dim);

        var build = new HBoxContainer();
        build.AddThemeConstantOverride("separation", 6);
        card.BuildName = MakeStat();
        card.Build = new ProgressBar
        {
            CustomMinimumSize = new Vector2(56, 8),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            ShowPercentage = false,
            MaxValue = 1,
            Step = 0,
        };
        card.Build.AddThemeStyleboxOverride("background", Rounded(new Color(0f, 0f, 0f, 0.5f), 3));
        card.Build.AddThemeStyleboxOverride("fill", Rounded(new Color(1f, 1f, 1f, 0.75f), 3));
        AddInOrder(build, mirrored, card.BuildName, card.Build);

        AddInOrder(bottom, mirrored, card.StanceBadge, card.Ants, card.Food, card.Explored, build);
        column.AddChild(bottom);
        return column;
    }

    private void UpdateTopBar()
    {
        int seconds = Mathf.CeilToInt(_sim.RemainingSeconds);
        _clock.Text = $"{seconds / 60}:{seconds % 60:00}";
        _clockCaption.Text = Paused ? "PAUSED" : "time left";
        _clockCaption.AddThemeColorOverride("font_color", Paused ? new Color(1f, 0.85f, 0.3f) : Dim);

        foreach ((Team team, TeamCard card) in _cards)
        {
            card.Controller.Text = ControllerName(team);

            // Nest health, flashing for a moment when it takes a hit.
            float hp = _sim.NestHp[team];
            float max = _sim.Settings.NestHp;
            ulong now = Time.GetTicksMsec();
            if (card.LastHp >= 0f && hp < card.LastHp)
                card.FlashUntil = now + (ulong)(FlashSeconds * 1000f);
            card.LastHp = hp;
            card.Hp.MaxValue = max;
            card.Hp.Value = hp;
            Color color = MapView.TeamColor(team);
            card.HpFill.BgColor = now < card.FlashUntil ? color.Lerp(Colors.White, 0.6f) : color;
            card.HpText.Text = $"Nest  {Mathf.CeilToInt(hp)} / {max:0}";

            bool steered = _sim.UsesAntAi(team);
            card.StanceBadge.Visible = steered;
            if (steered)
            {
                Stance stance = _sim.Stance(team);
                card.Stance.Text = stance.ToString().ToUpper();
                card.StanceBadge.TooltipText = $"{stance}: {StanceMeaning(stance)}";
            }

            card.Ants.Text = $"{_sim.AliveCount(team)} ants";
            card.Food.Text = $"{_sim.FoodBank[team]} food";
            card.Explored.Text = $"{_sim.Knowledge(team).ExploredFraction * 100f:0}% explored";

            var queue = _sim.BuildQueue(team);
            if (queue.Count == 0)
            {
                card.BuildName.Text = "not building";
                card.BuildName.AddThemeColorOverride("font_color", Dim);
                card.Build.Visible = false;
            }
            else
            {
                float total = _sim.Settings.Stats(queue[0]).BuildSeconds;
                string more = queue.Count > 1 ? $" +{queue.Count - 1}" : "";
                card.BuildName.Text = $"{queue[0]}{more}";
                card.BuildName.AddThemeColorOverride("font_color", StatColor);
                card.Build.Visible = true;
                card.Build.Value = total > 0f ? 1f - _sim.BuildSecondsLeft(team) / total : 1f;
            }
        }
    }

    private static string StanceMeaning(Stance stance) => stance switch
    {
        Stance.Explore => "scouting for food and the enemy nest",
        Stance.Expand => "gathering, with fighters guarding the gatherers",
        Stance.Defend => "everyone who can fight stays near the nest",
        Stance.Amass => "building up a strike group at the rally point",
        Stance.Raid => "hunting the enemy's gatherers",
        Stance.Assault => "the Breakers push for the enemy nest, the rest escort them",
        Stance.Intercept => "meeting an enemy push before it reaches our nest",
        _ => "",
    };

    private static (ProgressBar Bar, StyleBoxFlat Fill, Label Text) MakeHealthBar(Color color, bool mirrored)
    {
        var bar = new ProgressBar
        {
            CustomMinimumSize = new Vector2(150, 22),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            ShowPercentage = false,
            Step = 0,
            // Both bars drain toward the clock.
            FillMode = (int)(mirrored ? ProgressBar.FillModeEnum.EndToBegin : ProgressBar.FillModeEnum.BeginToEnd),
            TooltipText = "Nest health. The colony loses when it reaches 0.",
        };
        StyleBoxFlat back = Rounded(new Color(0f, 0f, 0f, 0.55f), 5);
        back.BorderWidthTop = back.BorderWidthBottom = back.BorderWidthLeft = back.BorderWidthRight = 1;
        back.BorderColor = new Color(1f, 1f, 1f, 0.18f);
        StyleBoxFlat fill = Rounded(color, 5);
        bar.AddThemeStyleboxOverride("background", back);
        bar.AddThemeStyleboxOverride("fill", fill);

        var text = MakeLabel(13, Colors.White, HorizontalAlignment.Center);
        text.VerticalAlignment = VerticalAlignment.Center;
        text.AddThemeConstantOverride("outline_size", 4);
        text.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        bar.AddChild(text);
        return (bar, fill, text);
    }

    private static (PanelContainer Badge, Label Text) MakeBadge(Color color)
    {
        var badge = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Stop };
        StyleBoxFlat style = Rounded(color.Darkened(0.45f) with { A = 0.9f }, 4);
        style.ContentMarginLeft = style.ContentMarginRight = 7;
        style.ContentMarginTop = style.ContentMarginBottom = 1;
        badge.AddThemeStyleboxOverride("panel", style);
        var text = MakeLabel(13, Colors.White, HorizontalAlignment.Center);
        text.AddThemeConstantOverride("outline_size", 0);
        badge.AddChild(text);
        return (badge, text);
    }

    private static Label MakeStat()
    {
        var label = MakeLabel(15, StatColor, HorizontalAlignment.Left);
        label.AddThemeConstantOverride("outline_size", 0);
        return label;
    }

    private static StyleBoxFlat Rounded(Color color, int radius) => new()
    {
        BgColor = color,
        CornerRadiusTopLeft = radius,
        CornerRadiusTopRight = radius,
        CornerRadiusBottomLeft = radius,
        CornerRadiusBottomRight = radius,
    };

    private static void AddInOrder(Container parent, bool reversed, params Control[] children)
    {
        for (int i = 0; i < children.Length; i++)
            parent.AddChild(children[reversed ? children.Length - 1 - i : i]);
    }
}
