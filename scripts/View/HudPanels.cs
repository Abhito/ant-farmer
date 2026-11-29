using AntFarmer.Sim;
using Godot;

namespace AntFarmer.View;

/// <summary>
/// The legend of ant shapes, in the bottom right corner, switched on from the toolbar.
/// </summary>
public partial class Hud
{
    public bool ShowLegend { get; set; }

    private Control _legendPanel;

    private void BuildPanels() => _legendPanel = WrapInPanel(new Legend());

    private void UpdatePanels()
    {
        _legendPanel.Visible = ShowLegend;
        Vector2 view = GetViewport().GetVisibleRect().Size;
        _legendPanel.Position = view - _legendPanel.Size - new Vector2(10, BottomMargin + 10);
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
