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

    // The strike group gathers between the nests, this far outside the enemy's guard area (a Soldier's
    // sight plus one), and no farther from home than RallyShare of the way to the enemy nest. The lookout
    // stands farther out, at up to WatchShare of the way, so it sees pushes early.
    public float StagingGap = 8f;
    public float RallyShare = 0.4f;
    public float WatchShare = 0.5f;

    // Enemy breakers seen outside their own guard area within this long count as a push toward us.
    public float PushMemorySeconds = 10f;

    // Home danger counts enemy fighters and breakers seen within HomeDangerSeconds, inside our guard area
    // or up to HomeDangerGap cells outside it (on their way in).
    public float HomeDangerSeconds = 10f;
    public float HomeDangerGap = 8f;

    // Ants within StopPushReach cells of an enemy push are keener to go and stop it: up to
    // 1 + StopPushNearBoost times their usual score when right next to it, fading to no change at the reach.
    public float StopPushReach = 15f;
    public float StopPushNearBoost = 1.5f;

    // Ants stopping a push gather StopPushMeetAhead cells in front of the enemy breakers (toward our nest)
    // and wait there, only fighting what comes into range, until their group is worth StopPushReadyShare of
    // the push, everyone on the job has arrived, or the breakers reach our guard area.
    public float StopPushMeetAhead = 6f;
    public float StopPushReadyShare = 1f;
    public float StopPushGroupRadius = 4f;

    // Ants waiting within this many cells of the rally point count as the strike group. A Breaker only sets
    // off for the enemy nest from there, so it never goes alone straight from home.
    public float StrikeGroupRadius = 4f;

    // Escorts fight enemies within this distance of the breakers they escort.
    public float EscortRadius = 6f;

    // When choosing a target, a Breaker counts as this many cells closer than it is (it's the real threat),
    // and for a flyer, an enemy that can shoot back counts as this many cells farther.
    public float BreakerPriority = 4f;
    public float ShootsBackPenalty = 4f;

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

    // The AI's fixed counts (Workers wanted, Breakers wanted, how many enemy Flyers count as a lot, ...) were
    // tuned for colonies of up to this many ants. A bigger colony multiplies them all by its size over this
    // (Blackboard.ColonyScale), so the AI still makes sense with a much higher PopulationCap.
    public float ColonyScaleReference = 50f;

    // Comeback: while a colony has fewer living ants than this, its nest makes a free Generalist every
    // ComebackSeconds.
    public int ComebackBelow = 3;
    public float ComebackSeconds = 20f;

    // See docs/ANTS.md for what each type is for. Speed is a multiple of AntSpeed (5 cells/s), so a Worker
    // at 1.4 moves 7 cells/s.
    public AntStats Worker = new(Cost: 1, BuildSeconds: 1f, Hp: 2f, AntDamage: 0f, NestDamage: 0f,
        Speed: 1.4f, Range: 1.2f, Sight: 5f, CanGather: true, CarrySpeed: 0.8f, Carry: 2);
    public AntStats Generalist = new(Cost: 3, BuildSeconds: 2f, Hp: 4f, AntDamage: 0.75f, NestDamage: 0.5f,
        Speed: 1f, Range: 1.2f, Sight: 7f, CanGather: true, CarrySpeed: 0.7f);
    public AntStats Soldier = new(Cost: 6, BuildSeconds: 2f, Hp: 6f, AntDamage: 1.5f, NestDamage: 1f,
        Speed: 1f, Range: 2.5f, Sight: 7f);
    // The same body as a Generalist; only its AI differs (it ignores the stance).
    public AntStats Autonomous = new(Cost: 3, BuildSeconds: 2f, Hp: 4f, AntDamage: 0.75f, NestDamage: 0.5f,
        Speed: 1f, Range: 1.2f, Sight: 7f, CanGather: true, CarrySpeed: 0.7f);
    public AntStats Flyer = new(Cost: 7, BuildSeconds: 3f, Hp: 3f, AntDamage: 0.75f, NestDamage: 0.5f,
        Speed: 1.2f, Range: 3f, Sight: 10f, Flies: true);
    public AntStats Breaker = new(Cost: 10, BuildSeconds: 5f, Hp: 12f, AntDamage: 0f, NestDamage: 3f,
        Speed: 0.6f, Range: 1.2f, Sight: 8f);
    public AntStats Bomber = new(Cost: 3, BuildSeconds: 1.5f, Hp: 2f, AntDamage: 2f, NestDamage: 1f,
        Speed: 1.4f, Range: 1.2f, Sight: 6f, Explodes: true);

    // A Bomber's blast hits every enemy ground ant within this many cells of its target. When choosing a
    // target, a Bomber counts it as BlastPriority cells closer per food of enemies the blast would catch, and
    // it only attacks where that's at least its own cost.
    public float BlastRadius = 2.5f;
    public float BlastPriority = 0.5f;

    public AntStats Stats(AntType type) => type switch
    {
        AntType.Generalist => Generalist,
        AntType.Soldier => Soldier,
        AntType.Autonomous => Autonomous,
        AntType.Flyer => Flyer,
        AntType.Breaker => Breaker,
        AntType.Bomber => Bomber,
        _ => Worker,
    };

    // Attacks that reach farther than melee count as ranged. Only ranged attacks can hit flyers.
    public bool IsRanged(AntType type) => Stats(type).Range > MeleeRange + 0.01f;

    // Cells per second on flat ground.
    public float AntSpeed = 5f;

    // Extra step cost per height level climbed. 1 means one level up takes twice as long.
    public float ClimbCost = 1f;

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
