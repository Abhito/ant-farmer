using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using AntFarmer.Sim;
using AntFarmer.Sim.Ai;
using AntFarmer.Sim.Ai.Commander;
using Godot;

namespace AntFarmer.Tools;

/// <summary>
/// Plays a series of matches between the Commander and one opponent, the Commander keeping the stance weights
/// it learned from one match to the next (dynamic scripting learns across games, not just within one), and
/// writes the result and the weights after each match to a CSV, to plot the learning curve.
/// Options after "--": opponent=Turtle (default), matches=20, carry=off (each match starts fresh, for
/// comparison), out=path.csv (default res://results/learning_series_OPPONENT_carry.csv, or _fresh.csv with
/// carry=off). The Commander plays red and blue in turn, and the maps rotate through the test maps.
/// </summary>
public partial class LearningSeries : Node
{
    public override void _Ready()
    {
        try
        {
            Run();
        }
        catch (System.Exception e)
        {
            // Quit with an error rather than leave a headless run waiting forever.
            GD.PrintErr($"LearningSeries failed: {e}");
            GetTree().Quit(1);
            return;
        }
        GetTree().Quit();
    }

    private void Run()
    {
        var options = OS.GetCmdlineUserArgs()
            .Select(a => a.Split('=', 2))
            .ToDictionary(p => p[0], p => p.Length > 1 ? p[1] : "");
        string opponent = options.GetValueOrDefault("opponent", "Turtle");
        int matches = int.Parse(options.GetValueOrDefault("matches", "20"));
        bool carry = options.GetValueOrDefault("carry", "on") != "off";
        string path = options.TryGetValue("out", out string outPath)
            ? ProjectSettings.GlobalizePath(outPath)
            : ProjectSettings.GlobalizePath($"res://results/learning_series_{opponent.ToLowerInvariant()}_{(carry ? "carry" : "fresh")}.csv");
        string folder = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(folder))
            Directory.CreateDirectory(folder);

        var maps = GeneratedMaps.GenerateTestMaps();
        var weights = new StanceWeights();
        var stances = System.Enum.GetValues<Stance>();
        var c = CultureInfo.InvariantCulture;
        int wins = 0;

        using (var writer = new StreamWriter(path))
        {
            writer.WriteLine("match,map,commander_side,winner,commander_nest_hp,opponent_nest_hp,seconds," +
                             string.Join(",", stances.Select(s => "weight_" + s.ToString().ToLowerInvariant())));
            for (int i = 0; i < matches; i++)
            {
                var mapEntry = maps[i % maps.Length];
                string mapName = mapEntry.Name;
                MapData map = mapEntry.Map;
                Team me = i % 2 == 0 ? Team.Red : Team.Blue;
                Team them = Simulation.Opponent(me);
                if (!carry)
                    weights = new StanceWeights();

                var sim = new Simulation(map, new MatchSettings { Seed = 2001 + i });
                sim.SetController(me, new CommanderController { Weights = weights });
                sim.SetController(them, Controllers.Create(opponent));
                while (!sim.IsOver)
                    sim.Step();

                string winner = sim.Winner == null ? "draw" : sim.Winner == me ? "commander" : "opponent";
                if (sim.Winner == me)
                    wins++;
                writer.WriteLine(string.Join(",", i + 1, mapName, me.ToString().ToLowerInvariant(), winner,
                    sim.NestHp[me].ToString("0.#", c), sim.NestHp[them].ToString("0.#", c), sim.ElapsedSeconds.ToString("0.0", c),
                    string.Join(",", stances.Select(s => weights[s].ToString("0.0", c)))));
                GD.Print($"Match {i + 1}/{matches} on {mapName}: {winner}, weights {weights}");
            }
        }

        GD.Print($"Commander won {wins} of {matches} against {opponent} ({(carry ? "learning carried over" : "fresh each match")}). Written to {path}");
    }
}
