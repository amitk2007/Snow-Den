using System.Collections.Generic;

namespace Core
{
    public enum DeviceStatus : byte { Buried, Loose, Carried, Queued, Cracking, Cracked }

    public sealed class DeviceState
    {
        public int Id;
        public int Spec;
        public DeviceStatus Status;
        public float X;
        public float Y;
        public int Carrier = -1;
        /// <summary>The player cracking this device in a mini-game, or -1.</summary>
        public int CrackedBy = -1;
        /// <summary>Failed tries on this device: each makes the next one easier.</summary>
        public int Fails;
        public bool IsKey;
        public int File = -1;
        public bool Thawed;
    }

    public sealed class PlayerState
    {
        public int Id;
        public bool Active;
        public string Name = "";
        public float X;
        public float Y;
        public int Tool;
        public bool Driving;
        /// <summary>The driver whose plow truck this player rides in as the passenger; -1 when on foot.</summary>
        public int RidingWith = -1;
        public readonly List<int> Carry = new List<int>();
        public float StuckLeft;
        public float BuryImmuneLeft;
        public float ScrambleLeft;
        public float FrozenLeft;
        public readonly Dictionary<int, float> ToolReadyAt = new Dictionary<int, float>();
        public float SnowballReadyAt;
        /// <summary>Cash this player picked up and has not banked yet: only they can spend it.</summary>
        public int Pocket;
        public readonly Dictionary<int, float> PrankReadyAt = new Dictionary<int, float>(); // key = prank * 8 + target
    }

    /// <summary>A valuable in the current district; picked up by walking over it, into that player's pocket.</summary>
    public sealed class LootState
    {
        public int Kind;
        public float X;
        public float Y;
        public bool Taken;
    }

    public sealed class BotState
    {
        public float X;
        public float Y;
        public float StepLeft;
    }

    /// <summary>A player's snow drone: flies near its owner and clears snow by itself until its time runs out.</summary>
    public sealed class DroneState
    {
        public int Owner;
        public float X;
        public float Y;
        public float Left;
        public float StepLeft;
    }

    public sealed class BoosterState
    {
        public float X;
        public float Y;
    }

    public enum PrankKind : byte { Snowball, Popup, Ringtone, Scramble }

    /// <summary>Something that happened, for sounds, effects and messages on every machine.</summary>
    public enum EventKind : byte
    {
        Toast,           // A = message id (see EventText), B = value
        Dug,             // X, Y = tile; A = player; B = tool; C = facing (dx + 1) + (dy + 1) * 3
        DeviceFound,     // A = device
        DevicePicked,    // A = device, B = player
        DeviceDropped,   // A = device
        CrackStarted,    // A = device, B = player
        Cracked,         // A = device, B = cash, C = data
        Bought,          // A = tool
        FileUnlocked,    // A = file
        GateOpened,      // A = district
        DistrictChanged, // A = district
        ClearBonus,      // A = cash
        SnowballHit,     // A = from, B = target, X, Y = direction
        Buried,          // A = player
        Popup,           // A = target
        Ringtone,        // A = target
        Scramble,        // A = target
        DroneLaunched,   // A = player; DroneLanded is the same event with B = 1
        HackOn,          // A = tool
        Sprinkler,       // X, Y = tile
        Ending,          // A = choice (0 = off, 1 = aim elsewhere)
        IceChipped,      // X, Y = tile; A = player; B = 1 when the block broke
        LootPicked,      // A = player, B = value, C = kind, X, Y = where
        Banked,          // A = player, B = amount
        Boarded,         // A = passenger, B = driver (B = -1: got out)
        Salted,          // X, Y = tile; A = player
        Placed,          // X, Y = where; A = player, B = tool (signal booster)
        CrackFailed,     // A = device, B = player
    }

    public struct GameEvent
    {
        public EventKind Kind;
        public int A;
        public int B;
        public int C;
        public float X;
        public float Y;
    }

