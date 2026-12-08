using System.Collections.Generic;
using Core;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Smart fridge: the basket at the bottom and the falling food and snowballs.</summary>
public class CatchView : IMinigameView
{
    CatchGame game;
    MinigameArt art;
    RectTransform board;
    Image basket;
    readonly List<Image> items = new List<Image>();

    public string Instruction => "Catch the food in the basket (mouse or A/D). Not the snowballs!";

    public void Build(RectTransform board, Minigame g, MinigameArt art, UiKit kit)
    {
        this.board = board;
        this.art = art;
        game = (CatchGame)g;
        basket = Board.Sprite(board, art.basket, board.rect.width * game.BasketHalfWidth * 2.2f);
    }

    public string Status => $"Caught {game.Caught}/{game.Needed}    Snowballs {game.BadCatches}/{game.MaxBadCatches}";

    public void Refresh()
    {
        Board.Place(board, basket, game.BasketX, game.BasketY);
        while (items.Count < game.Items.Count) items.Add(Board.Sprite(board, null, 72f));
        for (int i = 0; i < items.Count; i++)
        {
            bool on = i < game.Items.Count;
            items[i].enabled = on;
            if (!on) continue;
            var it = game.Items[i];
            items[i].sprite = it.Snowball ? art.snowball : art.food[it.Look % art.food.Length];
            Board.Place(board, items[i], it.X, it.Y);
        }
    }
}
