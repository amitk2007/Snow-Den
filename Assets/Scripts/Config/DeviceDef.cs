using Core;
using UnityEngine;

/// <summary>One device type: what it pays and how it looks.</summary>
[CreateAssetMenu(menuName = "Snow-Den/Device", fileName = "Device")]
public class DeviceDef : ScriptableObject
{
    public string displayName = "Device";
    public int cash; // TUNE
    public int data; // TUNE
    [Tooltip("Crack time multiplier (1 = the cracker's normal time).")]
    public float crackFactor = 1f; // TUNE
    public Sprite sprite;

    public DeviceSpec ToSpec(int id)
    {
        return new DeviceSpec { Id = id, Name = displayName, Cash = cash, Data = data, CrackFactor = crackFactor };
    }
}
