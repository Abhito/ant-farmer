using System.Linq;
using AntFarmer.Sim;
using AntFarmer.Sim.Ai.Commander;
using Godot;

namespace AntFarmer.View;

/// <summary>
/// The HUD's explanation panels on the right: what each commander is doing and why, and the legend of ant
/// shapes. Both are switched on from the toolbar.
/// </summary>
public partial class Hud
{
    public const float PanelWidth = 430f;

    public bool ShowCommanders { get; set; }
    public bool ShowLegend { get; set; }

    private Label _redCommander;
    private Label _blueCommander;
    private Control _redCommanderPanel;
    private Control _blueCommanderPanel;
    private Control _legendPanel;

    private void BuildPanels()
    {
        (_redCommanderPanel, _redCommander) = MakePanel(HorizontalAlignment.Left);
        (_blueCommanderPanel, _blueCommander) = MakePanel(HorizontalAlignment.Left);
        _legendPanel = WrapInPanel(new Legend());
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

        _legendPanel.Visible = ShowLegend;

        // Stacked against the right edge (the inspector uses the left), as their text grows and shrinks.
        Vector2 view = GetViewport().GetVisibleRect().Size;
        _redCommanderPanel.Position = new Vector2(view.X - _redCommanderPanel.Size.X - 10, BarHeight + 8);
        _blueCommanderPanel.Position = new Vector2(view.X - _blueCommanderPanel.Size.X - 10,
            _redCommanderPanel.Position.Y + _redCommanderPanel.Size.Y + 8);
        _legendPanel.Position = view - _legendPanel.Size - new Vector2(10, BottomMargin + 10);
    }

    private string CommanderText(Team team) => $"{team.ToString().ToUpper()}  ·  {CommanderDetails(team)}";

    // The stance and why, the last build and why, the learned weights, and what the colony knows.
    private string CommanderDetails(Team team)
    {
        if (!_sim.UsesAntAi(team))
            return "no stance yet";

        string text = $"stance {_sim.Stance(team).ToString().ToUpper()}\n" +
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
            (AntType.Autonomous, "Autonomous: a Generalist that ignores the stance"),
            (AntType.Flyer, "Flyer: flies over terrain, raids"),
            (AntType.Breaker, "Breaker: breaks the nest"),
            (AntType.Bomber, "Bomber: explodes on clumps of enemies"),
        };

        public Legend()
        {
            CustomMinimumSize = new Vector2(310, Row * Rows.Length + 22);
            MouseFilter = MouseFilterEnum.Ignore;
        }

        public override void _Draw()
        {
            Font font = GetThemeDefaultFont();
            DrawString(font, new Vector2(0, 14), "Ants", fontSize: 14, modulate: new Color(1, 1, 1, 0.75f));
            for (int i = 0; i < Rows.Length; i++)
            {
                float y = 22 + Row * i + Row / 2;
                AntShapes.Draw(this, Rows[i].Type, new Vector2(18, y), Vector2.Right, MapView.TeamColor(Team.Red), Tile, unit: 0.6f, maxSize: AntShapes.IconMaxSize);
                DrawString(font, new Vector2(48, y + 5), Rows[i].Text, fontSize: 13);
            }
        }
    }
}
