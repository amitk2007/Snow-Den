using System;
using System.Collections.Generic;
using Core;
using UnityEngine;

/// <summary>
/// One district: its scene, its starting snow and tile flags (baked from the map), where the van, gate and devices
/// are. Edited by hand after the first import.
/// </summary>
[CreateAssetMenu(menuName = "Snow-Den/District", fileName = "District")]
public class DistrictDef : ScriptableObject
{
    public const byte FlagSolid = 1;
    public const byte FlagProtected = 2;
    public const byte FlagStreet = 4;
    public const byte FlagIceBlock = 8;

    [Serializable]
    public struct Spawn
    {
        public DeviceDef device;
        public Vector2Int tile;
        public bool isKey;
        public FileDef file;
    }

    [Serializable]
    public struct LootSpot
    {
        public LootDef kind;
        public Vector2Int tile;
    }

    public string displayName = "District";
    [Tooltip("Scene loaded on top of the Game scene for this district.")]
    public string sceneName = "";
    public Vector2Int size = new Vector2Int(32, 32);
    [HideInInspector] public byte[] startDepth;
    [HideInInspector] public byte[] flags;
    public List<Spawn> devices = new List<Spawn>();
    public List<Vector2Int> sprinklers = new List<Vector2Int>();
    public Vector2 van;
    public Vector2 gate;
    public int keysNeeded = 2; // TUNE
    public bool hasWeatherMachine;
    public Vector2 machine;
    [Tooltip("Valuables lying in the snow at the start; picked up by walking over them.")]
    public List<LootSpot> loot = new List<LootSpot>();
    public bool hasBank;
    [Tooltip("Where players stand to bank their pocket (in front of the bank building).")]
    public Vector2 bank;
    public bool hasShop;
    [Tooltip("Where players stand to open the shop (in front of the shop building).")]
    public Vector2 shop;
    public AudioClip music;
    [TextArea] public string intro = "";

    public DistrictSpec ToSpec(int index, Func<DeviceDef, int> deviceIndex, Func<FileDef, int> fileIndex, Func<LootDef, int> lootIndex = null)
    {
        int n = size.x * size.y;
        var spec = new DistrictSpec
        {
            Index = index, Name = displayName, Width = size.x, Height = size.y,
            StartDepth = new byte[n], Solid = new bool[n], Protected = new bool[n], Street = new bool[n],
            IceBlock = new bool[n],
            VanX = van.x, VanY = van.y, GateX = gate.x, GateY = gate.y, KeysNeeded = keysNeeded,
            HasWeatherMachine = hasWeatherMachine, MachineX = machine.x, MachineY = machine.y,
            HasBank = hasBank, BankX = bank.x, BankY = bank.y, HasShop = hasShop, ShopX = shop.x, ShopY = shop.y,
        };
        for (int i = 0; i < n; i++)
        {
            spec.StartDepth[i] = startDepth != null && i < startDepth.Length ? startDepth[i] : (byte)0;
            byte f = flags != null && i < flags.Length ? flags[i] : (byte)0;
            spec.Solid[i] = (f & FlagSolid) != 0;
            spec.Protected[i] = (f & FlagProtected) != 0;
            spec.Street[i] = (f & FlagStreet) != 0;
            spec.IceBlock[i] = (f & FlagIceBlock) != 0;
        }
        foreach (var d in devices)
        {
            spec.Devices.Add(new DeviceSpawn
            {
                Spec = deviceIndex(d.device), X = d.tile.x, Y = d.tile.y, IsKey = d.isKey,
                File = d.file != null ? fileIndex(d.file) : -1,
            });
        }
        foreach (var s in sprinklers) spec.Sprinklers.Add(new GridPos(s.x, s.y));
        if (lootIndex != null)
            foreach (var l in loot)
            {
                int kind = l.kind != null ? lootIndex(l.kind) : -1;
                if (kind >= 0) spec.Loot.Add(new LootSpawn { Kind = kind, X = l.tile.x, Y = l.tile.y });
            }
        return spec;
    }
}
