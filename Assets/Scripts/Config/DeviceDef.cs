using Core;
using UnityEngine;

/// <summary>One device type: what it pays and how it looks.</summary>
[CreateAssetMenu(menuName = "Snow-Den/Device", fileName = "Device")]
public class DeviceDef : ScriptableObject
{
    public string displayName = "Device";
    public int cash; // TUNE
    public int data; // TUNE
    [Tooltip("How long and tough its mini-game is (1 = normal, 2 = hardest).")]
    public float crackFactor = 1f; // TUNE
    [Tooltip("The mini-game this device opens at the van.")]
    public Core.MinigameKind minigame;
    public Sprite sprite;

    public DeviceSpec ToSpec(int id)
    {
        return new DeviceSpec { Id = id, Name = displayName, Cash = cash, Data = data, CrackFactor = crackFactor, Minigame = minigame };
    }
}
