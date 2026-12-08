using System.Collections.Generic;
using System.IO;
using Core;

/// <summary>Message type ids: one byte at the start of every message.</summary>
public static class Msg
{
    // client -> host
    public const byte Hello = 1;
    public const byte Position = 2;
    public const byte Request = 3;
    public const byte Resync = 4;
    // host -> client
    public const byte Welcome = 10;
    public const byte FullGrid = 11;
    public const byte GridDelta = 12;
    public const byte State = 13;
    public const byte Events = 14;
    public const byte Positions = 15;
    public const byte Full = 16;
    public const byte GridCheck = 17;
    public const byte WrongVersion = 18;

    /// <summary>
    /// Raise when the messages change shape. Players can only join a host with the same number and game version, so
    /// friends running an older build get a clear message instead of a broken game.
    /// </summary>
    public const int Protocol = 5;
}

/// <summary>What a client asks the host to do.</summary>
public enum RequestKind : byte
{
    UseTool, SelectTool, Pickup, Drop, Deposit, Buy, ActivateHack, Sprinkler, Travel, Prank, Struggle, Ending, Pranks,
    Bank, Board, CrackStart, CrackWin, CrackFail, CrackStop,
}

/// <summary>Writes and reads the game state for the network. The host's state is the truth; clients mirror it.</summary>
public static class NetCodec
{
    public static void WriteState(BinaryWriter w, GameState s)
    {
        w.Write(s.Time);
        w.Write(s.Cash);
        w.Write(s.Data);
        w.Write(s.District);
        w.Write(s.KeysFound);
        w.Write(s.GateOpen);
        w.Write(s.ClearBonusPaid);
        w.Write(s.PranksOn);
        w.Write(s.HeatersOn);
        w.Write(s.HeatersLeft);
        w.Write(s.Ending);
        WriteBits(w, s.Owned);
        WriteBits(w, s.FilesUnlocked);

        for (int i = 0; i < GameState.MaxPlayers; i++)
        {
            var p = s.Players[i];
            w.Write(p.Active);
            if (!p.Active) continue;
            w.Write(p.Name);
            w.Write(p.X);
            w.Write(p.Y);
            w.Write((byte)p.Tool);
            w.Write(p.Driving);
            w.Write((sbyte)p.RidingWith);
            w.Write(p.StuckLeft);
            w.Write(p.FrozenLeft);
            w.Write(p.ScrambleLeft);
            w.Write(p.Pocket);
            w.Write((byte)p.Carry.Count);
            foreach (var c in p.Carry) w.Write(c);
        }

        w.Write((short)s.Devices.Count);
        foreach (var d in s.Devices)
        {
            w.Write(d.Id);
            w.Write((byte)d.Spec);
            w.Write((byte)d.Status);
            w.Write(d.X);
            w.Write(d.Y);
            w.Write((sbyte)d.Carrier);
            w.Write((sbyte)d.CrackedBy);
            w.Write((byte)System.Math.Min(255, d.Fails));
            w.Write(d.IsKey);
            w.Write((short)d.File);
            w.Write(d.Thawed);
        }

        var taken = new bool[s.Loot.Count];
        for (int i = 0; i < taken.Length; i++) taken[i] = s.Loot[i].Taken;
        w.Write((short)taken.Length);
        WriteBits(w, taken);

        w.Write((byte)s.Bots.Count);
        foreach (var b in s.Bots) { w.Write(b.X); w.Write(b.Y); }
        w.Write((byte)s.Drones.Count);
        foreach (var d in s.Drones) { w.Write((byte)d.Owner); w.Write(d.X); w.Write(d.Y); }
        w.Write((byte)s.Boosters.Count);
        foreach (var b in s.Boosters) { w.Write(b.X); w.Write(b.Y); }
    }

