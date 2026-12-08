using System.Collections.Generic;
using Core;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Game controller: the snowflake and the icicle columns (ice above and below each gap).</summary>
public class FlapView : IMinigameView
{
    FlapGame game;
    MinigameArt art;
    RectTransform board;
    Image flake;
    readonly List<Image> top = new List<Image>(), bottom = new List<Image>();

    public string Instruction => "Press Space (or click) to flap through the gaps. Don't touch the ice!";

    public string Status => game.Started ? $"Gaps {game.Passed}/{game.Needed}" : "Press Space to start";

    public void Build(RectTransform board, Minigame g, MinigameArt art, UiKit kit)
    {
        this.board = board;
        this.art = art;
        game = (FlapGame)g;
        for (int i = 0; i < game.Columns.Count; i++)
        {
            top.Add(Board.Sprite(board, art.white, 1f, art.ice));
            bottom.Add(Board.Sprite(board, art.white, 1f, art.ice));
        }
        var size = board.rect.size;
        flake = Board.Sprite(board, art.snowflake, game.FlakeRadius * 3.5f * size.y);
    }

    public void Refresh()
    {
        var size = board.rect.size;
        float w = game.ColumnHalfWidth * 2f * size.x;
        float half = game.GapSize * 0.5f;
        for (int i = 0; i < game.Columns.Count; i++)
        {
            var c = game.Columns[i];
            Column(top[i], c.X, c.GapY + half, 1f, w, size);
            Column(bottom[i], c.X, 0f, c.GapY - half, w, size);
        }
        Board.Place(board, flake, game.FlakeX, game.FlakeY);
    }

    void Column(Image img, float x, float from, float to, float width, Vector2 size)
    {
        var rt = (RectTransform)img.transform;
        rt.sizeDelta = new Vector2(width, Mathf.Max(0f, to - from) * size.y);
        Board.Place(board, img, x, (from + to) * 0.5f);
    }
}
