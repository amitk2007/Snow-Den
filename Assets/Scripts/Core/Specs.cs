using System.Collections.Generic;

namespace Core
{
    public enum Currency : byte { Cash, Data }

    /// <summary>What a tool does when used or owned.</summary>
    public enum ToolBehaviour : byte
    {
        Dig,          // hands, dustpan, shovel: hit the shape, lower the snow
        Sled,         // owned: carry more devices
        Blower,       // dig while held, throws snow ahead
        Salt,         // salts the shape; salted tiles melt over time
        Plow,         // drive mode: wide dig while moving, pushes snow
        Flame,        // clears the shape at once, thaws devices
        Cracker,      // phone, laptop: cracking slots and speed
        Detector,     // owned: beeps near buried devices
        Drone,        // use: a snow drone clears snow near the player for a while
        Booster,      // use: places an antenna that cracks devices near it
        Heaters,      // hack: melts the district's main streets
        Bots,         // hack: plow bots clear tiles on their own
        Sprinklers,   // hack: sprinklers wash an area clear and leave ice
        Boots,        // owned: wade through deeper snow
    }

    /// <summary>The rule values of one tool, copied from its data asset.</summary>
    public sealed class ToolSpec
    {
        public int Id;
        public string Name;
        public int Tier;
        public int Price;
        public Currency Currency;
        public ToolBehaviour Behaviour;
        public ToolShape Shape;
        public int Reach = 1;
        public int DepthPerHit = 1;
        public float Cooldown = 0.5f;
        public bool MovesSnow;
        public int ThrowDistance;
        public bool TwoHanded;
        public bool StartOwned;
        public int CrackSlots;
        public float Range;
        public float MoveSpeedFactor = 1f;
        public int WadeDepth;
    }

    /// <summary>The rule values of one device type.</summary>
    public sealed class DeviceSpec
    {
        public int Id;
        public string Name;
        public int Cash;
        public int Data;
        public float CrackFactor = 1f;
        public MinigameKind Minigame;
    }

    /// <summary>A device placed in a district: its type, tile, and whether it carries a password fragment or file.</summary>
    public struct DeviceSpawn
    {
        public int Spec;
        public int X;
        public int Y;
        public bool IsKey;
        public int File; // -1 = none
    }

    /// <summary>Everything the host needs to start a district.</summary>
    /// <summary>A valuable lying in the snow at the start of a district.</summary>
    public struct LootSpawn
    {
        public int Kind;
        public int X;
        public int Y;
    }

    /// <summary>A kind of valuable (coin, banknote, wallet...): what it is worth.</summary>
    public sealed class LootSpec
    {
        public int Id;
        public string Name;
        public int Value;
    }

    public sealed class DistrictSpec
    {
        public int Index;
        public string Name;
        public int Width;
        public int Height;
        public byte[] StartDepth;
        public bool[] Solid;
        public bool[] Protected;
        public bool[] Street;
        public bool[] IceBlock;
        public List<DeviceSpawn> Devices = new List<DeviceSpawn>();
        public List<GridPos> Sprinklers = new List<GridPos>();
        public float VanX;
        public float VanY;
        public float GateX;
        public float GateY;
        public int KeysNeeded;
        public bool HasWeatherMachine;
        public float MachineX;
        public float MachineY;
        public List<LootSpawn> Loot = new List<LootSpawn>();
        public bool HasBank;
        public float BankX;
        public float BankY;
        public bool HasShop;
        public float ShopX;
        public float ShopY;
    }

    /// <summary>Game-rule numbers the Core needs, copied from GameConfig.</summary>
    public sealed class Rules
    {
        public int MaxDepth = 4;
        public int HandCapacity = 1;
        public int SledCapacity = 4;
        public float PickupRange = 1.5f;
        public float VanRange = 3f;
        public float GateRange = 2.5f;
        public int ReSnowMax = 2;
        public float SaltMeltSeconds = 5f;
        public float IceSeconds = 20f;
        public int SprinklerRadius = 3;
        public float HeaterSeconds = 120f;
        public float LaptopEase = 0.25f;
        public float ThawEase = 0.2f;
        public float FailEase = 0.15f;
        public float MinEase = 0.4f;
        public int BotCount = 2;
        public float BotStepSeconds = 1.5f;
        public float BotSpeed = 2f;
        public float BoosterRange = 8f;
        public float DroneSeconds = 20f;
        public float DroneSpeed = 3f;
        public float DroneStepSeconds = 0.6f;
        public float DroneLeash = 4f;
        public int ClearBonusCash = 100;
        public float SnowballCooldown = 1f;
        public float SnowballRange = 8f;
        public float BurySeconds = 2f;
        public float BuryImmuneSeconds = 5f;
        public float PopupCooldown = 30f;
        public float RingtoneCooldown = 30f;
        public float RingtoneSeconds = 2f;
        public float ScrambleCooldown = 60f;
        public float ScrambleSeconds = 5f;
        public float MaxPlayerSpeed = 12f;
        public int BaseWadeDepth = 1;
        public int IceBlockHits = 6;
        public float LootPickupRange = 0.8f;
        public float BankRange = 1.5f;
        public float BoardRange = 1.5f;
        public float MachineRange = 3f;
        public float SprinklerReach = 2.5f;
        public float BoardStepOut = 1f;
        public float BotStartX = 1.5f;
        public float BotStartY = -1f;
    }

    /// <summary>The full game content: tools, devices, districts and rule numbers.</summary>
    public sealed class Content
    {
        public Rules Rules = new Rules();
        public List<ToolSpec> Tools = new List<ToolSpec>();
        public List<DeviceSpec> Devices = new List<DeviceSpec>();
        public List<DistrictSpec> Districts = new List<DistrictSpec>();
        public List<LootSpec> Loot = new List<LootSpec>();
        public int FileCount;
    }
}
