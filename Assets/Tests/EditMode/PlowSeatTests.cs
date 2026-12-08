using Core;
using NUnit.Framework;

namespace Core.Tests
{
    /// <summary>The plow truck's passenger seat.</summary>
    public class PlowSeatTests
    {
        static GameState Start()
        {
            var c = new Content();
            c.Tools.Add(new ToolSpec { Id = 0, Name = "Hands", Behaviour = ToolBehaviour.Dig, Shape = ToolShape.Single, StartOwned = true });
            c.Tools.Add(new ToolSpec { Id = 1, Name = "Plow", Behaviour = ToolBehaviour.Plow, Shape = ToolShape.Wide, StartOwned = true });
            var d = new DistrictSpec { Index = 0, Width = 10, Height = 4, VanX = 1.5f, VanY = 1.5f };
            int n = 40;
            d.StartDepth = new byte[n]; d.Solid = new bool[n]; d.Protected = new bool[n]; d.Street = new bool[n]; d.IceBlock = new bool[n];
            c.Districts.Add(d);
            var s = new GameState(c);
            Host.StartDistrict(s, 0);
            for (int i = 0; i < 3; i++) Host.AddPlayer(s, i, "P" + i);
            Host.SetPosition(s, 0, 5f, 2f);
            Host.SetPosition(s, 1, 6f, 2f);
            Host.SetPosition(s, 2, 5f, 3f);
            Host.SelectTool(s, 0, 1); // player 0 drives the plow truck
            return s;
        }

        [Test]
        public void Passenger_ClimbsIn_RidesAlong_AndGetsOut()
        {
            var s = Start();
            Assert.IsTrue(s.Players[0].Driving);
            Assert.IsTrue(Host.Board(s, 1));
            Assert.AreEqual(0, s.Players[1].RidingWith);

            Host.SetPosition(s, 1, 9f, 1f); // the passenger's own movement is ignored
            Host.SetPosition(s, 0, 3f, 1f); // the truck drives
            Assert.AreEqual(3f, s.Players[1].X);
            Assert.AreEqual(1f, s.Players[1].Y);

            Assert.IsTrue(Host.Board(s, 1));
            Assert.AreEqual(-1, s.Players[1].RidingWith);
            Host.SetPosition(s, 1, 6f, 2f);
            Assert.AreEqual(6f, s.Players[1].X, "walks again on foot");
        }

        [Test]
        public void OneSeatOnly_AndNotFromFarAway()
        {
            var s = Start();
            Host.SetPosition(s, 2, 9f, 3f);
            Assert.IsFalse(Host.Board(s, 2), "too far");
            Assert.IsTrue(Host.Board(s, 1));
            Host.SetPosition(s, 2, 5f, 3f);
            Assert.IsFalse(Host.Board(s, 2), "the seat is taken");
            Assert.IsFalse(Host.Board(s, 0) && s.Players[0].RidingWith >= 0, "the driver cannot ride their own truck");
        }

        [Test]
        public void PuttingTheTruckAway_OrLeaving_LetsThePassengerOut()
        {
            var s = Start();
            Host.Board(s, 1);
            Host.SelectTool(s, 0, 0);
            Assert.AreEqual(-1, s.Players[1].RidingWith);

            Host.SelectTool(s, 0, 1);
            Host.Board(s, 1);
            Host.RemovePlayer(s, 0);
            Assert.AreEqual(-1, s.Players[1].RidingWith);
        }

        [Test]
        public void Passenger_CannotStartDriving_WhileRiding()
        {
            var s = Start();
            Host.Board(s, 1);
            Host.SelectTool(s, 1, 1);
            Assert.IsFalse(s.Players[1].Driving);
        }
    }
}
