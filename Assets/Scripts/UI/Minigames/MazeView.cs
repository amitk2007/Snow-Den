using Core;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Robot vacuum: the maze as square cells in the middle of the board, dust specks, and the vacuum.</summary>
public class MazeView : IMinigameView
{
    MazeGame game;
    MinigameArt art;
    RectTransform board;
    RectTransform grid;
    Image[] dust;
    Image vacuum;
    bool[] shownWalls;
    float cell;

    public string Instruction => "Steer the vacuum (WASD or arrow keys) and suck up all the dust.";

    public string Status => $"Room {Mathf.Min(game.Run + 1, game.Runs)}/{game.Runs}    Dust left {game.DustLeft}";

    public void Build(RectTransform board, Minigame g, MinigameArt art, UiKit kit)
    {
        this.board = board;
        this.art = art;
        game = (MazeGame)g;
    }

    void Layout()
    {
        if (grid != null) Object.Destroy(grid.gameObject);
        var go = new GameObject("Maze", typeof(RectTransform));
        grid = (RectTransform)go.transform;
        grid.SetParent(board, false);
        var size = board.rect.size;
        cell = Mathf.Floor(Mathf.Min(size.x / game.Width, size.y * 0.95f / game.Height));
        grid.anchorMin = grid.anchorMax = new Vector2(0.5f, 0.5f);
        grid.sizeDelta = new Vector2(cell * game.Width, cell * game.Height);
        dust = new Image[game.Width * game.Height];
        for (int i = 0; i < dust.Length; i++)
        {
            if (game.Walls[i]) Place(Board.Sprite(grid, art.white, cell, art.wall), i);
            else if (game.Dust[i]) Place(dust[i] = Board.Sprite(grid, art.dust, cell * 0.8f), i);
        }
        vacuum = Board.Sprite(grid, art.vacuum, cell * 0.9f);
        shownWalls = game.Walls;
    }

    void Place(Graphic g, int index) => Place(g, index % game.Width, index / game.Width);

    void Place(Graphic g, int x, int y) =>
        ((RectTransform)g.transform).anchoredPosition = new Vector2((x + 0.5f) * cell, (game.Height - y - 0.5f) * cell);

    public void Refresh()
    {
        if (shownWalls != game.Walls) Layout();
        for (int i = 0; i < dust.Length; i++)
            if (dust[i] != null) dust[i].enabled = game.Dust[i];
        Place(vacuum, game.X, game.Y);
        vacuum.transform.localScale = new Vector3(game.Facing == 3 ? -1f : 1f, 1f, 1f);
    }
}
