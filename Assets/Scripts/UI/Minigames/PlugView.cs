using Core;
using UnityEngine;
using UnityEngine.UI;

/// <summary>USB stick: the port at the bottom, the plug sliding above it; a miss turns the plug upside down.</summary>
public class PlugView : IMinigameView
{
    PlugGame game;
    MinigameArt art;
    RectTransform board;
    Image plug, port;
    int lastMisses;
    float flash;

    public string Instruction => "Press Space (or click) when the plug is right over the port.";

    public string Status => $"Plugged {game.Plugged}/{game.Needed}";

    public void Build(RectTransform board, Minigame g, MinigameArt art, UiKit kit)
    {
        this.board = board;
        this.art = art;
        game = (PlugGame)g;
        port = Board.Sprite(board, art.port, 128f);
        plug = Board.Sprite(board, art.plug, 128f);
    }

    public void Refresh()
    {
        Board.Place(board, port, game.PortX, 0.25f);
        Board.Place(board, plug, game.PlugX, 0.62f);
        ((RectTransform)plug.transform).localEulerAngles = new Vector3(0, 0, game.Flipped ? 180f : 0f);
        if (game.Misses != lastMisses) { lastMisses = game.Misses; flash = 0.3f; }
        flash -= Time.deltaTime;
        plug.color = flash > 0 ? art.wrong : Color.white;
    }
}
