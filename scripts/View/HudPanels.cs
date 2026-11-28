using System.Linq;
using AntFarmer.Sim;
using AntFarmer.Sim.Ai.Commander;
using Godot;

namespace AntFarmer.View;

/// <summary>
/// The HUD's explanation panels: what each commander is doing and why (C), the clicked ant's choice and
/// scores, and the legend of ant shapes (L).
/// </summary>
public partial class Hud
{
    public const float PanelWidth = 430f;

    // The ant clicked on, if any.
    public Ant SelectedAnt { get; set; }

    public bool ShowCommanders { get; set; } = true;
    public bool ShowLegend { get; set; }

    private Label _redCommander;
    private Label _blueCommander;
    private Control _redCommanderPanel;
    private Control _blueCommanderPanel;
    private Label _selection;
    private Control _selectionPanel;
    private Control _legendPanel;

    private void BuildPanels()
    {
        (_redCommanderPanel, _redCommander) = MakePanel(HorizontalAlignment.Left);
        _redCommanderPanel.Position = new Vector2(10, BarHeight + 8);

        (_blueCommanderPanel, _blueCommander) = MakePanel(HorizontalAlignment.Left);
        _blueCommanderPanel.SetAnchorsPreset(Control.LayoutPreset.TopRight);
        _blueCommanderPanel.GrowHorizontal = Control.GrowDirection.Begin;
        _blueCommanderPanel.Position = new Vector2(-PanelWidth - 10, BarHeight + 8);

        (_selectionPanel, _selection) = MakePanel(HorizontalAlignment.Left);
        _selectionPanel.SetAnchorsPreset(Control.LayoutPreset.BottomLeft);
        _selectionPanel.GrowVertical = Control.GrowDirection.Begin;
        _selectionPanel.Position = new Vector2(10, -BottomMargin - 10);

        var legend = new Legend();
        _legendPanel = WrapInPanel(legend);
        _legendPanel.SetAnchorsPreset(Control.LayoutPreset.BottomRight);
        _legendPanel.GrowHorizontal = Control.GrowDirection.Begin;
        _legendPanel.GrowVertical = Control.GrowDirection.Begin;
        _legendPanel.Position = new Vector2(-10, -BottomMargin - 10);
    }

    private void UpdatePanels()
    {
        _redCommanderPanel.Visible = ShowCommanders;
        _blueCommanderPanel.Visible = ShowCommanders;
        if (ShowCommanders)
        {
            _redCommander.Text = CommanderText(Team.Red);
            _blueCommander.Text = CommanderText(Team.Blue);
        }

        _selectionPanel.Visible = SelectedAnt != null;
        if (SelectedAnt != null)
            _selection.Text = SelectionText(SelectedAnt);

        _legendPanel.Visible = ShowLegend;

        // Keep the right-hand and bottom panels against their edges as their text grows.
        _blueCommanderPanel.Position = new Vector2(GetViewport().GetVisibleRect().Size.X - _blueCommanderPanel.Size.X - 10, BarHeight + 8);
        _selectionPanel.Position = new Vector2(10, GetViewport().GetVisibleRect().Size.Y - BottomMargin - 10 - _selectionPanel.Size.Y);
        _legendPanel.Position = GetViewport().GetVisibleRect().Size - _legendPanel.Size - new Vector2(10, BottomMargin + 10);
    }