    /// <summary>The whole game state on the host (and a mirror on clients).</summary>
    public sealed class GameState
    {
        public const int MaxPlayers = 4;

        public readonly Content Content;
        public Rules Rules => Content.Rules;

        public float Time;
        public int Cash;
        public int Data;
        public readonly bool[] Owned;
        public int District = -1;
        public SnowGrid Grid;
        public readonly List<DeviceState> Devices = new List<DeviceState>();
        public readonly List<LootState> Loot = new List<LootState>();
        public readonly PlayerState[] Players = new PlayerState[MaxPlayers];
        public int KeysFound;
        public bool GateOpen;
        public bool ClearBonusPaid;
        public readonly bool[] FilesUnlocked;
        public bool PranksOn = true;
        public float HeatersLeft;
        public bool HeatersOn;
        public readonly List<BotState> Bots = new List<BotState>();
        public readonly List<DroneState> Drones = new List<DroneState>();
        public readonly List<BoosterState> Boosters = new List<BoosterState>();
        public float SaltClock;
        public readonly Dictionary<int, float> IceLeft = new Dictionary<int, float>();
        public int Ending = -1;
        public readonly List<GameEvent> Events = new List<GameEvent>();
        public int Version; // bumps on every non-grid change, so the host knows when to send state

        public GameState(Content content)
        {
            Content = content;
            Owned = new bool[content.Tools.Count];
            FilesUnlocked = new bool[content.FileCount];
            for (int i = 0; i < MaxPlayers; i++) Players[i] = new PlayerState { Id = i };
            foreach (var t in content.Tools) if (t.StartOwned) Owned[t.Id] = true;
        }

        public DistrictSpec DistrictSpec => District >= 0 && District < Content.Districts.Count ? Content.Districts[District] : null;

        public void Emit(EventKind kind, int a = 0, int b = 0, int c = 0, float x = 0, float y = 0)
        {
            Events.Add(new GameEvent { Kind = kind, A = a, B = b, C = c, X = x, Y = y });
        }

        public void Changed() => Version++;

        /// <summary>Cash a player can spend: the crew's bank plus their own pocket.</summary>
        public int Spendable(int id) => Cash + (id >= 0 && id < MaxPlayers ? Players[id].Pocket : 0);

        public DeviceState Device(int id)
        {
            for (int i = 0; i < Devices.Count; i++) if (Devices[i].Id == id) return Devices[i];
            return null;
        }

        public bool Has(ToolBehaviour behaviour)
        {
            foreach (var t in Content.Tools) if (t.Behaviour == behaviour && Owned[t.Id]) return true;
            return false;
        }

        /// <summary>Deepest snow a player can walk through: the base, or the best boots owned.</summary>
        public int WadeDepth
        {
            get
            {
                int best = Rules.BaseWadeDepth;
                foreach (var t in Content.Tools)
                    if (t.Behaviour == ToolBehaviour.Boots && Owned[t.Id] && t.WadeDepth > best) best = t.WadeDepth;
                return best;
            }
        }

        /// <summary>Devices one player can carry: in the hands, or on the sled once the crew owns one.</summary>
        public int CarryCapacity => Has(ToolBehaviour.Sled) ? Rules.SledCapacity : Rules.HandCapacity;

        /// <summary>How many players can crack devices at the van at once: the best cracker owned.</summary>
        public int CrackSlots
        {
            get
            {
                int slots = 0;
                foreach (var t in Content.Tools)
                    if (t.Behaviour == ToolBehaviour.Cracker && Owned[t.Id] && t.CrackSlots > slots) slots = t.CrackSlots;
                return slots;
            }
        }

        public int CountWith(DeviceStatus status)
        {
            int n = 0;
            foreach (var d in Devices) if (d.Status == status) n++;
            return n;
        }

        public int ActivePlayers
        {
            get
            {
                int n = 0;
                foreach (var p in Players) if (p.Active) n++;
                return n;
            }
        }
    }
}
