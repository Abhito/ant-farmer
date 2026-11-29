using System.Collections.Generic;
using System.Linq;
using AntFarmer.Sim;
using AntFarmer.Sim.Ai.Commander;
using Godot;

namespace AntFarmer.View;

/// <summary>
/// The commander section of the colony page in the inspector, drawn as small bars and chips rather than
/// text: the stance and round, the chances at the last stance pick, the learned weights, how recent rounds
/// went, the build scores, and our army against the enemy's.
/// </summary>
public partial class Hud
{
    private const int MaxBars = 8;
    private const int MaxChips = 8;
    private static readonly Color Good = new(0.35f, 0.8f, 0.4f);
    private static readonly Color Bad = new(0.9f, 0.35f, 0.3f);
    private static readonly Color Neutral = new(0.6f, 0.6f, 0.6f);

    private sealed class BarRow
    {
        public HBoxContainer Row;
        public Label Name, Value;
        public ProgressBar Bar;
        public StyleBoxFlat Fill;
    }

    private VBoxContainer _commanderBox;
    private Label _cmdTitle;
    private PanelContainer _cmdBadge;
    private Label _cmdStance, _cmdRound, _cmdWhy;
    private Label _cmdChancesTitle, _cmdWeightsTitle, _cmdHistoryTitle, _cmdBuildTitle, _cmdArmyTitle;
    private readonly List<BarRow> _cmdChances = new(), _cmdWeights = new(), _cmdBuild = new();
    private HFlowContainer _cmdHistory;
    private readonly List<(PanelContainer Chip, Label Text, StyleBoxFlat Style)> _cmdChips = new();
    private ProgressBar _cmdArmy;
    private StyleBoxFlat _cmdArmyOurs, _cmdArmyTheirs;
    private Label _cmdArmyText, _cmdKnows;

    private void BuildCommanderSection(Container parent)
    {
        _commanderBox = new VBoxContainer();
        _commanderBox.AddThemeConstantOverride("separation", 3);
        parent.AddChild(_commanderBox);

        _commanderBox.AddChild(new HSeparator());
        _cmdTitle = MakeLabel(14, Colors.White, HorizontalAlignment.Left);
        _commanderBox.AddChild(_cmdTitle);

        // Stance badge, round and time left.
        var stanceRow = new HBoxContainer();
        stanceRow.AddThemeConstantOverride("separation", 8);
        (_cmdBadge, _cmdStance) = MakeBadge(Colors.White);
        _cmdRound = MakeSmall(Dim);
        _cmdRound.SizeFlagsVertical = Control.SizeFlags.ShrinkCenter;
        stanceRow.AddChild(_cmdBadge);
        stanceRow.AddChild(_cmdRound);
        _commanderBox.AddChild(stanceRow);
        _cmdWhy = MakeSmall(StatColor);
        _cmdWhy.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _cmdWhy.CustomMinimumSize = new Vector2(InspectorWidth - 40, 0);
        _commanderBox.AddChild(_cmdWhy);

        _cmdChancesTitle = AddSectionTitle("Picked from (chance at the last pick)");
        AddBars(_cmdChances);
        _cmdWeightsTitle = AddSectionTitle("Learned so far (stance weights, 100 at the start)");
        AddBars(_cmdWeights);

        _cmdHistoryTitle = AddSectionTitle("Recent rounds (newest last; hover for details)");
        _cmdHistory = new HFlowContainer();
        _cmdHistory.AddThemeConstantOverride("h_separation", 4);
        _cmdHistory.AddThemeConstantOverride("v_separation", 4);
        _commanderBox.AddChild(_cmdHistory);
        for (int i = 0; i < MaxChips; i++)
        {
            var chip = new PanelContainer { MouseFilter = Control.MouseFilterEnum.Stop };
            StyleBoxFlat style = Rounded(Neutral, 3);
            style.ContentMarginLeft = style.ContentMarginRight = 5;
            chip.AddThemeStyleboxOverride("panel", style);
            Label text = MakeSmall(Colors.White);
            text.AddThemeFontSizeOverride("font_size", 11);
            chip.AddChild(text);
            _cmdHistory.AddChild(chip);
            _cmdChips.Add((chip, text, style));
        }

        _cmdBuildTitle = AddSectionTitle("Next build");
        AddBars(_cmdBuild);

        _cmdArmyTitle = AddSectionTitle("Army (food's worth)");
        _cmdArmy = new ProgressBar
        {
            CustomMinimumSize = new Vector2(0, 14),
            ShowPercentage = false,
            MaxValue = 1,
            Step = 0,
            TooltipText = "Our army against the largest enemy army seen in the last minute (Workers don't count)",
        };
        _cmdArmyOurs = Rounded(Colors.White, 3);
        _cmdArmyTheirs = Rounded(Colors.White, 3);
        _cmdArmy.AddThemeStyleboxOverride("fill", _cmdArmyOurs);
        _cmdArmy.AddThemeStyleboxOverride("background", _cmdArmyTheirs);
        _commanderBox.AddChild(_cmdArmy);
        _cmdArmyText = MakeSmall(StatColor);
        _commanderBox.AddChild(_cmdArmyText);
        _cmdKnows = MakeSmall(Dim);
        _cmdKnows.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        _cmdKnows.CustomMinimumSize = new Vector2(InspectorWidth - 40, 0);
        _commanderBox.AddChild(_cmdKnows);

        // The ant list follows.
        _commanderBox.AddChild(new Control { CustomMinimumSize = new Vector2(0, 4) });
        _commanderBox.AddChild(new HSeparator());
        Label ants = MakeLabel(14, Colors.White, HorizontalAlignment.Left);
        ants.Text = "ANTS";
        _commanderBox.AddChild(ants);
    }

