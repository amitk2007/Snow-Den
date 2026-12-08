using System;
using System.Collections.Generic;
using System.IO;
using Core;
using UnityEngine;

/// <summary>
/// One JSON save file on the host, with a version number. Written to a temp file, then swapped in, keeping a .bak.
/// </summary>
public static class SaveSystem
{
    public const int Version = 1;
    const string FileName = "snowden-save.json";

    [Serializable]
    class DeviceDto
    {
        public int id, spec, status, carrier, file;
        public float x, y;
        public int fails;
        public bool isKey, thawed;
    }

    [Serializable]
    class SaveDto
    {
        public int version;
        public string savedAt;
        public int district, cash, data, keysFound;
        public bool gateOpen, clearBonusPaid, pranksOn, heatersOn;
        public float heatersLeft, time;
        public bool[] owned;
        public bool[] files;
        public string grid;
        public List<DeviceDto> devices = new List<DeviceDto>();
        public List<Vector2> bots = new List<Vector2>();
        public List<Vector2> boosters = new List<Vector2>();
        public int[] pockets;
        public bool[] lootTaken;
    }

    public static string Path => System.IO.Path.Combine(Application.persistentDataPath, FileName);

    public static bool Exists => File.Exists(Path);

    public static void Save(GameState s)
    {
        if (s.Grid == null || TestLaunch.NoSave) return;
        var dto = new SaveDto
        {
            version = Version, savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm"), district = s.District,
            cash = s.Cash, data = s.Data, keysFound = s.KeysFound, gateOpen = s.GateOpen,
            clearBonusPaid = s.ClearBonusPaid, pranksOn = s.PranksOn, heatersOn = s.HeatersOn,
            heatersLeft = s.HeatersLeft, time = s.Time, owned = (bool[])s.Owned.Clone(),
            files = (bool[])s.FilesUnlocked.Clone(),
        };
        var packed = new byte[s.Grid.Count];
        for (int i = 0; i < packed.Length; i++) packed[i] = s.Grid.Packed(i);
        dto.grid = Convert.ToBase64String(packed);
        foreach (var d in s.Devices)
        {
            // Carried devices land where they are; a device in a mini-game waits in the van again.
            var status = d.Status == DeviceStatus.Carried ? DeviceStatus.Loose : d.Status == DeviceStatus.Cracking ? DeviceStatus.Queued : d.Status;
            dto.devices.Add(new DeviceDto
            {
                id = d.Id, spec = d.Spec, status = (int)status, carrier = -1, file = d.File, x = d.X, y = d.Y,
                fails = d.Fails, isKey = d.IsKey, thawed = d.Thawed,
            });
        }
        foreach (var b in s.Bots) dto.bots.Add(new Vector2(b.X, b.Y));
        foreach (var b in s.Boosters) dto.boosters.Add(new Vector2(b.X, b.Y));
        dto.pockets = new int[GameState.MaxPlayers];
        for (int i = 0; i < GameState.MaxPlayers; i++) dto.pockets[i] = s.Players[i].Pocket;
        dto.lootTaken = new bool[s.Loot.Count];
        for (int i = 0; i < s.Loot.Count; i++) dto.lootTaken[i] = s.Loot[i].Taken;

        string json = JsonUtility.ToJson(dto, true);
        string temp = Path + ".tmp";
        File.WriteAllText(temp, json);
        if (File.Exists(Path))
        {
            File.Copy(Path, Path + ".bak", true);
            File.Delete(Path);
        }
        File.Move(temp, Path);
    }

    /// <summary>Fills a new state from the save file. Returns false (state untouched) if there is no usable save.</summary>
    public static bool Load(GameState s)
    {
        SaveDto dto = null;
        foreach (var path in new[] { Path, Path + ".bak" })
        {
            try
            {
                if (!File.Exists(path)) continue;
                dto = JsonUtility.FromJson<SaveDto>(File.ReadAllText(path));
                if (dto != null && dto.version == Version) break;
                dto = null;
            }
            catch (Exception e)
            {
                Debug.LogWarning("Save could not be read: " + e.Message);
                dto = null;
            }
        }
        if (dto == null || dto.district < 0 || dto.district >= s.Content.Districts.Count) return false;

        Host.StartDistrict(s, dto.district);
        s.Events.Clear();
        s.Emit(EventKind.DistrictChanged, dto.district);
        s.Cash = dto.cash;
        s.Data = dto.data;
        s.KeysFound = dto.keysFound;
        s.GateOpen = dto.gateOpen;
        s.ClearBonusPaid = dto.clearBonusPaid;
        s.PranksOn = dto.pranksOn;
        s.HeatersOn = dto.heatersOn;
        s.HeatersLeft = dto.heatersLeft;
        s.Time = dto.time;
        for (int i = 0; i < s.Owned.Length && dto.owned != null && i < dto.owned.Length; i++) s.Owned[i] |= dto.owned[i];
        for (int i = 0; i < s.FilesUnlocked.Length && dto.files != null && i < dto.files.Length; i++) s.FilesUnlocked[i] = dto.files[i];

        var packed = Convert.FromBase64String(dto.grid ?? "");
        if (packed.Length == s.Grid.Count)
            for (int i = 0; i < packed.Length; i++) s.Grid.SetPacked(i, packed[i]);
        s.Grid.RecountStart();

        s.Devices.Clear();
        foreach (var d in dto.devices)
        {
            s.Devices.Add(new DeviceState
            {
                Id = d.id, Spec = d.spec, Status = (DeviceStatus)d.status, Carrier = -1, File = d.file, X = d.x, Y = d.y,
                Fails = d.fails, IsKey = d.isKey, Thawed = d.thawed,
            });
        }
        s.Bots.Clear();
        foreach (var b in dto.bots) s.Bots.Add(new BotState { X = b.x, Y = b.y });
        s.Boosters.Clear();
        foreach (var b in dto.boosters) s.Boosters.Add(new BoosterState { X = b.x, Y = b.y });
        // Pockets belong to player slots (slot 0 is the host); a slot keeps its pocket when its player rejoins.
        for (int i = 0; i < GameState.MaxPlayers && dto.pockets != null && i < dto.pockets.Length; i++) s.Players[i].Pocket = dto.pockets[i];
        for (int i = 0; i < s.Loot.Count && dto.lootTaken != null && i < dto.lootTaken.Length; i++) s.Loot[i].Taken = dto.lootTaken[i];
        Host.AfterLoad(s);
        s.Changed();
        return true;
    }

    public static string Describe()
    {
        try
        {
            if (!Exists) return "";
            var dto = JsonUtility.FromJson<SaveDto>(File.ReadAllText(Path));
            return dto == null ? "" : $"District {dto.district + 1} · {dto.savedAt}";
        }
        catch (Exception)
        {
            return "";
        }
    }

    public static void Delete()
    {
        foreach (var p in new[] { Path, Path + ".bak" }) if (File.Exists(p)) File.Delete(p);
    }
}
