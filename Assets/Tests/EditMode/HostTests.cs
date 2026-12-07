using System.Collections.Generic;
using Core;
using NUnit.Framework;

namespace Core.Tests
{
    public class HostTests
    {
        static Content MakeContent()
        {
            var c = new Content();
            c.Tools.Add(new ToolSpec { Id = 0, Name = "Dustpan", Behaviour = ToolBehaviour.Dig, Shape = ToolShape.Single, DepthPerHit = 1, Cooldown = 0.25f, StartOwned = true });
            c.Tools.Add(new ToolSpec { Id = 1, Name = "Shovel", Behaviour = ToolBehaviour.Dig, Shape = ToolShape.Single, DepthPerHit = 2, Cooldown = 0.4f, Price = 60 });
            c.Tools.Add(new ToolSpec { Id = 2, Name = "Phone", Behaviour = ToolBehaviour.Cracker, CrackSlots = 1, CrackSeconds = 20, StartOwned = true });
            c.Tools.Add(new ToolSpec { Id = 3, Name = "Blower", Behaviour = ToolBehaviour.Blower, Shape = ToolShape.Single, DepthPerHit = 1, MovesSnow = true, ThrowDistance = 4, Price = 400 });
            c.Devices.Add(new DeviceSpec { Id = 0, Name = "Phone", Cash = 30, Data = 5 });
            var d = new DistrictSpec { Index = 0, Width = 8, Height = 8, KeysNeeded = 1, VanX = 1, VanY = 1, GateX = 7, GateY = 7 };
            int n = 64;
            d.StartDepth = new byte[n]; d.Solid = new bool[n]; d.Protected = new bool[n]; d.Street = new bool[n];
            for (int i = 0; i < n; i++) d.StartDepth[i] = 2;
            d.StartDepth[1 * 8 + 1] = 0; // van tile
            d.Devices.Add(new DeviceSpawn { Spec = 0, X = 2, Y = 1, IsKey = true, File = 0 });
            c.Districts.Add(d);
            c.Districts.Add(new DistrictSpec { Index = 1, Width = 4, Height = 4, StartDepth = new byte[16], Solid = new bool[16], Protected = new bool[16], Street = new bool[16] });
            c.FileCount = 1;
            return c;
        }

        static GameState Start()
        {
            var s = new GameState(MakeContent());
            Host.StartDistrict(s, 0);
            Host.AddPlayer(s, 0, "A");
            Host.SetPosition(s, 0, 1.5f, 1.5f);
            return s;
        }

        [Test]
        public void Dig_LowersSnowAndRevealsDevice()
        {
            var s = Start();
            Assert.AreEqual(DeviceStatus.Buried, s.Devices[0].Status);
            Assert.IsTrue(Host.UseTool(s, 0, 2.5f, 1.5f));
            Assert.AreEqual(1, s.Grid.Get(2, 1));
            Assert.IsFalse(Host.UseTool(s, 0, 2.5f, 1.5f), "cooldown");
            Host.Tick(s, 0.3f);
            Assert.IsTrue(Host.UseTool(s, 0, 2.5f, 1.5f));
            Assert.AreEqual(0, s.Grid.Get(2, 1));
            Assert.AreEqual(DeviceStatus.Loose, s.Devices[0].Status);
        }

        [Test]
        public void FullLoop_PickupDepositCrackPaysAndOpensGate()
        {
            var s = Start();
            s.Grid.Lower(2, 1, 4);
            Host.UseTool(s, 0, 2.5f, 1.5f); // reveal check runs on use
            Assert.AreEqual(DeviceStatus.Loose, s.Devices[0].Status);
            Host.SetPosition(s, 0, 2.2f, 1.5f);
            Assert.IsTrue(Host.Pickup(s, 0));
            Assert.AreEqual(DeviceStatus.Carried, s.Devices[0].Status);
            Host.SetPosition(s, 0, 1.2f, 1.2f);
            Assert.IsTrue(Host.Deposit(s, 0));
            Host.Tick(s, 0.1f);
            Assert.AreEqual(DeviceStatus.Cracking, s.Devices[0].Status);
            for (int i = 0; i < 25; i++) Host.Tick(s, 1f);
            Assert.AreEqual(DeviceStatus.Cracked, s.Devices[0].Status);
            Assert.AreEqual(30, s.Cash);
            Assert.AreEqual(5, s.Data);
            Assert.IsTrue(s.GateOpen);
            Assert.IsTrue(s.FilesUnlocked[0]);
        }

