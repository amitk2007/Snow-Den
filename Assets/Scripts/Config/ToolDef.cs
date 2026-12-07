using Core;
using UnityEngine;

/// <summary>One tool: its rule values, shop text and art. A new tool is a new asset, not a code change.</summary>
[CreateAssetMenu(menuName = "Snow-Den/Tool", fileName = "Tool")]
public class ToolDef : ScriptableObject
{
    public string displayName = "Tool";
    [TextArea] public string description = "";
    public int tier;
    public int price; // TUNE
    public Currency currency;
    public ToolBehaviour behaviour;
    public ToolShape shape;
    [Min(1)] public int reach = 1; // TUNE
    [Min(0)] public int depthPerHit = 1; // TUNE
    [Min(0f)] public float cooldown = 0.5f; // TUNE
    public bool movesSnow;
    public int throwDistance; // TUNE
    public bool twoHanded;
    public bool startOwned;
    [Tooltip("Crackers only: how many devices crack at once.")]
    public int crackSlots; // TUNE
    [Tooltip("Crackers only: seconds per device.")]
    public float crackSeconds; // TUNE
    [Tooltip("Moving speed while this tool is held (plow truck drives faster).")]
    public float moveSpeedFactor = 1f; // TUNE
    [Tooltip("Boots only: deepest snow the crew can walk through while owned.")]
    [Min(0)] public int wadeDepth; // TUNE
    [Tooltip("Hold the use button to keep using (blower, plow, flamethrower).")]
    public bool hold;

    [Header("Art and sound")]
    public Sprite icon;
    public Sprite inHand;
    public AudioClip useSound;

    public ToolSpec ToSpec(int id)
    {
        return new ToolSpec
        {
            Id = id, Name = displayName, Tier = tier, Price = price, Currency = currency, Behaviour = behaviour,
            Shape = shape, Reach = reach, DepthPerHit = depthPerHit, Cooldown = cooldown, MovesSnow = movesSnow,
            ThrowDistance = throwDistance, TwoHanded = twoHanded, StartOwned = startOwned, CrackSlots = crackSlots,
            CrackSeconds = crackSeconds, MoveSpeedFactor = moveSpeedFactor, WadeDepth = wadeDepth,
        };
    }
}
