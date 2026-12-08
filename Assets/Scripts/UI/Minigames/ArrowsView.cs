using Core;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Phone: the row of arrows on key caps; typed ones turn green, a wrong key flashes red.</summary>
public class ArrowsView : IMinigameView
{
    ArrowsGame game;
    MinigameArt art;
    RectTransform board;
    Image[] caps, arrows;
    int[] shown;
    int lastMistakes;
    float flash;

    public string Instruction => "Type the arrows in order (WASD or arrow keys). A wrong key starts the row again.";

    public string Status => $"Row {game.Row + 1}/{game.Rows}";

    public void Build(RectTransform board, Minigame g, MinigameArt art, UiKit kit)
    {
        this.board = board;
        this.art = art;
        game = (ArrowsGame)g;
    }

    void Layout()
    {
        if (caps != null) foreach (var c in caps) Object.Destroy(c.gameObject);
        int n = game.Sequence.Length;
        caps = new Image[n];
        arrows = new Image[n];
        float size = Mathf.Min(96f, board.rect.width * 0.9f / n);
        for (int i = 0; i < n; i++)
        {
            caps[i] = Board.Sprite(board, art.keyCap, size);
            arrows[i] = Board.Sprite((RectTransform)caps[i].transform, art.arrow, size * 0.7f);
            var ar = (RectTransform)arrows[i].transform;
            ar.anchorMin = ar.anchorMax = new Vector2(0.5f, 0.5f);
            ar.anchoredPosition = Vector2.zero;
            ar.localEulerAngles = new Vector3(0, 0, -90f * game.Sequence[i]);
            Board.Place(board, caps[i], (i + 0.5f) / n, 0.55f);
        }
        shown = game.Sequence;
    }

    public void Refresh()
    {
        if (shown != game.Sequence) Layout();
        if (game.Mistakes != lastMistakes) { lastMistakes = game.Mistakes; flash = 0.35f; }
        flash -= Time.deltaTime;
        for (int i = 0; i < caps.Length; i++)
        {
            bool typed = i < game.Position;
            caps[i].color = flash > 0 ? art.wrong : typed ? art.done : Color.white;
            arrows[i].color = typed ? new Color(1, 1, 1, 0.5f) : Color.white;
        }
    }
}
