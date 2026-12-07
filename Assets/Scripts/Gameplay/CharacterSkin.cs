using UnityEngine;

/// <summary>
/// One player colour: 32 frames, 4 per row. Rows: walk down, left, right, up; then the same four while carrying.
/// </summary>
[CreateAssetMenu(menuName = "Snow-Den/Character Skin", fileName = "Skin")]
public class CharacterSkin : ScriptableObject
{
    public Color colour = Color.white;
    public Sprite[] frames = new Sprite[32];

    public Sprite Frame(int row, int column)
    {
        int i = row * 4 + column;
        return frames != null && i < frames.Length ? frames[i] : null;
    }
}
