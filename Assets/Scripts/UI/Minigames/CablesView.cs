using Core;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Server blade: coloured plugs on the left, sockets on the right; a wired pair is joined by a cable line,
/// the picked-up plug is bigger, a wrong socket flashes red.</summary>
public class CablesView : IMinigameView
{
    CablesGame game;
    MinigameArt art;
    RectTransform board;
    Image[] plugs, sockets, wires;
    int[] shownPlugs;
    int lastMistakes;
    float flash;

    public string Instruction => "Click a plug, then the socket of the same colour.";

    public string Status => $"Board {Mathf.Min(game.BoardIndex + 1, game.Boards)}/{game.Boards}    Wrong {game.Mistakes}/{game.MaxMistakes}";

    public void Build(RectTransform board, Minigame g, MinigameArt art, UiKit kit)
    {
        this.board = board;
        this.art = art;
        game = (CablesGame)g;
        int n = game.Count;
        wires = new Image[n];
        plugs = new Image[n];
        sockets = new Image[n];
        for (int i = 0; i < n; i++) wires[i] = Board.Sprite(board, art.white, 1f);
        for (int i = 0; i < n; i++)
        {
            plugs[i] = Board.Sprite(board, art.cablePlug, 96f);
            Board.Place(board, plugs[i], CablesGame.LeftX, CablesGame.RowY(i, n));
            sockets[i] = Board.Sprite(board, art.socket, 96f);
            Board.Place(board, sockets[i], CablesGame.RightX, CablesGame.RowY(i, n));
        }
    }

    Color Colour(int id) => art.cableColours[id % art.cableColours.Length];

    public void Refresh()
    {
        if (shownPlugs != game.Plugs)
        {
            shownPlugs = game.Plugs;
            for (int i = 0; i < game.Count; i++)
            {
                plugs[i].color = Colour(game.Plugs[i]);
                sockets[i].color = Colour(game.Sockets[i]);
            }
        }
        if (game.Mistakes != lastMistakes) { lastMistakes = game.Mistakes; flash = 0.3f; }
        flash -= Time.deltaTime;

        var size = board.rect.size;
        for (int i = 0; i < game.Count; i++)
        {
            plugs[i].transform.localScale = Vector3.one * (game.Selected == i ? 1.25f : 1f);
            var wire = wires[i];
            wire.enabled = game.Connected[i];
            if (!wire.enabled) continue;
            int socket = System.Array.IndexOf(game.Sockets, game.Plugs[i]);
            var a = new Vector2(CablesGame.LeftX * size.x, CablesGame.RowY(i, game.Count) * size.y);
            var b = new Vector2(CablesGame.RightX * size.x, CablesGame.RowY(socket, game.Count) * size.y);
            var rt = (RectTransform)wire.transform;
            rt.sizeDelta = new Vector2((b - a).magnitude, 10f);
            rt.anchoredPosition = (a + b) * 0.5f;
            rt.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(b.y - a.y, b.x - a.x) * Mathf.Rad2Deg);
            wire.color = Colour(game.Plugs[i]);
        }
        foreach (var s in sockets) s.transform.localScale = Vector3.one * (flash > 0 ? 0.85f : 1f);
    }
}
