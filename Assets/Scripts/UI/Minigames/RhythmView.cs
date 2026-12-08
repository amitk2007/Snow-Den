using Core;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Smart watch: four lanes (left, down, up, right) with key caps on the line; coloured arrows fall to them.</summary>
public class RhythmView : IMinigameView
{
    const float LineY = 0.14f;
    static readonly int[] LaneOrder = { 3, 2, 0, 1 }; // on screen, left to right

    RhythmGame game;
    MinigameArt art;
    RectTransform board;
    Image[] targets;
    Image[] notes;
    float[] laneX;
    int lastPresses;
    float flash;

    public string Instruction => "Press the arrow (WASD or arrow keys) as each one reaches its key.";

    public string Status => $"Hits {game.Hits}    Misses {game.Misses}/{game.MaxMisses}";

    public void Build(RectTransform board, Minigame g, MinigameArt art, UiKit kit)
    {
        this.board = board;
        this.art = art;
        game = (RhythmGame)g;
        laneX = new float[4];
        targets = new Image[4];
        for (int k = 0; k < 4; k++)
        {
            int lane = LaneOrder[k];
            laneX[lane] = 0.32f + k * 0.12f;
            var stripe = Board.Sprite(board, art.white, 1f, new Color(1, 1, 1, 0.05f));
            ((RectTransform)stripe.transform).sizeDelta = new Vector2(84f, board.rect.height);
            Board.Place(board, stripe, laneX[lane], 0.5f);
            targets[lane] = Board.Sprite(board, art.keyCap, 84f, new Color(1, 1, 1, 0.5f));
            Board.Place(board, targets[lane], laneX[lane], LineY);
            var mark = Board.Sprite((RectTransform)targets[lane].transform, art.arrow, 56f, new Color(1, 1, 1, 0.4f));
            Center(mark, lane);
        }
        notes = new Image[game.Notes.Count];
        for (int i = 0; i < notes.Length; i++)
        {
            int lane = game.Notes[i].Lane;
            notes[i] = Board.Sprite(board, art.arrow, 72f, art.lightColours[lane]);
            ((RectTransform)notes[i].transform).localEulerAngles = new Vector3(0, 0, -90f * lane);
        }
    }

    static void Center(Image img, int lane)
    {
        var rt = (RectTransform)img.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.localEulerAngles = new Vector3(0, 0, -90f * lane);
    }

    public void Refresh()
    {
        for (int i = 0; i < notes.Length; i++)
        {
            var n = game.Notes[i];
            float y = LineY + (n.Time - game.Clock) / game.FallSeconds * (1.05f - LineY);
            bool show = n.State != RhythmGame.NoteState.Hit && y < 1.1f && y > -0.1f;
            notes[i].enabled = show;
            if (!show) continue;
            notes[i].color = n.State == RhythmGame.NoteState.Missed ? art.wrong : art.lightColours[n.Lane];
            Board.Place(board, notes[i], laneX[n.Lane], y);
        }
        if (game.Presses != lastPresses) { lastPresses = game.Presses; flash = 0.15f; }
        flash -= Time.deltaTime;
        for (int lane = 0; lane < 4; lane++)
            targets[lane].color = flash > 0 && game.LastLane == lane ? (game.LastWasHit ? art.done : art.wrong) : new Color(1, 1, 1, 0.5f);
    }
}