    private void UpdateCommanderSection(Team team)
    {
        Color color = MapView.TeamColor(team);
        _cmdTitle.Text = $"COMMANDER  ·  {ControllerName(team)}";
        var commander = _sim.Controller(team) as CommanderController;

        // Stance and round.
        Stance stance = _sim.Stance(team);
        _cmdStance.Text = stance.ToString().ToUpper();
        ((StyleBoxFlat)_cmdBadge.GetThemeStylebox("panel")).BgColor = color.Darkened(0.45f) with { A = 0.9f };
        _cmdBadge.TooltipText = $"{stance}: {StanceMeaning(stance)}";
        if (commander != null && commander.InEmergency)
            _cmdRound.Text = "emergency override";
        else if (commander != null && commander.AssaultPushing)
            _cmdRound.Text = $"round {commander.RoundNumber}  ·  until the push ends";
        else if (commander != null && commander.RoundNumber > 0)
        {
            float left = commander.RoundLength(stance) - (_sim.ElapsedSeconds - commander.RoundStart);
            _cmdRound.Text = $"round {commander.RoundNumber}  ·  up to {Mathf.Max(0f, left):0} s left";
        }
        else
            _cmdRound.Text = "";

        _cmdWhy.Text = commander == null ? Shorten(_sim.StanceReason(team))
            : commander.InEmergency ? "Enemies at our nest outmatch our fighters there, so everyone defends."
            : commander.LastPickChances.Count == 0 ? "Every match starts with a scouting round."
            : Capitalized(StanceMeaning(stance)) + ".";

        // The rest only exists for the learning commander.
        bool learning = commander != null;
        foreach (Control c in new Control[] { _cmdChancesTitle, _cmdWeightsTitle, _cmdHistoryTitle, _cmdHistory, _cmdBuildTitle })
            c.Visible = learning;
        if (!learning)
        {
            HideBars(_cmdChances);
            HideBars(_cmdWeights);
            HideBars(_cmdBuild);
        }
        else
        {
            // Chances at the last pick, most likely first.
            // Hidden while the emergency override is in charge: the stance wasn't drawn then.
            var chances = commander.InEmergency ? new List<(Stance Stance, float Chance)>()
                : commander.LastPickChances.OrderByDescending(c => c.Chance).ToList();
            _cmdChancesTitle.Visible = chances.Count > 0;
            for (int i = 0; i < MaxBars; i++)
            {
                if (i >= chances.Count) { _cmdChances[i].Row.Visible = false; continue; }
                (Stance s, float chance) = chances[i];
                SetBar(_cmdChances[i], s.ToString(), chance, $"{chance * 100:0}%", s == stance ? Doing : Neutral, s == stance);
            }

            // Learned weights, against the strongest; green above the starting 100, red below.
            var stances = System.Enum.GetValues<Stance>();
            float max = stances.Max(s => commander.Weights[s]);
            var ordered = stances.OrderByDescending(s => commander.Weights[s]).ToList();
            for (int i = 0; i < MaxBars; i++)
            {
                if (i >= ordered.Count) { _cmdWeights[i].Row.Visible = false; continue; }
                Stance s = ordered[i];
                float w = commander.Weights[s];
                Color fill = w > 105f ? Good : w < 95f ? Bad : Neutral;
                SetBar(_cmdWeights[i], s.ToString(), w / Mathf.Max(max, 1f), $"{w:0}", fill, s == stance);
            }

            // Recent rounds, coloured by how they went.
            var recent = commander.History.Skip(System.Math.Max(0, commander.History.Count - MaxChips)).ToList();
            _cmdHistoryTitle.Visible = recent.Count > 0;
            for (int i = 0; i < MaxChips; i++)
            {
                var (chip, text, style) = _cmdChips[i];
                chip.Visible = i < recent.Count;
                if (!chip.Visible)
                    continue;
                var round = recent[i];
                text.Text = round.Stance.ToString();
                style.BgColor = (!round.Judged ? Neutral : round.Fitness > 0.55f ? Good : round.Fitness < 0.45f ? Bad : Neutral).Darkened(0.25f);
                chip.TooltipText = $"Round {round.Number}: {round.Stance}, {Clock(round.Start)}–{Clock(round.End)}\n"
                                   + (round.Judged ? $"gain {round.Gain:+0;-0;0} food, fitness {round.Fitness:0.00} ({(round.Fitness >= 0.5f ? "good" : "bad")})" : "not scored")
                                   + (string.IsNullOrEmpty(round.Note) ? "" : $"\n{round.Note}");
            }

            // Build scores, best first.
            var scores = commander.Builder.LastScores.OrderByDescending(p => p.Value).ToList();
            _cmdBuildTitle.Visible = scores.Count > 0;
            _cmdBuildTitle.Text = _sim.LastBuild(team) is { } last
                ? $"NEXT BUILD  (LAST: {last.Type.ToString().ToUpper()} AT {Clock(last.Time)})"
                : "NEXT BUILD";
            float top = scores.Count > 0 ? Mathf.Max(scores[0].Value, 0.01f) : 1f;
            for (int i = 0; i < MaxBars; i++)
            {
                if (i >= scores.Count) { _cmdBuild[i].Row.Visible = false; continue; }
                var (type, score) = (scores[i].Key, scores[i].Value);
                SetBar(_cmdBuild[i], type.ToString(), Mathf.Max(0f, score) / top, $"{score:0.00}", i == 0 ? Doing : Neutral, i == 0);
            }
        }

        // Our army against theirs.
        Blackboard board = _sim.Blackboard(team);
        Team enemy = Simulation.Opponent(team);
        float ours = board.MyArmyValue, theirs = board.EnemyArmyRecent;
        _cmdArmy.Value = ours + theirs > 0f ? ours / (ours + theirs) : 0.5f;
        _cmdArmyOurs.BgColor = color;
        _cmdArmyTheirs.BgColor = MapView.TeamColor(enemy).Darkened(0.2f);
        _cmdArmyText.Text = $"ours {ours:0}   vs   {enemy.ToString().ToLower()} ~{theirs:0} (largest seen)";

        var knows = new List<string>
        {
            $"{_sim.Knowledge(team).Piles.Count} food piles known",
            board.EnemyNestKnown ? "enemy nest found" : "enemy nest not found",
        };
        if (board.PushBreakers > 0)
            knows.Add($"enemy push: {board.PushBreakers} Breakers, {board.PushCloseness * 100:0}% of the way to us");
        if (board.HomeDanger > 0f)
            knows.Add($"enemies near our nest ({board.HomeDangerValue:0} food's worth)");
        _cmdKnows.Text = string.Join("  ·  ", knows);
    }

