using Core;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Snowman: four coloured lights around the board; the show lights them one by one, presses flash too.</summary>
public class SimonView : IMinigameView
{
    SimonGame game;
    MinigameArt art;
    Image[] lights;
    int lastPresses;
    float pressFlash;

    public string Instruction => "Watch the lights, then repeat them (click or WASD/arrows).";

    public string Status => game.Showing ? "Watch..." : $"Your turn: {game.InputIndex}/{game.Sequence.Count}";

    public void Build(RectTransform board, Minigame g, MinigameArt art, UiKit kit)
    {
        this.art = art;
        game = (SimonGame)g;
        lights = new Image[4];
        for (int i = 0; i < 4; i++)
        {
            lights[i] = Board.Sprite(board, art.light, 120f);
            Board.Place(board, lights[i], SimonGame.LightX[i], SimonGame.LightY[i]);
        }
    }

    public void Refresh()
    {
        if (game.Presses != lastPresses) { lastPresses = game.Presses; pressFlash = 0.25f; }
        pressFlash -= Time.deltaTime;
        for (int i = 0; i < 4; i++)
        {
            bool on = game.Lit == i || (pressFlash > 0 && game.LastPressed == i);
            var c = art.lightColours[i];
            lights[i].color = on ? c : Color.Lerp(c, art.board, 0.75f);
            lights[i].transform.localScale = Vector3.one * (on ? 1.15f : 1f);
        }
    }
}