    private string CommanderText(Team team)
    {
        if (!_sim.UsesAntAi(team))
            return $"{team.ToString().ToUpper()}: no stance yet";

        string text = $"{team.ToString().ToUpper()}  ·  stance {_sim.Stance(team).ToString().ToUpper()}\n" +
                      $"why: {_sim.StanceReason(team)}";

        if (_sim.LastBuild(team) is { } build)
            text += $"\nbuilt a {build.Type.ToString().ToLower()} at {build.Time:0} s: {build.Reason}";

        if (_sim.Controller(team) is CommanderController commander)
        {
            text += $"\nlearned weights: {commander.Weights}";
            if (commander.History.Count > 0)
            {
                var last = commander.History[^1];
                text += $"\nlast round: {last.Stance} scored {last.Fitness:0.00} (gain {last.Gain:0})";
            }
        }

        Blackboard board = _sim.Blackboard(team);
        text += $"\nknows: {_sim.Knowledge(team).Piles.Count} piles, enemy nest {(board.EnemyNestKnown ? "found" : "not found")}, " +
                $"enemy army ~{board.EnemyArmyRecent:0} vs ours {board.MyArmyValue:0}";
        return text;
    }

    private string SelectionText(Ant ant)
    {
        string who = $"{ant.Team} {ant.Type.ToString().ToLower()} #{ant.Id}";
        if (ant.IsDead)
            return $"{who}: dead";

        string text = $"{who}  ·  HP {ant.Hp:0.#}/{ant.MaxHp:0.#}  ·  {Describe(ant.Order.Role)}" +
                      (ant.CarryingFood ? ", carrying food" : "");

        // The ant's own reasoning: "chosen: action score, action score, ...".
        int colon = ant.Thought.IndexOf(": ");
        if (colon > 0)
            text += $"\nscores: {ant.Thought[(colon + 2)..]}";
        else if (!_sim.UsesAntAi(ant.Team))
            text += "\n(follows its controller's orders)";

        return text;
    }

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
        _ => role.ToString().ToLower(),
    };

    private (Control Panel, Label Text) MakePanel(HorizontalAlignment align)
    {
        Label label = MakeLabel(13, Colors.White, align);
        label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        label.CustomMinimumSize = new Vector2(PanelWidth - 24, 0);
        return (WrapInPanel(label), label);
    }

    private Control WrapInPanel(Control content)
    {
        var panel = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        panel.AddThemeStyleboxOverride("panel", new StyleBoxFlat
        {
            BgColor = new Color(0.05f, 0.04f, 0.03f, 0.72f),
            CornerRadiusTopLeft = 6,
            CornerRadiusTopRight = 6,
            CornerRadiusBottomLeft = 6,
            CornerRadiusBottomRight = 6,
            ContentMarginLeft = 12,
            ContentMarginRight = 12,
            ContentMarginTop = 8,
            ContentMarginBottom = 8,
        });
        panel.AddChild(content);
        AddChild(panel);
        return panel;
    }

    /// <summary>One row per ant type: its shape and what it's for.</summary>
    private partial class Legend : Control
    {
        private const float Row = 30f;
        private const float Tile = 20f;

        private static readonly (AntType Type, string Text)[] Rows =
        {
            (AntType.Worker, "Worker: gathers, never fights"),
            (AntType.Generalist, "Generalist: does what the stance asks"),
            (AntType.Soldier, "Soldier: ranged fighter, hits flyers"),
            (AntType.Autonomous, "Autonomous: ranged, ignores the stance"),
            (AntType.Flyer, "Flyer: flies over terrain, raids"),
            (AntType.Breaker, "Breaker: breaks the nest"),
        };

        public Legend()
        {
            CustomMinimumSize = new Vector2(310, Row * Rows.Length + 22);
            MouseFilter = MouseFilterEnum.Ignore;
        }

        public override void _Draw()
        {
            Font font = GetThemeDefaultFont();
            DrawString(font, new Vector2(0, 14), "Ants (L hides this)", fontSize: 14, modulate: new Color(1, 1, 1, 0.75f));
            for (int i = 0; i < Rows.Length; i++)
            {
                float y = 22 + Row * i + Row / 2;
                AntShapes.Draw(this, Rows[i].Type, new Vector2(18, y), Vector2.Right, MapView.TeamColor(Team.Red), Tile, unit: 0.6f);
                DrawString(font, new Vector2(48, y + 5), Rows[i].Text, fontSize: 13);
            }
        }
    }
}
