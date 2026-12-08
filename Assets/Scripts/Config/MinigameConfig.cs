using Core;
using UnityEngine;

/// <summary>Every number of the van mini-games (listed in <c>docs/BALANCE.md</c>).</summary>
[CreateAssetMenu(menuName = "Snow-Den/Minigame Config", fileName = "MinigameConfig")]
public class MinigameConfig : ScriptableObject
{
    public MinigameTuning tuning = new MinigameTuning(); // TUNE
}
