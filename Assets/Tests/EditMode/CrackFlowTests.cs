using Core;
using NUnit.Framework;

namespace Core.Tests
{
    /// <summary>Cracking at the van: a player takes a waiting device into a mini-game; a win pays, a fail makes the
    /// next try easier, leaving puts the device back.</summary>
    public class CrackFlowTests
    {
        const int Phone = 1, Laptop = 2;

        static GameState Start(int players = 2, int devices = 2)
        {
            var c = new Content();
            c.Tools.Add(new ToolSpec { Id = 0, Name = "Hands", Behaviour = ToolBehaviour.Dig, Shape = ToolShape.Single, StartOwned = true });
            c.Tools.Add(new ToolSpec { Id = Phone, Name = "Phone", Behaviour = ToolBehaviour.Cracker, CrackSlots = 1, StartOwned = true });
            c.Tools.Add(new ToolSpec { Id = Laptop, Name = "Laptop", Behaviour = ToolBehaviour.Cracker, CrackSlots = 3, Price = 40 });
            c.Devices.Add(new DeviceSpec { Id = 0, Name = "Phone", Cash = 30, Data = 5, CrackFactor = 1f, Minigame = MinigameKind.Arrows });
            c.Devices.Add(new DeviceSpec { Id = 1, Name = "Fridge", Cash = 120, Data = 6, CrackFactor = 1.5f, Minigame = MinigameKind.Catch });
            var d = new DistrictSpec { Index = 0, Width = 8, Height = 8, KeysNeeded = 1, VanX = 1, VanY = 1, GateX = 7, GateY = 7 };
            int n = 64;
            d.StartDepth = new byte[n]; d.Solid = new bool[n]; d.Protected = new bool[n]; d.Street = new bool[n];
            for (int i = 0; i < devices; i++) d.Devices.Add(new DeviceSpawn { Spec = i % 2, X = 3 + i, Y = 3, File = -1 });
            c.Districts.Add(d);
            c.Districts.Add(new DistrictSpec { Index = 1, Width = 4, Height = 4, StartDepth = new byte[16], Solid = new bool[16], Protected = new bool[16], Street = new bool[16] });
            var s = new GameState(c);
            Host.StartDistrict(s, 0);
            for (int i = 0; i < players; i++) { Host.AddPlayer(s, i, "P" + i); Host.SetPosition(s, i, 1.5f, 1.5f); }
            foreach (var dev in s.Devices) dev.Status = DeviceStatus.Queued;
            return s;
        }

        [Test]
        public void Start_TakesTheFirstWaitingDevice()
        {
            var s = Start();
            int id = Host.StartCrack(s, 0);
            Assert.AreEqual(s.Devices[0].Id, id);
            Assert.AreEqual(DeviceStatus.Cracking, s.Devices[0].Status);
            Assert.AreEqual(0, s.Devices[0].CrackedBy);
        }

        [Test]
        public void OneSlot_OnlyOneCracker()
        {
            var s = Start();
            Assert.GreaterOrEqual(Host.StartCrack(s, 0), 0);
            Assert.AreEqual(-1, Host.StartCrack(s, 1), "the phone has one slot");
            Assert.AreEqual(-1, Host.StartCrack(s, 0), "one device per player");
            s.Owned[Laptop] = true;
            Assert.GreaterOrEqual(Host.StartCrack(s, 1), 0, "the laptop has three");
        }

        [Test]
        public void NotAtTheVan_OrStuck_CannotStart()
        {
            var s = Start();
            Host.SetPosition(s, 0, 6.5f, 6.5f);
            Assert.AreEqual(-1, Host.StartCrack(s, 0));
            Host.SetPosition(s, 0, 1.5f, 1.5f);
            s.Players[0].StuckLeft = 1f;
            Assert.AreEqual(-1, Host.StartCrack(s, 0));
            s.Players[0].StuckLeft = 0f;
            s.Players[0].FrozenLeft = 1f;
            Assert.AreEqual(-1, Host.StartCrack(s, 0));
        }

