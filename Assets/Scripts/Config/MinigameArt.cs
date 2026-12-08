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
    [Header("Colours")]
    public Color board = new Color(0.15f, 0.17f, 0.27f);
    public Color done = new Color(0.52f, 0.78f, 0.41f);
    public Color wrong = new Color(0.91f, 0.27f, 0.22f);
    public Color timeBar = new Color(0.46f, 0.89f, 1f);
}
