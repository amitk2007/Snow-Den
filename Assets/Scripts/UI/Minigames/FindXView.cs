using Core;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Tablet: the grid of symbols with one X; a wrong click flashes red.</summary>
public class FindXView : IMinigameView
{
    FindXGame game;
    MinigameArt art;
    RectTransform board;
    Image[] cells;
    int[] shown;
    int lastMistakes;
    float flash;

    public string Instruction => "Click the X.";

    public string Status => $"Screen {game.Round + 1}/{game.Rounds}    Wrong {game.Mistakes}/{game.MaxMistakes}";

    public void Build(RectTransform board, Minigame g, MinigameArt art, UiKit kit)
    {
        this.board = board;
        this.art = art;
        game = (FindXGame)g;
    }

    void Layout()
    {
        if (cells != null) foreach (var c in cells) Object.Destroy(c.gameObject);
        int n = game.Grid;
        var size = board.rect.size;
        float px = Mathf.Min(size.x, size.y) / n * 0.7f;
        cells = new Image[game.Cells.Length];
        for (int i = 0; i < cells.Length; i++)
        {
            int id = game.Cells[i];
            cells[i] = Board.Sprite(board, id == 0 ? art.xMark : art.symbols[(id - 1) % art.symbols.Length], px);
            Board.Place(board, cells[i], (i % n + 0.5f) / n, (i / n + 0.5f) / n);
        }
        shown = game.Cells;
    }

    public void Refresh()
    {
        if (shown != game.Cells) Layout();
        if (game.Mistakes != lastMistakes) { lastMistakes = game.Mistakes; flash = 0.3f; }
        flash -= Time.deltaTime;
        var tint = flash > 0 ? art.wrong : Color.white;
        foreach (var c in cells) c.color = tint;
    }
}
