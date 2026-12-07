using System.Collections.Generic;
using Core;
using UnityEngine;

/// <summary>
/// The list of every tool, device, file and district, in a fixed order (the order is the id used in saves and network
/// messages, so add new entries at the end).
/// </summary>
[CreateAssetMenu(menuName = "Snow-Den/Content Library", fileName = "ContentLibrary")]
public class ContentLibrary : ScriptableObject
{
    public List<ToolDef> tools = new List<ToolDef>();
    public List<DeviceDef> devices = new List<DeviceDef>();
    public List<FileDef> files = new List<FileDef>();
    public List<DistrictDef> districts = new List<DistrictDef>();
    public List<LootDef> loot = new List<LootDef>();

    public Content Build(GameConfig config)
    {
        var c = new Content { Rules = config.ToRules(), FileCount = files.Count };
        for (int i = 0; i < tools.Count; i++) c.Tools.Add(tools[i].ToSpec(i));
        for (int i = 0; i < devices.Count; i++) c.Devices.Add(devices[i].ToSpec(i));
        for (int i = 0; i < loot.Count; i++) c.Loot.Add(loot[i].ToSpec(i));
        for (int i = 0; i < districts.Count; i++)
            c.Districts.Add(districts[i].ToSpec(i, d => devices.IndexOf(d), f => files.IndexOf(f), l => loot.IndexOf(l)));
        return c;
    }
}
