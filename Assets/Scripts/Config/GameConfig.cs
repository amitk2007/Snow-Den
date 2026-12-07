using UnityEngine;

/// <summary>
/// Every game-rule number (prices, timers, ranges, caps). One asset: Assets/Data/Config/GameConfig.asset.
/// Each field is listed in docs/BALANCE.md. Look values (colours, sizes of sprites) never go here.
/// </summary>
[CreateAssetMenu(menuName = "Snow-Den/Game Config", fileName = "GameConfig")]
public class GameConfig : ScriptableObject
{
    [Header("Player")]
    [Tooltip("Walking speed in tiles per second.")]
    [Min(0f)]
    public float playerWalkSpeed = 4f; // TUNE
}
