using Core;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Hard drive: rings around the centre, each with a gap; an arrow at the top marks where the gap must stop.</summary>
public class SpinLockView : IMinigameView
{
    SpinLockGame game;
    MinigameArt art;
    Image[] rings;
    int lastMisses;
    float flash;

    public string Instruction => "Press Space (or click) when the gap of the bright ring is under the arrow.";

    public string Status => $"Locked {game.Current}/{game.Rings}";

    public void Build(RectTransform board, Minigame g, MinigameArt art, UiKit kit)
    {
        this.art = art;
        game = (SpinLockGame)g;
        rings = new Image[game.Rings];
        float step = (board.rect.height * 0.85f - 140f) / Mathf.Max(1, game.Rings - 1);
        for (int i = game.Rings - 1; i >= 0; i--) // outer rings first, so inner ones draw on top
        {
            rings[i] = Board.Sprite(board, art.ring, 140f + i * step);
            Board.Place(board, rings[i], 0.5f, 0.47f);
        }
        var marker = Board.Sprite(board, art.arrow, 48f, art.timeBar);
        ((RectTransform)marker.transform).localEulerAngles = new Vector3(0, 0, 180f);
        Board.Place(board, marker, 0.5f, 0.95f);
    }

    public void Refresh()
    {
        if (game.Misses != lastMisses) { lastMisses = game.Misses; flash = 0.3f; }
        flash -= Time.deltaTime;
        for (int i = 0; i < rings.Length; i++)
        {
            ((RectTransform)rings[i].transform).localEulerAngles = new Vector3(0, 0, -game.Angles[i]);
            rings[i].color = i < game.Current ? art.done
                : i == game.Current ? (flash > 0 ? art.wrong : Color.white)
                : new Color(1, 1, 1, 0.35f);
        }
    }
}
