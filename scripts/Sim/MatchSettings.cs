namespace AntFarmer.Sim;

/// <summary>All the rules for one match.</summary>
public class MatchSettings
{
    public int Seed = 1;

    public int TicksPerSecond = 10;

    // When time runs out: more nest HP wins, then more army value alive, then more food delivered.
    public float MatchSeconds = 300f;

    public float NestHp = 100f;

    // Damage an ant takes each time it hits the enemy nest.
    public float NestRecoil = 1f;

    public int StartFood = 10;
    public int StartWorkers = 3;
    public int StartSoldiers = 1;
    public int StartBreakers = 0;

    // Living ants plus ants waiting to be built.
    public int PopulationCap = 20;

    // See docs/ANTS.md for what each type is for.
    public AntStats Worker = new(Cost: 3, BuildSeconds: 2f, Hp: 2f, AntDamage: 0f, NestDamage: 0f, Speed: 1f);
    public AntStats Soldier = new(Cost: 5, BuildSeconds: 3f, Hp: 4f, AntDamage: 1f, NestDamage: 0.5f, Speed: 0.9f);
    public AntStats Breaker = new(Cost: 8, BuildSeconds: 5f, Hp: 5f, AntDamage: 0f, NestDamage: 3f, Speed: 0.7f);

    public AntStats Stats(AntType type) => type switch
    {
        AntType.Soldier => Soldier,
        AntType.Breaker => Breaker,
        _ => Worker,
    };

    // Cells per second on flat ground.
    public float AntSpeed = 5f;

    // Extra step cost per height level climbed. 1 means one level up takes twice as long.
    public float ClimbCost = 1f;

    public float CarrySpeedFactor = 0.7f;

    // Range for hitting ants and the nest.
    public float BiteRange = 1.2f;
    public float BiteCooldownSeconds = 1f;

    // Each bite cooldown is this many seconds longer or shorter, at random.
    public float BiteCooldownJitter = 0.15f;

    // Each match rolls one pile size and one regrow time from the seed, used for every pile.
    public int MinPileSize = 3;
    public int MaxPileSize = 6;
    public float MinRegrowSeconds = 10f;
    public float MaxRegrowSeconds = 20f;

    // The pile closest to a nest takes this much longer to regrow; the farthest takes the base time.
    public float NearNestRegrowFactor = 1.5f;

    // Guarding soldiers attack enemies inside this distance from their nest, and never leave it.
    // Each match rolls one value from this range, the same for both sides.
    public float MinDefendLeash = 12f;
    public float MaxDefendLeash = 16f;

    // How often each side's AI gives new orders.
    public float DecisionSeconds = 0.5f;

    public int MatchTicks => (int)(MatchSeconds * TicksPerSecond);

    public int DecisionTicks => System.Math.Max(1, (int)System.MathF.Round(DecisionSeconds * TicksPerSecond));
}
