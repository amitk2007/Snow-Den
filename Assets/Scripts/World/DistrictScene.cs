using UnityEngine;

/// <summary>The root of a district scene: the hand-placed objects the game shows and talks to.</summary>
public class DistrictScene : MonoBehaviour
{
    public DistrictDef def;
    public GateView gate;
    public Transform van;
    public Transform machine;
    public Transform[] sprinklers;
    public Transform bank;
    public Transform shop;
}
