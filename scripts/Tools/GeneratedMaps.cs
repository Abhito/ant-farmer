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

    // The generated maps the AI is evaluated on: one open map, one with caves and chokepoints, and one with
    // the food in the contested middle.
    public static readonly (MapPreset Preset, int Seed)[] TestMaps =
    {
        (MapPreset.Open, 7),
        (MapPreset.Caves, 7),
        (MapPreset.Contested, 7),
    };

    // The test maps, generated, with their names (by the seed actually used if one had to be skipped).
    public static (string Name, MapData Map)[] GenerateTestMaps() => TestMaps
        .Select(m => GenerateNamed(m.Preset, m.Seed))
        .ToArray();

    private static (string Name, MapData Map) GenerateNamed(MapPreset preset, int seed)
    {
        (MapData map, int used) = Generate(preset, seed);
        if (map == null)
            throw new System.InvalidOperationException($"No valid {preset} map in {MaxAttempts} seeds from {seed}.");
        return (Name(preset, used), map);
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