        [Test]
        public void Win_PaysOnce_AndOnlyForTheCracker()
        {
            var s = Start();
            int id = Host.StartCrack(s, 0);
            Assert.IsFalse(Host.WinCrack(s, 1, id), "not player 1's device");
            Assert.AreEqual(0, s.Cash);
            Assert.IsTrue(Host.WinCrack(s, 0, id));
            Assert.AreEqual(30, s.Cash);
            Assert.AreEqual(DeviceStatus.Cracked, s.Device(id).Status);
            Assert.IsFalse(Host.WinCrack(s, 0, id), "a stale win pays nothing");
            Assert.AreEqual(30, s.Cash);
        }

        [Test]
        public void Fail_KeepsTheDevice_AndMakesItEasier()
        {
            var s = Start();
            int id = Host.StartCrack(s, 0);
            var d = s.Device(id);
            float before = Host.CrackDifficulty(s, d);
            Host.FailCrack(s, 0, id);
            Assert.AreEqual(DeviceStatus.Cracking, d.Status);
            Assert.AreEqual(0, d.CrackedBy);
            Assert.Less(Host.CrackDifficulty(s, d), before);
            for (int i = 0; i < 20; i++) Host.FailCrack(s, 0, id);
            Assert.AreEqual(1f * s.Rules.MinEase, Host.CrackDifficulty(s, d), 1e-4f, "never below the floor");
        }

        [Test]
        public void Laptop_AndThaw_MakeItEasier()
        {
            var s = Start();
            var d = s.Devices[1];
            float plain = Host.CrackDifficulty(s, d);
            Assert.AreEqual(1.5f, plain, 1e-4f);
            s.Owned[Laptop] = true;
            float laptop = Host.CrackDifficulty(s, d);
            Assert.Less(laptop, plain);
            d.Thawed = true;
            Assert.Less(Host.CrackDifficulty(s, d), laptop);
        }

        [Test]
        public void Leaving_OrTravel_ReturnsTheDeviceToWaiting()
        {
            var s = Start();
            int id = Host.StartCrack(s, 1);
            Host.RemovePlayer(s, 1);
            Assert.AreEqual(DeviceStatus.Queued, s.Device(id).Status);
            Assert.AreEqual(-1, s.Device(id).CrackedBy);

            id = Host.StartCrack(s, 0);
            Host.StartDistrict(s, 1);
            Assert.AreEqual(DeviceStatus.Queued, s.Device(id).Status);
            Assert.AreEqual(-1, s.Device(id).CrackedBy);
        }

        [Test]
        public void Stop_ReturnsTheDevice()
        {
            var s = Start();
            int id = Host.StartCrack(s, 0);
            Host.StopCrack(s, 0);
            Assert.AreEqual(DeviceStatus.Queued, s.Device(id).Status);
            Assert.AreEqual(-1, s.Device(id).CrackedBy);
            Assert.GreaterOrEqual(Host.StartCrack(s, 1), 0, "the slot is free again");
        }

        [Test]
        public void Loading_ACrackingDevice_PutsItBackInTheQueue()
        {
            var s = Start();
            s.Devices[0].Status = DeviceStatus.Cracking; // an old save made mid-countdown: nobody is cracking it
            s.Devices[0].CrackedBy = -1;
            Host.AfterLoad(s);
            Assert.AreEqual(DeviceStatus.Queued, s.Devices[0].Status);
            Assert.AreEqual(-1, s.Devices[0].CrackedBy);
            Assert.GreaterOrEqual(Host.StartCrack(s, 0), 0, "the phone's one slot is free");
        }

        [Test]
        public void CanStartCrack_SaysWhatStartCrackWillDo()
        {
            var s = Start(devices: 1);
            Assert.IsTrue(Host.CanStartCrack(s, 0));
            Host.StartCrack(s, 0);
            Assert.IsFalse(Host.CanStartCrack(s, 1), "no device waits and the slot is taken");
            Host.StopCrack(s, 0);
            s.Players[1].FrozenLeft = 1f;
            Assert.IsFalse(Host.CanStartCrack(s, 1));
            Assert.IsTrue(Host.CanStartCrack(s, 0));
        }
    }
}
