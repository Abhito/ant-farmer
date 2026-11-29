using System;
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
/// Plays the evaluation matches headless and writes one CSV row per match.
/// Run several copies in parallel, each with its own share (pass "-- slice count outputDir").
/// </summary>
public partial class BatchRunner : Node
{

    // One match to play. Index is its position in the fixed list, so any match can be re-run on its own.
    private record Job(int Index, string Run, string Variant, string Opponent, int Seed, Team StrategistSide);

    private static readonly string[] Opponents = { "Baseline", "Rush", "Economy", "Turtle", "Raider" };
    private static readonly string[] AblationOpponents = { "Baseline", "Rush", "Economy" };
    private static readonly string[] AblationVariants = { "Learning off", "Autonomous" };

    public override void _Ready()
    {
        string[] args = OS.GetCmdlineUserArgs();
        int slice = 0, count = 1, jobsDone = 0;
        string path = "";
        try
        {
            slice = args.Length > 0 ? int.Parse(args[0]) : 0;
            count = args.Length > 1 ? int.Parse(args[1]) : 1;
            string outputDir = args.Length > 2 ? args[2] : ProjectSettings.GlobalizePath("res://results/raw");
            Directory.CreateDirectory(outputDir);
            path = Path.Combine(outputDir, $"slice_{slice}.csv");

            // Each match plays on one of the generated test maps, chosen by its seed.
            var maps = GeneratedMaps.GenerateTestMaps();
            List<Job> jobs = AllJobs().Where(j => j.Index % count == slice).ToList();
            jobsDone = jobs.Count;

            using var writer = new StreamWriter(path);
            writer.WriteLine(string.Join(",", Columns));
            foreach (Job job in jobs)
            {
                var (name, map) = maps[job.Seed % maps.Length];
                writer.WriteLine(Play(job, map, name));
                writer.Flush();
            }
        }
        catch (System.Exception e)
        {
            // Quit with an error rather than leave the process (and run_evaluation.py) waiting forever.
            GD.PrintErr($"Slice {slice}/{count} failed: {e}");
            GetTree().Quit(1);
            return;
        }

        GD.Print($"Slice {slice}/{count}: {jobsDone} matches written to {path}");
        GetTree().Quit();
    }

    // 700 main + 180 ablation + 30 sanity = 910 matches. Seeds 1001+ were never used for tuning.
    private static List<Job> AllJobs()
    {
        var jobs = new List<Job>();
        Team[] sides = { Team.Red, Team.Blue };

        foreach (string opponent in Opponents)
            for (int seed = 1001; seed <= 1070; seed++)
                foreach (Team side in sides)
                    jobs.Add(new Job(jobs.Count, "main", "Full", opponent, seed, side));

        foreach (string variant in AblationVariants)
            foreach (string opponent in AblationOpponents)
                for (int seed = 1001; seed <= 1015; seed++)
                    foreach (Team side in sides)
                        jobs.Add(new Job(jobs.Count, "ablation", variant, opponent, seed, side));

        for (int seed = 1001; seed <= 1015; seed++)
            foreach (Team side in sides)
                jobs.Add(new Job(jobs.Count, "sanity", "Full", "Commander", seed, side));

        return jobs;
    }

    private static readonly string[] Columns =
    {
        "index", "run", "variant", "opponent", "seed", "map", "strategist_side", "winner",
        "strategist_nest_hp", "opponent_nest_hp", "strategist_deliveries", "opponent_deliveries", "seconds", "end_reason",
        "strategist_kills", "opponent_kills", "strategist_role_switches", "opponent_role_switches",
        "pile_size", "regrow_seconds", "defend_leash",
    };

    private static string Play(Job job, MapData map, string mapName)
    {
        var sim = new Simulation(map, new MatchSettings { Seed = job.Seed });
        Team me = job.StrategistSide;
        Team them = me == Team.Red ? Team.Blue : Team.Red;
        sim.SetController(me, MakeStrategist(job.Variant));
        sim.SetController(them, MakeOpponent(job.Opponent));

        // Count switches to a different role (not pile changes), after the opening decision.
        var lastRole = sim.Ants.ToDictionary(a => a.Id, a => a.Order.Role);
        var switches = new Dictionary<Team, int> { [Team.Red] = 0, [Team.Blue] = 0 };
        sim.AntBuilt += (_, ant) => lastRole[ant.Id] = ant.Order.Role;
        sim.RoleChanged += (s, ant, reason) =>
        {
            if (lastRole.TryGetValue(ant.Id, out Role before) && ant.Order.Role != before && s.Tick > 1)
                switches[ant.Team]++;
            lastRole[ant.Id] = ant.Order.Role;
        };

        while (!sim.IsOver)
            sim.Step();

        string winner = sim.Winner == null ? "draw" : sim.Winner == me ? "strategist" : "opponent";
        string endReason = sim.EndReason == MatchEnd.NestDestroyed ? "nest" : "time";
        var c = CultureInfo.InvariantCulture;

        return string.Join(",",
            job.Index, job.Run, job.Variant, job.Opponent, job.Seed, mapName, me.ToString().ToLowerInvariant(), winner,
            sim.NestHp[me].ToString("0.#", c), sim.NestHp[them].ToString("0.#", c),
            sim.Deliveries[me], sim.Deliveries[them], sim.ElapsedSeconds.ToString("0.0", c), endReason,
            sim.Kills[me], sim.Kills[them], switches[me], switches[them],
            sim.PileSize, sim.RegrowSeconds.ToString("0.00", c), sim.DefendLeash.ToString("0.00", c));
    }

    private static ITeamController MakeStrategist(string variant) => variant switch
    {
        "Learning off" => new CommanderController { Learning = false },
        "Autonomous" => new CommanderController { Builder = new BuildUtility { UseAutonomous = true } },
        _ => new CommanderController(),
    };

    private static ITeamController MakeOpponent(string name) => Controllers.Create(name);
}
