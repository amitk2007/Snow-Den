using Core;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Laptop: the word in big letters; typed letters turn green, a wrong letter flashes the word red.</summary>
public class TypingView : IMinigameView
{
    TypingGame game;
    MinigameArt art;
    Text word;
    int lastMistakes;
    float flash;

    public string Instruction => "Type the word.";

    public string Status => $"Word {Mathf.Min(game.Done + 1, game.Needed)}/{game.Needed}";

    public void Build(RectTransform board, Minigame g, MinigameArt art, UiKit kit)
    {
        this.art = art;
        game = (TypingGame)g;
        word = kit.Label(board, "", 96, Color.white, TextAnchor.MiddleCenter);
        UiKit.Fill((RectTransform)word.transform);
        word.supportRichText = true;
        word.raycastTarget = false;
    }

    public void Refresh()
    {
        if (game.Mistakes != lastMistakes) { lastMistakes = game.Mistakes; flash = 0.3f; }
        flash -= Time.deltaTime;
        string w = game.Word.ToUpperInvariant();
        string done = ColorUtility.ToHtmlStringRGB(art.done);
        word.color = flash > 0 ? art.wrong : Color.white;
        word.text = flash > 0 ? w : $"<color=#{done}>{w.Substring(0, game.Position)}</color>{w.Substring(game.Position)}";
    }
}