    private Label AddSectionTitle(string text)
    {
        Label label = MakeSmall(Dim);
        label.Text = text.ToUpper();
        label.AddThemeFontSizeOverride("font_size", 11);
        var spacer = new Control { CustomMinimumSize = new Vector2(0, 4) };
        _commanderBox.AddChild(spacer);
        _commanderBox.AddChild(label);
        return label;
    }

    private void AddBars(List<BarRow> rows)
    {
        for (int i = 0; i < MaxBars; i++)
        {
            var row = new BarRow { Row = new HBoxContainer() };
            row.Row.AddThemeConstantOverride("separation", 6);
            row.Name = MakeSmall(StatColor);
            row.Name.CustomMinimumSize = new Vector2(82, 0);
            row.Bar = new ProgressBar
            {
                CustomMinimumSize = new Vector2(0, 9),
                SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
                SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
                ShowPercentage = false,
                MaxValue = 1,
                Step = 0,
            };
            row.Fill = Rounded(Neutral, 3);
            row.Bar.AddThemeStyleboxOverride("background", Rounded(new Color(1f, 1f, 1f, 0.08f), 3));
            row.Bar.AddThemeStyleboxOverride("fill", row.Fill);
            row.Value = MakeSmall(StatColor);
            row.Value.CustomMinimumSize = new Vector2(38, 0);
            row.Value.HorizontalAlignment = HorizontalAlignment.Right;
            row.Row.AddChild(row.Name);
            row.Row.AddChild(row.Bar);
            row.Row.AddChild(row.Value);
            row.Row.AddChild(new Control { CustomMinimumSize = new Vector2(8, 0) }); // clear of the scrollbar
            _commanderBox.AddChild(row.Row);
            rows.Add(row);
        }
    }

