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
    private record Job(int Index, int MapIndex, string Run, string Variant, string Opponent, int Seed, Team StrategistSide);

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
            List<Job> jobs = AllJobs(maps.Length).Where(j => j.Index % count == slice).ToList();
            jobsDone = jobs.Count;

            using var writer = new StreamWriter(path);
            writer.WriteLine(string.Join(",", Columns));
            foreach (Job job in jobs)
            {
                var mapEntry = maps[job.MapIndex];
                writer.WriteLine(Play(job, mapEntry.Map, mapEntry.Name, mapEntry.Preset, mapEntry.Seed, mapEntry.Metrics));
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

    // 800 main + 480 paired ablation + 80 sanity = 1360 matches.
    private static List<Job> AllJobs(int mapCount)
    {
        var jobs = new List<Job>();
        Team[] sides = { Team.Red, Team.Blue };

        foreach (string opponent in Opponents)
            for (int seed = 1001; seed <= 1080; seed++)
                foreach (Team side in sides)
                    jobs.Add(new Job(jobs.Count, MapIndexFor(opponent, seed, mapCount), "main", "Full", opponent, seed, side));

        foreach (string variant in AblationVariants)
            foreach (string opponent in AblationOpponents)
                for (int seed = 1001; seed <= 1040; seed++)
                    foreach (Team side in sides)
                        jobs.Add(new Job(jobs.Count, MapIndexFor(opponent, seed, mapCount), "ablation", variant, opponent, seed, side));

        for (int mapIndex = 0; mapIndex < mapCount; mapIndex++)
            foreach (Team side in sides)
                jobs.Add(new Job(jobs.Count, mapIndex, "sanity", "Full", "Commander", 2001 + mapIndex, side));

        return jobs;
    }

    private static int MapIndexFor(string opponent, int seed, int mapCount)
    {
        int opponentIndex = Array.IndexOf(Opponents, opponent);
        int seedIndex = seed - 1001;
        int offset = opponentIndex * (mapCount / Opponents.Length);
        return (seedIndex + offset) % mapCount;
    }

    private static readonly string[] Columns =
    {
        "index", "run", "variant", "opponent", "seed", "map", "map_type", "map_seed",
        "map_nest_distance", "map_nest_path_cost", "map_hill_penalty", "map_food_access_red", "map_food_access_blue",
        "map_fairness_gap", "map_exposure_gap", "map_entrances_red", "map_entrances_blue", "map_narrow_cells",
        "map_rock_density", "map_hill_share", "map_connected_share", "strategist_side", "winner",
        "strategist_nest_hp", "opponent_nest_hp", "strategist_deliveries", "opponent_deliveries", "seconds", "end_reason",
        "strategist_kills", "opponent_kills", "strategist_role_switches", "opponent_role_switches",
        "pile_size", "regrow_seconds", "defend_leash",
        "strategist_built_worker", "strategist_built_generalist", "strategist_built_soldier", "strategist_built_autonomous",
        "strategist_built_flyer", "strategist_built_breaker", "strategist_built_bomber",
        "opponent_built_worker", "opponent_built_generalist", "opponent_built_soldier", "opponent_built_autonomous",
        "opponent_built_flyer", "opponent_built_breaker", "opponent_built_bomber",
        "strategist_avg_paid_build_seconds", "opponent_avg_paid_build_seconds",
        "commander_explore_seconds", "commander_expand_seconds", "commander_defend_seconds", "commander_amass_seconds",
        "commander_raid_seconds", "commander_assault_seconds", "commander_intercept_seconds",
        "strategist_nest_hits", "opponent_nest_hits", "strategist_breaker_nest_hits", "opponent_breaker_nest_hits",
        "strategist_breaker_nest_damage", "opponent_breaker_nest_damage",
        "strategist_first_breaker_hit_seconds", "opponent_first_breaker_hit_seconds",
    };

    private static string Play(Job job, MapData map, string mapName, MapPreset mapType, int mapSeed,
        IReadOnlyDictionary<string, double> mapMetrics)
    {
        var sim = new Simulation(map, new MatchSettings { Seed = job.Seed });
        Team me = job.StrategistSide;
        Team them = me == Team.Red ? Team.Blue : Team.Red;
        var commander = MakeStrategist(job.Variant);
        sim.SetController(me, commander);
        sim.SetController(them, MakeOpponent(job.Opponent));

        // Count switches to a different role (not pile changes), after the opening decision.
        var lastRole = sim.Ants.ToDictionary(a => a.Id, a => a.Order.Role);
        // Built counts include the starting ants and the free comeback Generalists.
        var built = new Dictionary<(Team Team, AntType Type), int>();
        // When each paid ant was queued, in queue order (the build queue is first in, first out).
        var queuedAt = new Dictionary<Team, Queue<float>> { [me] = new(), [them] = new() };
        var buildSeconds = new Dictionary<Team, float> { [me] = 0f, [them] = 0f };
        var completedPaidBuilds = new Dictionary<Team, int> { [me] = 0, [them] = 0 };
        foreach (Team team in Enum.GetValues<Team>())
            foreach (AntType type in Enum.GetValues<AntType>())
                built[(team, type)] = 0;
        foreach (Ant ant in sim.Ants)
            built[(ant.Team, ant.Type)]++;

        var stanceSeconds = Enum.GetValues<Stance>().ToDictionary(s => s, _ => 0f);
        Stance trackedStance = sim.Stance(me);
        float stanceSince = 0f;
        var nestHits = new Dictionary<Team, int> { [me] = 0, [them] = 0 };
        var breakerNestHits = new Dictionary<Team, int> { [me] = 0, [them] = 0 };
        var breakerNestDamage = new Dictionary<Team, float> { [me] = 0f, [them] = 0f };
        var firstBreakerHit = new Dictionary<Team, float> { [me] = float.NaN, [them] = float.NaN };
        var switches = new Dictionary<Team, int> { [Team.Red] = 0, [Team.Blue] = 0 };
        sim.AntBuilt += (s, ant) =>
        {
            built[(ant.Team, ant.Type)]++;
            lastRole[ant.Id] = ant.Order.Role;
            // A paid ant leaves the build queue as it spawns; a free comeback Generalist doesn't.
            Queue<float> times = queuedAt[ant.Team];
            if (s.BuildQueue(ant.Team).Count < times.Count)
            {
                buildSeconds[ant.Team] += s.ElapsedSeconds - times.Dequeue();
                completedPaidBuilds[ant.Team]++;
            }
        };
        sim.BuildQueued += (s, team, _, _) => queuedAt[team].Enqueue(s.ElapsedSeconds);
        sim.StanceChanged += (s, team, stance, _) =>
        {
            if (team != me)
                return;
            stanceSeconds[trackedStance] += s.ElapsedSeconds - stanceSince;
            trackedStance = stance;
            stanceSince = s.ElapsedSeconds;
        };
        sim.NestHit += (s, ant, damage) =>
        {
            nestHits[ant.Team]++;
            if (ant.Type != AntType.Breaker)
                return;
            breakerNestHits[ant.Team]++;
            breakerNestDamage[ant.Team] += damage;
            if (float.IsNaN(firstBreakerHit[ant.Team]))
                firstBreakerHit[ant.Team] = s.ElapsedSeconds;
        };
        sim.RoleChanged += (s, ant, reason) =>
        {
            if (lastRole.TryGetValue(ant.Id, out Role before) && ant.Order.Role != before && s.Tick > 1)
                switches[ant.Team]++;
            lastRole[ant.Id] = ant.Order.Role;
        };

        while (!sim.IsOver)
            sim.Step();

        stanceSeconds[trackedStance] += sim.ElapsedSeconds - stanceSince;

        string winner = sim.Winner == null ? "draw" : sim.Winner == me ? "strategist" : "opponent";
        string endReason = sim.EndReason == MatchEnd.NestDestroyed ? "nest" : "time";
        var c = CultureInfo.InvariantCulture;

        var cells = new List<string>
        {
            job.Index.ToString(), job.Run, job.Variant, job.Opponent, job.Seed.ToString(), mapName, mapType.ToString(), mapSeed.ToString(),
            Metric(mapMetrics, "nest_distance", c), Metric(mapMetrics, "nest_path_cost", c), Metric(mapMetrics, "hill_penalty", c),
            Metric(mapMetrics, "food_access_red", c), Metric(mapMetrics, "food_access_blue", c), Metric(mapMetrics, "fairness_gap", c),
            Metric(mapMetrics, "exposure_gap", c), Metric(mapMetrics, "entrances_red", c), Metric(mapMetrics, "entrances_blue", c),
            Metric(mapMetrics, "narrow_cells", c), Metric(mapMetrics, "rock_density", c), Metric(mapMetrics, "hill_share", c),
            Metric(mapMetrics, "connected_share", c), me.ToString().ToLowerInvariant(), winner,
            sim.NestHp[me].ToString("0.#", c), sim.NestHp[them].ToString("0.#", c),
            sim.Deliveries[me].ToString(), sim.Deliveries[them].ToString(), sim.ElapsedSeconds.ToString("0.0", c), endReason,
            sim.Kills[me].ToString(), sim.Kills[them].ToString(), switches[me].ToString(), switches[them].ToString(),
            sim.PileSize.ToString(), sim.RegrowSeconds.ToString("0.00", c), sim.DefendLeash.ToString("0.00", c),
        };
        foreach (AntType type in Enum.GetValues<AntType>())
            cells.Add(built[(me, type)].ToString());
        foreach (AntType type in Enum.GetValues<AntType>())
            cells.Add(built[(them, type)].ToString());
        cells.Add(completedPaidBuilds[me] == 0 ? "" : (buildSeconds[me] / completedPaidBuilds[me]).ToString("0.0", c));
        cells.Add(completedPaidBuilds[them] == 0 ? "" : (buildSeconds[them] / completedPaidBuilds[them]).ToString("0.0", c));
        foreach (Stance stance in Enum.GetValues<Stance>())
            cells.Add(stanceSeconds[stance].ToString("0.0", c));
        cells.Add(nestHits[me].ToString());
        cells.Add(nestHits[them].ToString());
        cells.Add(breakerNestHits[me].ToString());
        cells.Add(breakerNestHits[them].ToString());
        cells.Add(breakerNestDamage[me].ToString("0.#", c));
        cells.Add(breakerNestDamage[them].ToString("0.#", c));
        cells.Add(float.IsNaN(firstBreakerHit[me]) ? "" : firstBreakerHit[me].ToString("0.0", c));
        cells.Add(float.IsNaN(firstBreakerHit[them]) ? "" : firstBreakerHit[them].ToString("0.0", c));
        return string.Join(",", cells);
    }

    private static string Metric(IReadOnlyDictionary<string, double> metrics, string name, CultureInfo culture) =>
        double.IsFinite(metrics[name]) ? metrics[name].ToString("0.####", culture) : "";

    private static ITeamController MakeStrategist(string variant) => variant switch
    {
        "Learning off" => new CommanderController { Learning = false },
        "Autonomous" => new CommanderController { Builder = new BuildUtility { UseAutonomous = true } },
        _ => new CommanderController(),
    };

    private static ITeamController MakeOpponent(string name) => Controllers.Create(name);
}
