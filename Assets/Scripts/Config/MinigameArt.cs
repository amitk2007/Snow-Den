using UnityEngine;

/// <summary>The pictures the van mini-games draw with (our own pixel art in <c>Assets/Art/Made/Minigames/</c>).</summary>
[CreateAssetMenu(menuName = "Snow-Den/Minigame Art", fileName = "MinigameArt")]
public class MinigameArt : ScriptableObject
{
    public Sprite white;
    [Header("Phone: arrows")]
    public Sprite arrow;
    public Sprite keyCap;
    [Header("Smart fridge: catch")]
    public Sprite basket;
    public Sprite snowball;
    public Sprite[] food;
    [Header("USB stick: plug")]
    public Sprite plug;
    public Sprite port;
    [Header("Tablet: find the X")]
    public Sprite xMark;
    public Sprite[] symbols;
    [Header("Game controller: flap")]
    public Sprite snowflake;
    public Color ice = new Color(0.75f, 0.92f, 1f);
    [Header("Snowman: lights (up, right, down, left)")]
    public Sprite light;
    public Color[] lightColours =
    {
        new Color(0.91f, 0.27f, 0.22f), new Color(0.99f, 0.75f, 0.33f),
        new Color(0.52f, 0.78f, 0.41f), new Color(0f, 0.6f, 0.86f),
    };
    [Header("Hard drive: spin lock")]
    public Sprite ring;
    [Header("Server blade: cables")]
    public Sprite cablePlug;
    public Sprite socket;
    public Color[] cableColours =
    {
        new Color(0.91f, 0.27f, 0.22f), new Color(0.99f, 0.75f, 0.33f), new Color(0.52f, 0.78f, 0.41f),
        new Color(0f, 0.6f, 0.86f), new Color(0.75f, 0.45f, 0.85f), new Color(1f, 1f, 1f),
    };
    [Header("Robot vacuum: maze")]
    public Sprite vacuum;
    public Sprite dust;
    public Color wall = new Color(0.32f, 0.38f, 0.49f);
    [Header("Colours")]
    public Color board = new Color(0.15f, 0.17f, 0.27f);
    public Color done = new Color(0.52f, 0.78f, 0.41f);
    public Color wrong = new Color(0.91f, 0.27f, 0.22f);
    public Color timeBar = new Color(0.46f, 0.89f, 1f);
}