    private static void SetBar(BarRow row, string name, float fraction, string value, Color fill, bool highlight)
    {
        row.Row.Visible = true;
        row.Name.Text = name;
        row.Name.AddThemeColorOverride("font_color", highlight ? Doing : StatColor);
        row.Bar.Value = Mathf.Clamp(fraction, 0f, 1f);
        row.Fill.BgColor = fill;
        row.Value.Text = value;
        row.Value.AddThemeColorOverride("font_color", highlight ? Doing : StatColor);
    }

    private static void HideBars(List<BarRow> rows)
    {
        foreach (BarRow row in rows)
            row.Row.Visible = false;
    }

    private static Label MakeSmall(Color color)
    {
        Label label = MakeLabel(12, color, HorizontalAlignment.Left);
        label.AddThemeConstantOverride("outline_size", 0);
        return label;
    }

    private static string Capitalized(string text) => text.Length == 0 ? text : char.ToUpper(text[0]) + text[1..];

    private static string Clock(float seconds) => $"{(int)seconds / 60}:{(int)seconds % 60:00}";

    // A scripted controller's reason, without a leading "round N:".
    private static string Shorten(string reason)
    {
        int colon = reason.IndexOf(':');
        return colon > 0 && reason.StartsWith("round") ? reason[(colon + 1)..].Trim() : reason;
    }
}
