using System.Collections.Generic;

namespace AntFarmer.Sim;

/// <summary>All the rules for one match.</summary>
public class MatchSettings
{
    public int Seed = 1;

    public int TicksPerSecond = 10;

    // When time runs out: more nest HP wins, then more army value alive, then more food delivered.
    public float MatchSeconds = 600f;

    public float NestHp = 100f;

    // Damage an ant takes each time it hits the enemy nest.
    public float NestRecoil = 1f;

    public int StartFood = 10;

    // Ants each side starts with, by type.
    public Dictionary<AntType, int> StartAnts = new() { [AntType.Generalist] = 4 };

    // Fog of war. Each ant sees its type's Sight; the nest sees this far around itself.
    public float NestSight = 8f;

    // Enemies out of sight are forgotten after this long.
    public float MemorySeconds = 30f;

    // Explorers head for spots at least this far from where other explorers are heading.
    public float ExploreSpacing = 10f;

    // The colony remembers the largest enemy forces it has seen for this long (single ants fade sooner).
    public float ArmyMemorySeconds = 60f;

    // After this long without seeing the enemy nest, the colony wants to look again.
    public float RescoutSeconds = 60f;

    // At most this many ants re-scout the enemy nest at once.
    public int MaxRescouts = 2;

    // Our gatherers killed away from home within this long count as a raid on our economy.
    public float RaidMemorySeconds = 30f;

    // Switches for comparing parts of the AI. They apply to both sides.
    // Odds count only our ants that can hit the enemies present (only ranged ones against flyers).
    public bool FlyerAwareOdds = true;
    // Raid protection, off by default: in testing it made the AI more cautious (fewer attacks, fewer wins)
    // without fixing the Raider matchup. Kept so the batch runs can test it.
    // Ants can choose Protect (cover gatherers where they're being raided).
    public bool ProtectAction = false;
    // The commander's Soldier score rises when our gatherers are being raided.
    public bool RaidSoldierBoost = false;

    // Living ants plus ants waiting to be built.
    public int PopulationCap = 50;

    // Comeback: while a colony has fewer living ants than this, its nest makes a free Generalist every
    // ComebackSeconds.
    public int ComebackBelow = 3;
    public float ComebackSeconds = 20f;

    // See docs/ANTS.md for what each type is for.
    public AntStats Worker = new(Cost: 3, BuildSeconds: 2f, Hp: 2f, AntDamage: 0f, NestDamage: 0f,
        Speed: 1.2f, Range: 1.2f, Sight: 6f, CanGather: true);
    public AntStats Generalist = new(Cost: 4, BuildSeconds: 2.5f, Hp: 3f, AntDamage: 0.75f, NestDamage: 0.5f,
        Speed: 1f, Range: 1.2f, Sight: 6f, CanGather: true);
    public AntStats Soldier = new(Cost: 6, BuildSeconds: 3f, Hp: 5f, AntDamage: 1f, NestDamage: 0.5f,
        Speed: 0.9f, Range: 3f, Sight: 6f);
    public AntStats Autonomous = new(Cost: 7, BuildSeconds: 3f, Hp: 4f, AntDamage: 1f, NestDamage: 0.5f,
        Speed: 1.05f, Range: 2.5f, Sight: 6f, CanGather: true);
    public AntStats Flyer = new(Cost: 8, BuildSeconds: 4f, Hp: 3f, AntDamage: 0.75f, NestDamage: 1f,
        Speed: 1.1f, Range: 2.5f, Sight: 9f, Flies: true);
    public AntStats Breaker = new(Cost: 10, BuildSeconds: 5f, Hp: 7f, AntDamage: 0f, NestDamage: 3f,
        Speed: 0.6f, Range: 1.2f, Sight: 6f);

    public AntStats Stats(AntType type) => type switch
    {
        AntType.Generalist => Generalist,
        AntType.Soldier => Soldier,
        AntType.Autonomous => Autonomous,
        AntType.Flyer => Flyer,
        AntType.Breaker => Breaker,
        _ => Worker,
    };

    // Attacks that reach farther than melee count as ranged. Only ranged attacks can hit flyers.
    public bool IsRanged(AntType type) => Stats(type).Range > MeleeRange + 0.01f;

    // Cells per second on flat ground.
    public float AntSpeed = 5f;

    // Extra step cost per height level climbed. 1 means one level up takes twice as long.
    public float ClimbCost = 1f;

    public float CarrySpeedFactor = 0.7f;

    // The reach of a melee attack. Each type's own reach is its Range.
    public float MeleeRange = 1.2f;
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

    // How often each side's AI gives new orders, and how often each ant rethinks (spread across ticks).
    public float DecisionSeconds = 0.5f;

    // An ant keeps a new choice at least this long unless something much better comes up.
    public float AntHoldSeconds = 2f;

    public int MatchTicks => (int)(MatchSeconds * TicksPerSecond);

    public int DecisionTicks => System.Math.Max(1, (int)System.MathF.Round(DecisionSeconds * TicksPerSecond));
}
