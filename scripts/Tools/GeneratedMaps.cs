using System.Collections.Generic;
using System.Linq;
using AntFarmer.Gen;
using AntFarmer.Sim;

namespace AntFarmer.Tools;

/// <summary>
/// Makes generated maps the same way the game does: generate, run the validity check, and if the map
/// fails, try the next seed.
/// </summary>
public static class GeneratedMaps
{
    // A map that fails the validity check is thrown away and the next seed is tried, up to this many times.
    public const int MaxAttempts = 20;

    public const int TestMapsPerPreset = 10;

    private static readonly MapPreset[] TestPresets =
    {
        MapPreset.Open, MapPreset.Caves, MapPreset.Highlands, MapPreset.Contested,
    };

    // The test maps, generated with distinct accepted seeds for each preset.
    public static (string Name, MapData Map, MapPreset Preset, int Seed, IReadOnlyDictionary<string, double> Metrics)[] GenerateTestMaps()
    {
        var maps = new List<(string Name, MapData Map, MapPreset Preset, int Seed, IReadOnlyDictionary<string, double> Metrics)>();
        foreach (MapPreset preset in TestPresets)
        {
            int seed = 7;
            for (int i = 0; i < TestMapsPerPreset; i++)
            {
                var map = GenerateNamed(preset, seed);
                maps.Add(map);
                seed = map.Seed + 1;
            }
        }

        return maps.ToArray();
    }

    private static (string Name, MapData Map, MapPreset Preset, int Seed, IReadOnlyDictionary<string, double> Metrics) GenerateNamed(MapPreset preset, int seed)
    {
        (MapData map, int used) = Generate(preset, seed);
        if (map == null)
            throw new System.InvalidOperationException($"No valid {preset} map in {MaxAttempts} seeds from {seed}.");

        ValidityReport report = MapValidator.Check(MapGenerator.Generate(Params(preset), used));
        var metrics = MapMetrics.Measure(report).ToDictionary(m => m.Name, m => m.Value);
        return (Name(preset, used), map, preset, used, metrics);
    }

    public static GenParams Params(MapPreset preset) => preset switch
    {
        MapPreset.Caves => GenParams.Caves(),
        MapPreset.Highlands => GenParams.Highlands(),
        MapPreset.Contested => GenParams.Contested(),
        _ => GenParams.Open(),
    };

    /// <summary>
    /// The first valid map from this seed on. Rejected seeds are reported through onRejected.
    /// Returns a null map if none of MaxAttempts seeds is valid. Seed is the one actually used.
    /// </summary>
    public static (MapData Map, int Seed) Generate(MapPreset preset, int seed, bool repair = true,
        System.Action<int, IReadOnlyList<ValidityProblem>> onRejected = null)
    {
        for (int attempt = 0; attempt < MaxAttempts; attempt++, seed++)
        {
            string text = MapGenerator.Generate(Params(preset), seed, repair);
            ValidityReport report = MapValidator.Check(text);
            if (report.IsValid)
                return (report.Map, seed);

            onRejected?.Invoke(seed, report.Problems);
        }

        return (null, seed);
    }

    public static string Name(MapPreset preset, int seed) => $"{preset} {seed}";
}
