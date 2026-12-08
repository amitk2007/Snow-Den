using UnityEngine;

/// <summary>
/// Every game-rule number (prices live on the tool assets; timers, ranges and caps live here). One asset:
/// Assets/Data/Config/GameConfig.asset. Each field is listed in docs/BALANCE.md. Look values never go here.
/// </summary>
[CreateAssetMenu(menuName = "Snow-Den/Game Config", fileName = "GameConfig")]
public class GameConfig : ScriptableObject
{
    [Header("Player")]
    [Tooltip("Walking speed in tiles per second.")]
    [Min(0f)] public float playerWalkSpeed = 4f; // TUNE
    [Tooltip("Speed lost per depth of snow under the player's feet (0.1 = 10% per depth).")]
    [Range(0f, 0.25f)] public float snowSlowPerDepth = 0.12f; // TUNE
    [Tooltip("Speed on ice, tiles per second; the player slides in a straight line.")]
    [Min(0f)] public float iceSlideSpeed = 6f; // TUNE
    [Tooltip("Knockback speed from a snowball, tiles per second.")]
    [Min(0f)] public float snowballKnockback = 6f; // TUNE
    [Tooltip("Deepest snow a player can walk through without boots; deeper snow is a wall until dug down.")]
    [Min(0)] public int baseWadeDepth = 1; // TUNE
    [Tooltip("How far (in tiles) a deep-snow or ice wall stops a player walking down onto it, so their feet stay off its raised top. Match the snow's drawn lift (4 px = 0.25).")]
    [Range(0f, 0.5f)] public float wallTopGap = 0.25f; // TUNE
    [Tooltip("How far (in tiles) a walk is steered round a snow or ice wall it only grazes (a corner, or the wall above a one-tile corridor), instead of stopping dead.")]
    [Range(0f, 0.5f)] public float cornerNudge = 0.3f; // TUNE
    [Tooltip("How far (in degrees) from the aim a friend may stand and still be hit by a snowball.")]
    [Range(5f, 90f)] public float snowballAimAngle = 35f; // TUNE
    [Tooltip("Struggle presses needed to cut a bury short: seconds removed per press.")]
    [Min(0f)] public float strugglePerPress = 0.35f; // TUNE

    [Header("Snow")]
    public int maxDepth = 4; // TUNE
    [Tooltip("Thrown snow landing on a cleared tile adds at most this much.")]
    public int reSnowMax = 2; // TUNE
    [Tooltip("Hits an ice block takes to break (most 7). The flamethrower melts one at once.")]
    [Range(1, 7)] public int iceBlockHits = 6; // TUNE
    [Tooltip("How close (tiles) a player walks to a valuable to pick it up.")]
    [Min(0.1f)] public float lootPickupRange = 0.8f; // TUNE
    [Tooltip("How close (tiles) to the bank or shop spot E banks the pocket or opens the shop.")]
    [Min(0.5f)] public float bankRange = 1.5f; // TUNE
    [Tooltip("How close a player must be to a driving plow truck to climb in as the passenger (E), in tiles.")]
    [Min(0.5f)] public float boardRange = 1.5f; // TUNE
    [Tooltip("Cash paid once when a district reaches 100% cleared.")]
    public int clearBonusCash = 100; // TUNE

    [Header("Carrying and van")]
    public int handCapacity = 1; // TUNE
    public int sledCapacity = 4; // TUNE
    [Min(0f)] public float pickupRange = 1.5f; // TUNE
    [Min(0f)] public float vanRange = 3f; // TUNE
    [Min(0f)] public float gateRange = 2.5f; // TUNE
    [Tooltip("How close (tiles) to the weather machine E opens the ending choice.")]
    [Min(0.5f)] public float machineRange = 3f; // TUNE
    [Tooltip("How close (tiles) to a sprinkler E turns it on (with the sprinkler hack).")]
    [Min(0.5f)] public float sprinklerReach = 2.5f; // TUNE
    [Tooltip("How far (tiles) a passenger steps away from the plow truck when getting out.")]
    [Min(0.5f)] public float boardStepOut = 1f; // TUNE

    [Header("Tech")]
    [Min(0f)] public float saltMeltSeconds = 5f; // TUNE
    [Min(0f)] public float iceSeconds = 20f; // TUNE
    public int sprinklerRadius = 3; // TUNE
    [Min(0f)] public float heaterSeconds = 120f; // TUNE

