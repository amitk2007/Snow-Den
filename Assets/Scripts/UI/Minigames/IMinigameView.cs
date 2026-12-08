using Core;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Draws one kind of mini-game on the window's board from the game's state.</summary>
public interface IMinigameView
{
    /// <summary>One short line telling the player what to do.</summary>
    string Instruction { get; }
    /// <summary>A short count under the board ("Row 2/3").</summary>
    string Status { get; }
    void Build(RectTransform board, Minigame game, MinigameArt art, UiKit kit);
    void Refresh();
}

/// <summary>Small helpers to place pictures on the board in board units (0..1, bottom-left origin).</summary>
public static class Board
{
    public static Image Sprite(RectTransform board, Sprite sprite, float size, Color? colour = null)
    {
        var go = new GameObject(sprite != null ? sprite.name : "Box", typeof(RectTransform), typeof(Image));
        var rt = (RectTransform)go.transform;
        rt.SetParent(board, false);
        rt.anchorMin = rt.anchorMax = Vector2.zero;
        rt.sizeDelta = new Vector2(size, size);
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.color = colour ?? Color.white;
        img.raycastTarget = false;
        return img;
    }

    public static void Place(RectTransform board, Graphic g, float x, float y)
    {
        var size = board.rect.size;
        ((RectTransform)g.transform).anchoredPosition = new Vector2(x * size.x, y * size.y);
    }
}
