using Core;
using NUnit.Framework;

namespace Core.Tests
{
    /// <summary>Valuables, pockets, the bank and paying in the shop.</summary>
    public class LootAndBankTests
    {
        static GameState Start()
        {
            var c = new Content();
            c.Tools.Add(new ToolSpec { Id = 0, Name = "Hands", Behaviour = ToolBehaviour.Dig, Shape = ToolShape.Single, DepthPerHit = 1, Cooldown = 0.1f, StartOwned = true });
            c.Tools.Add(new ToolSpec { Id = 1, Name = "Shovel", Behaviour = ToolBehaviour.Dig, Shape = ToolShape.Single, DepthPerHit = 2, Price = 50, Currency = Currency.Cash });
            c.Loot.Add(new LootSpec { Id = 0, Name = "Coin", Value = 5 });
            c.Loot.Add(new LootSpec { Id = 1, Name = "Ring", Value = 40 });
            var d = new DistrictSpec { Index = 0, Width = 10, Height = 4, VanX = 1.5f, VanY = 1.5f, HasBank = true, BankX = 8.5f, BankY = 1.5f, HasShop = true, ShopX = 8.5f, ShopY = 3.5f };
            int n = 40;
            d.StartDepth = new byte[n]; d.Solid = new bool[n]; d.Protected = new bool[n]; d.Street = new bool[n]; d.IceBlock = new bool[n];
            d.StartDepth[1 * 10 + 5] = 3; // the ring at (5,1) is buried deep
            d.StartDepth[1 * 10 + 3] = 1; // the coin at (3,1) is under one layer
            d.Loot.Add(new LootSpawn { Kind = 0, X = 3, Y = 1 });
            d.Loot.Add(new LootSpawn { Kind = 1, X = 5, Y = 1 });
            c.Districts.Add(d);
            var s = new GameState(c);
            Host.StartDistrict(s, 0);
            Host.AddPlayer(s, 0, "A");
            Host.AddPlayer(s, 1, "B");
            return s;
        }

        [Test]
        public void WalkingOverAValuable_PutsItInThatPlayersPocket()
        {
            var s = Start();
            s.Grid.Lower(3, 1, 1);
            Host.SetPosition(s, 0, 3.5f, 1.3f);
            Host.Tick(s, 0.1f);
            Assert.AreEqual(5, s.Players[0].Pocket);
            Assert.AreEqual(0, s.Players[1].Pocket);
            Assert.AreEqual(0, s.Cash, "not in the bank yet");
            Assert.IsTrue(s.Loot[0].Taken);
            Host.Tick(s, 0.1f);
            Assert.AreEqual(5, s.Players[0].Pocket, "only once");
        }

        [Test]
        public void Valuable_ComesOutOnlyWhenItsTileIsDugClear()
        {
            var s = Start();
            Host.SetPosition(s, 0, 3.5f, 1.3f);
            Host.Tick(s, 0.1f);
            Assert.AreEqual(0, s.Players[0].Pocket, "one layer is wadeable, but the coin is still under it");
            Host.SetPosition(s, 0, 5.5f, 1.3f);
            s.Grid.Lower(5, 1, 2);
            Host.Tick(s, 0.1f);
            Assert.AreEqual(0, s.Players[0].Pocket, "still one layer left");
            s.Grid.Lower(5, 1, 1);
            Host.Tick(s, 0.1f);
            Assert.AreEqual(40, s.Players[0].Pocket);
        }

        [Test]
        public void Bank_MovesThePocketToTheCrew_OnlyNearTheBank()
        {
            var s = Start();
            s.Players[0].Pocket = 30;
            Host.SetPosition(s, 0, 4.5f, 1.5f);
            Assert.IsFalse(Host.Bank(s, 0), "too far");
            Host.SetPosition(s, 0, 8.5f, 1.2f);
            Assert.AreEqual(Host.Station.Bank, Host.NearestStation(s, s.Players[0]));
            Assert.IsTrue(Host.Bank(s, 0));
            Assert.AreEqual(30, s.Cash);
            Assert.AreEqual(0, s.Players[0].Pocket);
        }

        [Test]
        public void Buying_UsesOwnPocketThenBank_NeverAnotherPlayersPocket()
        {
            var s = Start();
            s.Players[0].Pocket = 20;
            s.Players[1].Pocket = 100;
            s.Cash = 20;
            Assert.IsFalse(Host.Buy(s, 0, 1), "20 pocket + 20 bank is not 50");
            s.Cash = 40;
            Assert.IsTrue(Host.Buy(s, 0, 1));
            Assert.AreEqual(0, s.Players[0].Pocket);
            Assert.AreEqual(10, s.Cash);
            Assert.AreEqual(100, s.Players[1].Pocket);
        }

        [Test]
        public void LeavingTheGame_BanksThePocket()
        {
            var s = Start();
            s.Players[1].Pocket = 25;
            Host.RemovePlayer(s, 1);
            Assert.AreEqual(25, s.Cash);
        }
    }
}
