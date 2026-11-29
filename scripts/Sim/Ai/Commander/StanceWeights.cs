using System;
using System.Collections.Generic;
using System.Linq;

namespace AntFarmer.Sim.Ai.Commander;

/// <summary>
/// Learned weights for the stances, using dynamic scripting (Spronck et al., "Adaptive game AI with
/// dynamic scripting", Machine Learning 63, 2006). A stance is drawn with chance proportional to its
/// weight. After each round the stance that was used gains or loses weight by how well the round
/// went, and the other stances share the opposite change so the total stays about the same (a share that
/// would push a weight past its limits is clipped, not passed on).
/// </summary>
public class StanceWeights
{
    public float MinWeight { get; init; } = 10f;
    public float MaxWeight { get; init; } = 400f;

    // A round scoring exactly this neither gains nor loses weight.
    public float BreakEven { get; init; } = 0.5f;

    public float MaxReward { get; init; } = 60f;
    public float MaxPenalty { get; init; } = 60f;

    private readonly float[] _weights;

    public StanceWeights(float startWeight = 100f) =>
        _weights = Enumerable.Repeat(startWeight, Enum.GetValues<Stance>().Length).ToArray();

    public float this[Stance stance] => _weights[(int)stance];

    // Roulette-wheel pick among the allowed stances: each one's chance is its share of their total
    // weight, after scaling each weight by the situation (1 for no change).
    public Stance Pick(IReadOnlyList<Stance> allowed, Random rng, Func<Stance, float> situation = null)
    {
        float Scaled(Stance s) => _weights[(int)s] * (situation?.Invoke(s) ?? 1f);
        double roll = rng.NextDouble() * allowed.Sum(Scaled);
        foreach (Stance stance in allowed)
        {
            roll -= Scaled(stance);
            if (roll < 0)
                return stance;
        }
        return allowed[^1];
    }

    /// <summary>Fitness runs from 0 (bad round) to 1 (great round). Returns the weight change.</summary>
    public float Reward(Stance stance, float fitness)
    {
        float change = fitness < BreakEven
            ? -MaxPenalty * (BreakEven - fitness) / BreakEven
            : MaxReward * (fitness - BreakEven) / (1f - BreakEven);

        int index = (int)stance;
        float before = _weights[index];
        _weights[index] = Math.Clamp(before + change, MinWeight, MaxWeight);
        float applied = _weights[index] - before;

        // The other stances share the opposite change.
        float share = -applied / (_weights.Length - 1);
        for (int i = 0; i < _weights.Length; i++)
            if (i != index)
                _weights[i] = Math.Clamp(_weights[i] + share, MinWeight, MaxWeight);

        return applied;
    }

    public override string ToString() =>
        string.Join(", ", Enum.GetValues<Stance>().Select(s => $"{s} {_weights[(int)s]:0}"));
}