    [Header("Van mini-games")]
    [Tooltip("How much easier every mini-game gets with the laptop (0.25 = a quarter shorter and slower).")]
    [Range(0f, 1f)] public float laptopEase = 0.25f; // TUNE
    [Tooltip("How much easier a device thawed with the flamethrower is.")]
    [Range(0f, 1f)] public float thawEase = 0.2f; // TUNE
    [Tooltip("How much easier each failed try on the same device makes the next one.")]
    [Range(0f, 1f)] public float failEase = 0.15f; // TUNE
    [Tooltip("The easiest a mini-game can get, as a share of its normal toughness.")]
    [Range(0.1f, 1f)] public float minEase = 0.4f; // TUNE
    public int botCount = 2; // TUNE
    [Tooltip("Where the plow bots start, in tiles from the van (each next bot one tile further right).")]
    public Vector2 botStart = new Vector2(1.5f, -1f); // TUNE
    [Min(0f)] public float botStepSeconds = 1.5f; // TUNE
    [Min(0f)] public float botSpeed = 2f; // TUNE
    [Min(0f)] public float boosterRange = 8f; // TUNE
    [Tooltip("Metal detector range in tiles.")]
    [Min(0f)] public float detectorRange = 3f; // TUNE
    [Tooltip("How long one snow drone flight lasts, seconds.")]
    [Min(1f)] public float droneSeconds = 20f; // TUNE
    [Tooltip("How fast the snow drone flies, tiles per second.")]
    [Min(0.5f)] public float droneSpeed = 3f; // TUNE
    [Tooltip("Seconds the snow drone takes to clear one layer of snow.")]
    [Min(0.05f)] public float droneStepSeconds = 0.6f; // TUNE
    [Tooltip("How far (tiles) from its owner the snow drone looks for snow.")]
    [Min(1f)] public float droneLeash = 4f; // TUNE

    [Header("Pranks")]
    [Min(0f)] public float snowballCooldown = 1f; // TUNE
    [Min(0f)] public float snowballRange = 8f; // TUNE
    [Min(0f)] public float burySeconds = 2f; // TUNE
    [Min(0f)] public float buryImmuneSeconds = 5f; // TUNE
    [Min(0f)] public float popupCooldown = 30f; // TUNE
    [Min(0f)] public float ringtoneCooldown = 30f; // TUNE
    [Min(0f)] public float ringtoneSeconds = 2f; // TUNE
    [Min(0f)] public float scrambleCooldown = 60f; // TUNE
    [Min(0f)] public float scrambleSeconds = 5f; // TUNE

    [Header("Network")]
    [Tooltip("Snow and state updates sent per second by the host.")]
    [Min(1f)] public float stateSendRate = 10f; // TUNE
    [Tooltip("Player positions sent per second.")]
    [Min(1f)] public float positionSendRate = 15f; // TUNE
    [Tooltip("Most tiles in one snow update; larger changes are split over several sends.")]
    public int snowBatchCap = 256; // TUNE
    [Tooltip("Seconds between the host's snow checksums; a client whose snow differs asks for the whole grid again.")]
    [Min(0.5f)] public float gridCheckSeconds = 3f; // TUNE
    [Tooltip("TCP port of the local (no Steam) transport.")]
    public int localPort = 7777;

    public Core.Rules ToRules()
    {
        return new Core.Rules
        {
            MaxDepth = maxDepth, HandCapacity = handCapacity, SledCapacity = sledCapacity, PickupRange = pickupRange,
            VanRange = vanRange, GateRange = gateRange, ReSnowMax = reSnowMax, SaltMeltSeconds = saltMeltSeconds,
            IceSeconds = iceSeconds, SprinklerRadius = sprinklerRadius, HeaterSeconds = heaterSeconds, BotCount = botCount,
            LaptopEase = laptopEase, ThawEase = thawEase, FailEase = failEase, MinEase = minEase,
            BotStepSeconds = botStepSeconds, BotSpeed = botSpeed, BoosterRange = boosterRange,
            DroneSeconds = droneSeconds, DroneSpeed = droneSpeed, DroneStepSeconds = droneStepSeconds, DroneLeash = droneLeash,
            ClearBonusCash = clearBonusCash, SnowballCooldown = snowballCooldown, SnowballRange = snowballRange,
            BurySeconds = burySeconds, BuryImmuneSeconds = buryImmuneSeconds, PopupCooldown = popupCooldown,
            RingtoneCooldown = ringtoneCooldown, RingtoneSeconds = ringtoneSeconds, ScrambleCooldown = scrambleCooldown,
            ScrambleSeconds = scrambleSeconds, MaxPlayerSpeed = Mathf.Max(playerWalkSpeed, iceSlideSpeed) * 3f,
            BaseWadeDepth = baseWadeDepth, IceBlockHits = iceBlockHits,
            LootPickupRange = lootPickupRange, BankRange = bankRange, BoardRange = boardRange,
            MachineRange = machineRange, SprinklerReach = sprinklerReach, BoardStepOut = boardStepOut,
            BotStartX = botStart.x, BotStartY = botStart.y,
        };
    }
}