        [Test]
        public void Buy_SpendsCashOnce()
        {
            var s = Start();
            Assert.IsFalse(Host.Buy(s, 1));
            s.Cash = 100;
            Assert.IsTrue(Host.Buy(s, 1));
            Assert.AreEqual(40, s.Cash);
            Assert.IsFalse(Host.Buy(s, 1));
            Assert.IsTrue(Host.SelectTool(s, 0, 1));
            Host.UseTool(s, 0, 2.5f, 1.5f);
            Assert.AreEqual(0, s.Grid.Get(2, 1));
        }

        [Test]
        public void Blower_ThrowsSnowAndReSnowIsCapped()
        {
            var s = Start();
            s.Owned[3] = true;
            Host.SelectTool(s, 0, 3);
            s.Grid.Lower(6, 1, 4);
            Host.UseTool(s, 0, 2.5f, 1.5f);
            Assert.AreEqual(1, s.Grid.Get(2, 1));
            Assert.AreEqual(1, s.Grid.Get(6, 1));
        }

        [Test]
        public void ClearedShare_ReachesOneAndPaysBonusOnce()
        {
            var s = Start();
            for (int i = 0; i < s.Grid.Count; i++) s.Grid.SetDepth(i, 0);
            s.Grid.SetDepth(2, 1);
            Assert.Less(s.Grid.ClearedShare, 1f);
            Host.SetPosition(s, 0, 2.5f, 1.5f);
            Host.UseTool(s, 0, 2.5f, 0.5f);
            Assert.AreEqual(1f, s.Grid.ClearedShare, 0.0001f);
            Assert.AreEqual(s.Rules.ClearBonusCash, s.Cash);
        }

        [Test]
        public void Snowball_DropsCarriedDevice()
        {
            var s = Start();
            Host.AddPlayer(s, 1, "B");
            s.Grid.Lower(2, 1, 4);
            Host.UseTool(s, 0, 2.5f, 1.5f);
            Host.SetPosition(s, 1, 2.3f, 1.5f);
            Assert.IsTrue(Host.Pickup(s, 1));
            Host.SetPosition(s, 0, 1.5f, 3.5f);
            Assert.IsTrue(Host.Prank(s, 0, PrankKind.Snowball, 1));
            Assert.AreEqual(DeviceStatus.Loose, s.Devices[0].Status);
            Assert.IsFalse(Host.Prank(s, 0, PrankKind.Snowball, 1), "cooldown");
            s.PranksOn = false;
            Host.Tick(s, 2f);
            Assert.IsFalse(Host.Prank(s, 0, PrankKind.Snowball, 1), "pranks off");
        }

        [Test]
        public void Shapes_WideHitsThreeTilesPerRow()
        {
            var list = new List<GridPos>();
            ToolShapes.Tiles(ToolShape.Wide, new GridPos(5, 5), 1, 0, 2, list);
            Assert.AreEqual(6, list.Count);
            Assert.Contains(new GridPos(6, 6), list);
        }

        [Test]
        public void Travel_NeedsOpenGateAndMovesDistrict()
        {
            var s = Start();
            Host.SetPosition(s, 0, 7f, 7f);
            Assert.IsFalse(Host.Travel(s, 0));
            s.GateOpen = true;
            Assert.IsTrue(Host.Travel(s, 0));
            Assert.AreEqual(1, s.District);
        }
    }
}
