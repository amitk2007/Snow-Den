using Core;
using NUnit.Framework;

namespace Core.Tests
{
    /// <summary>The bugs found by the recorded playtest (docs/PLAYTEST_REPORT.md), each kept fixed.</summary>
    public class PlaytestBugTests
    {
        static Content MakeContent()
        {
            var c = new Content();
            c.Tools.Add(new ToolSpec { Id = 0, Name = "Dustpan", Behaviour = ToolBehaviour.Dig, Shape = ToolShape.Single, DepthPerHit = 1, Cooldown = 0.1f, StartOwned = true });
            c.Tools.Add(new ToolSpec { Id = 1, Name = "Shovel", Behaviour = ToolBehaviour.Dig, Shape = ToolShape.Single, DepthPerHit = 2, Cooldown = 0.1f, Price = 50 });
            c.Tools.Add(new ToolSpec { Id = 2, Name = "Sled", Behaviour = ToolBehaviour.Sled, Price = 50 });
            c.Tools.Add(new ToolSpec { Id = 3, Name = "Plow", Behaviour = ToolBehaviour.Plow, Shape = ToolShape.Single, DepthPerHit = 2, Cooldown = 0.1f, Price = 50 });
            c.Tools.Add(new ToolSpec { Id = 4, Name = "Salt", Behaviour = ToolBehaviour.Salt, Shape = ToolShape.Single, Cooldown = 0.1f, TwoHanded = true, Price = 50 });
            c.Devices.Add(new DeviceSpec { Id = 0, Name = "Tablet", Cash = 30, Data = 5 });
            var d = new DistrictSpec
            {
                Index = 0, Width = 12, Height = 6, KeysNeeded = 1, VanX = 2.5f, VanY = 2.5f, GateX = 11, GateY = 5,
                HasBank = true, BankX = 4.5f, BankY = 3.5f, HasShop = true, ShopX = 6.5f, ShopY = 3.5f,
            };
            int n = 72;
            d.StartDepth = new byte[n]; d.Solid = new bool[n]; d.Protected = new bool[n]; d.Street = new bool[n]; d.IceBlock = new bool[n];
            d.Devices.Add(new DeviceSpawn { Spec = 0, X = 9, Y = 1, IsKey = false, File = 0 });
            d.Devices.Add(new DeviceSpawn { Spec = 0, X = 10, Y = 1, IsKey = false, File = 0 });
            c.Districts.Add(d);
            var d2 = new DistrictSpec { Index = 1, Width = 12, Height = 6, VanX = 2.5f, VanY = 2.5f, HasBank = true, BankX = 4.5f, BankY = 3.5f, HasShop = true, ShopX = 6.5f, ShopY = 3.5f };
            d2.StartDepth = new byte[n]; d2.Solid = new bool[n]; d2.Protected = new bool[n]; d2.Street = new bool[n]; d2.IceBlock = new bool[n];
            c.Districts.Add(d2);
            c.FileCount = 1;
            return c;
        }

        static GameState Start()
        {
            var s = new GameState(MakeContent());
            Host.StartDistrict(s, 0);
            Host.AddPlayer(s, 0, "A");
            return s;
        }

        [Test]
        public void Travel_FoundDeviceLeftOnTheGround_GoesToTheVan()
        {
            var s = Start();
            Assert.AreEqual(DeviceStatus.Loose, s.Devices[0].Status, "no snow on it: found");
            Host.StartDistrict(s, 1);
            Assert.AreEqual(2, s.Devices.Count, "nothing found is lost");
            foreach (var d in s.Devices) Assert.AreEqual(DeviceStatus.Queued, d.Status);
        }

        [Test]
        public void Travel_PutsThePlayerAtTheNewStartSpot()
        {
            var s = Start();
            Host.SetPosition(s, 0, 10.5f, 4.5f);
            Host.StartDistrict(s, 1);
            Host.SpawnPoint(s.DistrictSpec, 0, out float x, out float y);
            Assert.AreEqual(x, s.Players[0].X, 1e-4f);
            Assert.AreEqual(y, s.Players[0].Y, 1e-4f);
        }

        [Test]
        public void E_AtTheShopDoor_OpensTheShop_EvenWithTheVanCloser()
        {
            var s = Start();
            var p = s.Players[0];
            // 1.2 from the shop spot, 1.0 from a van spot moved close: the shop still wins at its own door.
            s.DistrictSpec.VanX = 6.5f; s.DistrictSpec.VanY = 1.3f;
            Host.SetPosition(s, 0, 6.5f, 2.3f);
            Assert.AreEqual(Host.Station.Shop, Host.NearestStation(s, p));
            Host.SetPosition(s, 0, 6.5f, 0.5f);
            Assert.AreEqual(Host.Station.Van, Host.NearestStation(s, p), "away from the door the van is used");
        }

        [Test]
        public void Sled_CarriesFour_NotFive()
        {
            var s = Start();
            Assert.AreEqual(s.Rules.HandCapacity, s.CarryCapacity);
            s.Owned[2] = true;
            Assert.AreEqual(s.Rules.SledCapacity, s.CarryCapacity);
        }

        [Test]
        public void Buying_ANewSnowTool_PutsItInTheBuyersHands_ButNotThePlowTruck()
        {
            var s = Start();
            s.Cash = 500;
            Assert.IsTrue(Host.Buy(s, 0, 1));
            Assert.AreEqual(1, s.Players[0].Tool);
            Assert.IsTrue(Host.Buy(s, 0, 3));
            Assert.AreEqual(1, s.Players[0].Tool, "taking out the truck starts driving: left to the player");
            Assert.IsFalse(s.Players[0].Driving);
            Assert.IsTrue(Host.Buy(s, 0, 2));
            Assert.AreEqual(1, s.Players[0].Tool, "the sled is not a hand tool");
        }

        [Test]
        public void HandsFull_OnlyWithADeviceAndNoSled()
        {
            var s = Start();
            var p = s.Players[0];
            Assert.IsFalse(Host.HandsFull(s, p));
            Host.SetPosition(s, 0, 9.5f, 1.5f);
            Assert.IsTrue(Host.Pickup(s, 0));
            Assert.IsTrue(Host.HandsFull(s, p));
            s.Owned[2] = true;
            Assert.IsFalse(Host.HandsFull(s, p));
        }

        [Test]
        public void Corridor_WalkingIn_HighUp_SteersRoundTheWallInsteadOfStopping()
        {
            // Row 1 is a corridor; row 2 is a wall of deep snow except above x = 0..1, where the walk comes from.
            var s = Start();
            var g = s.Grid;
            for (int x = 2; x < 12; x++) g.Raise(x, 2, 3, 4);
            const float r = 0.25f, gap = 0f;
            // Feet high in the row, poking 0.15 into row 2: a step right into the corridor is blocked...
            Assert.IsTrue(g.BlocksMove(2.05f, 1.9f, r, 1.95f, 1.9f, 1, gap));
            // ...but a small shift down lets it through, and the grid says which way.
            float nudge = g.NudgeAround(1.95f, 1.9f, r, 0.1f, 0f, 1, gap, 0.3f);
            Assert.Less(nudge, 0f);
            Assert.IsFalse(g.BlocksMove(2.05f, 1.9f + nudge, r, 1.95f, 1.9f + nudge, 1, gap));
            // A real wall straight ahead is not steered round.
            for (int y = 0; y < 6; y++) g.Raise(5, y, 3, 4);
            Assert.AreEqual(0f, g.NudgeAround(4.7f, 1.5f, r, 0.1f, 0f, 1, gap, 0.3f));
        }
    }
}