    /// <summary>Reads the state into a client's mirror. The client's own position is kept (it owns it).</summary>
    public static void ReadState(BinaryReader r, GameState s, int localId)
    {
        s.Time = r.ReadSingle();
        s.Cash = r.ReadInt32();
        s.Data = r.ReadInt32();
        int district = r.ReadInt32();
        if (district != s.District && district >= 0) Host.StartDistrict(s, district);
        s.KeysFound = r.ReadInt32();
        s.GateOpen = r.ReadBoolean();
        s.ClearBonusPaid = r.ReadBoolean();
        s.PranksOn = r.ReadBoolean();
        s.HeatersOn = r.ReadBoolean();
        s.HeatersLeft = r.ReadSingle();
        s.Ending = r.ReadInt32();
        ReadBits(r, s.Owned);
        ReadBits(r, s.FilesUnlocked);

        for (int i = 0; i < GameState.MaxPlayers; i++)
        {
            var p = s.Players[i];
            p.Active = r.ReadBoolean();
            if (!p.Active) { p.Carry.Clear(); continue; }
            p.Name = r.ReadString();
            float x = r.ReadSingle(), y = r.ReadSingle();
            if (i != localId) { p.X = x; p.Y = y; }
            int tool = r.ReadByte();
            if (i != localId) p.Tool = tool;
            p.Driving = r.ReadBoolean();
            p.RidingWith = r.ReadSByte();
            p.StuckLeft = r.ReadSingle();
            p.FrozenLeft = r.ReadSingle();
            p.ScrambleLeft = r.ReadSingle();
            p.Pocket = r.ReadInt32();
            int n = r.ReadByte();
            p.Carry.Clear();
            for (int k = 0; k < n; k++) p.Carry.Add(r.ReadInt32());
        }

        int count = r.ReadInt16();
        while (s.Devices.Count > count) s.Devices.RemoveAt(s.Devices.Count - 1);
        for (int i = 0; i < count; i++)
        {
            if (i >= s.Devices.Count) s.Devices.Add(new DeviceState());
            var d = s.Devices[i];
            d.Id = r.ReadInt32();
            d.Spec = r.ReadByte();
            d.Status = (DeviceStatus)r.ReadByte();
            d.X = r.ReadSingle();
            d.Y = r.ReadSingle();
            d.Carrier = r.ReadSByte();
            d.CrackedBy = r.ReadSByte();
            d.Fails = r.ReadByte();
            d.IsKey = r.ReadBoolean();
            d.File = r.ReadInt16();
            d.Thawed = r.ReadBoolean();
        }

        var lootTaken = new bool[r.ReadInt16()];
        ReadBits(r, lootTaken);
        for (int i = 0; i < lootTaken.Length && i < s.Loot.Count; i++) s.Loot[i].Taken = lootTaken[i];

        int bots = r.ReadByte();
        s.Bots.Clear();
        for (int i = 0; i < bots; i++) s.Bots.Add(new BotState { X = r.ReadSingle(), Y = r.ReadSingle() });
        int drones = r.ReadByte();
        s.Drones.Clear();
        for (int i = 0; i < drones; i++) s.Drones.Add(new DroneState { Owner = r.ReadByte(), X = r.ReadSingle(), Y = r.ReadSingle() });
        int boosters = r.ReadByte();
        s.Boosters.Clear();
        for (int i = 0; i < boosters; i++) s.Boosters.Add(new BoosterState { X = r.ReadSingle(), Y = r.ReadSingle() });
        s.Changed();
    }

    /// <summary>The whole grid, run-length encoded: (count, packed value) pairs.</summary>
    public static void WriteGrid(BinaryWriter w, GameState s)
    {
        var g = s.Grid;
        w.Write(s.District);
        w.Write(g.Count);
        int i = 0;
        while (i < g.Count)
        {
            byte v = g.Packed(i);
            int run = 1;
            while (i + run < g.Count && run < 255 && g.Packed(i + run) == v) run++;
            w.Write((byte)run);
            w.Write(v);
            i += run;
        }
    }

    public static void ReadGrid(BinaryReader r, GameState s)
    {
        int district = r.ReadInt32();
        if (district != s.District) Host.StartDistrict(s, district);
        int count = r.ReadInt32();
        int i = 0;
        while (i < count)
        {
            int run = r.ReadByte();
            byte v = r.ReadByte();
            for (int k = 0; k < run && i < count; k++, i++) s.Grid.SetPacked(i, v);
        }
        s.Grid.RecountStart();
    }

    public static void WriteDelta(BinaryWriter w, GameState s, List<int> indices, int from, int count)
    {
        w.Write(s.District);
        w.Write((short)count);
        for (int k = from; k < from + count; k++)
        {
            int i = indices[k];
            w.Write(i);
            w.Write(s.Grid.Packed(i));
        }
    }

    public static void ReadDelta(BinaryReader r, GameState s)
    {
        int district = r.ReadInt32();
        int count = r.ReadInt16();
        for (int k = 0; k < count; k++)
        {
            int i = r.ReadInt32();
            byte v = r.ReadByte();
            if (district == s.District && s.Grid != null && i < s.Grid.Count) s.Grid.SetPacked(i, v);
        }
    }

    public static void WriteEvents(BinaryWriter w, List<GameEvent> events)
    {
        w.Write((short)events.Count);
        foreach (var e in events)
        {
            w.Write((byte)e.Kind);
            w.Write(e.A);
            w.Write(e.B);
            w.Write(e.C);
            w.Write(e.X);
            w.Write(e.Y);
        }
    }

    public static void ReadEvents(BinaryReader r, List<GameEvent> into)
    {
        int n = r.ReadInt16();
        for (int i = 0; i < n; i++)
        {
            into.Add(new GameEvent
            {
                Kind = (EventKind)r.ReadByte(), A = r.ReadInt32(), B = r.ReadInt32(), C = r.ReadInt32(),
                X = r.ReadSingle(), Y = r.ReadSingle(),
            });
        }
    }

    static void WriteBits(BinaryWriter w, bool[] bits)
    {
        w.Write((short)bits.Length);
        for (int i = 0; i < bits.Length; i += 8)
        {
            byte b = 0;
            for (int k = 0; k < 8 && i + k < bits.Length; k++) if (bits[i + k]) b |= (byte)(1 << k);
            w.Write(b);
        }
    }

    static void ReadBits(BinaryReader r, bool[] bits)
    {
        int n = r.ReadInt16();
        for (int i = 0; i < n; i += 8)
        {
            byte b = r.ReadByte();
            for (int k = 0; k < 8 && i + k < n; k++) if (i + k < bits.Length) bits[i + k] = (b & (1 << k)) != 0;
        }
    }
}
