using Core;
using UnityEngine;

/// <summary>A kind of valuable found in the snow (coin, banknote, wallet...): its name, worth and look.</summary>
[CreateAssetMenu(menuName = "Snow-Den/Loot", fileName = "Loot")]
public class LootDef : ScriptableObject
{
    public string displayName = "Coin";
    [Tooltip("Cash it adds to the finder's pocket.")]
    [Min(0)] public int value = 2; // TUNE
    public Sprite sprite;
    [Tooltip("How often the map importer places this kind (relative weight).")]
    [Min(0)] public float weight = 1f; // TUNE

    public LootSpec ToSpec(int id) => new LootSpec { Id = id, Name = displayName, Value = value };
}
