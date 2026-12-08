using Core;
using NUnit.Framework;

namespace Core.Tests
{
    /// <summary>The snow drone: clears snow near its owner by itself, then lands. It never marks buried devices.</summary>
    public class SnowDroneTests
    {
        const int DroneTool = 1;

        static GameState Start(int players = 1, byte depth = 2)
        {
            var c = new Content();
            c.Tools.Add(new ToolSpec { Id = 0, Name = "Hands", Behaviour = ToolBehaviour.Dig, Shape = ToolShape.Single, StartOwned = true });
            c.Tools.Add(new ToolSpec { Id = DroneTool, Name = "Drone", Behaviour = ToolBehaviour.Drone, Cooldown = 30f, StartOwned = true });
            var d = new DistrictSpec { Index = 0, Width = 12, Height = 12, VanX = 1.5f, VanY = 1.5f };
            int n = 144;
            d.StartDepth = new byte[n]; d.Solid = new bool[n]; d.Protected = new bool[n]; d.Street = new bool[n]; d.IceBlock = new bool[n];
            for (int i = 0; i < n; i++) d.StartDepth[i] = depth;
            c.Districts.Add(d);
            var s = new GameState(c);
            Host.StartDistrict(s, 0);
            for (int i = 0; i < players; i++)
            {
                Host.AddPlayer(s, i, "P" + i);
                Host.SetPosition(s, i, 3.5f + i * 5, 6.5f);
                Host.SelectTool(s, i, DroneTool);
            }
            return s;
        }

        static void Run(GameState s, float seconds)
        {
            for (float t = 0; t < seconds; t += 0.05f) Host.Tick(s, 0.05f);
        }

        static int SnowNear(GameState s, float x, float y, float r)
        {
            int sum = 0;
            for (int ty = 0; ty < s.Grid.Height; ty++)
                for (int tx = 0; tx < s.Grid.Width; tx++)
                {
                    float dx = tx + 0.5f - x, dy = ty + 0.5f - y;
                    if (dx * dx + dy * dy <= r * r) sum += s.Grid.Get(tx, ty);
                }
            return sum;
        }

        [Test]
        public void Drone_ClearsSnowNearItsOwner_ThenLands()
        {
            var s = Start();
            int before = SnowNear(s, 3.5f, 6.5f, s.Rules.DroneLeash);
            Assert.IsTrue(Host.UseTool(s, 0, 4f, 6.5f));
            Assert.AreEqual(1, s.Drones.Count);

            Run(s, s.Rules.DroneSeconds - 1f);
            int after = SnowNear(s, 3.5f, 6.5f, s.Rules.DroneLeash);
            Assert.Less(after, before - 10, "it cleared several layers by itself");

            Run(s, 2f);
            Assert.AreEqual(0, s.Drones.Count, "it lands when its time is up");
        }

        [Test]
        public void OneDronePerPlayer_AndCooldownAfter()
        {
            var s = Start();
            Assert.IsTrue(Host.UseTool(s, 0, 4f, 6.5f));
            Assert.IsFalse(Host.UseTool(s, 0, 4f, 6.5f), "cooldown");
            s.Players[0].ToolReadyAt.Clear();
            Assert.IsFalse(Host.UseTool(s, 0, 4f, 6.5f), "already flying");
            Assert.AreEqual(1, s.Drones.Count);
        }

        [Test]
        public void FourPlayers_EachFlyTheirOwn()
        {
            var s = Start(players: 2);
            Host.AddPlayer(s, 2, "P2"); Host.SetPosition(s, 2, 3.5f, 2.5f); Host.SelectTool(s, 2, DroneTool);
            Host.AddPlayer(s, 3, "P3"); Host.SetPosition(s, 3, 8.5f, 2.5f); Host.SelectTool(s, 3, DroneTool);
            for (int i = 0; i < 4; i++) Assert.IsTrue(Host.UseTool(s, i, s.Players[i].X + 1, s.Players[i].Y));
            Assert.AreEqual(4, s.Drones.Count);
            Run(s, 3f);
            foreach (var d in s.Drones)
            {
                var o = s.Players[d.Owner];
                float dx = d.X - o.X, dy = d.Y - o.Y;
                Assert.LessOrEqual(dx * dx + dy * dy, (s.Rules.DroneLeash + 1) * (s.Rules.DroneLeash + 1), "stays near its owner");
            }
        }

        [Test]
        public void OwnerLeaving_LandsTheDrone()
        {
            var s = Start(players: 2);
            Host.UseTool(s, 1, 9f, 6.5f);
            Host.RemovePlayer(s, 1);
            Run(s, 0.1f);
            Assert.AreEqual(0, s.Drones.Count);
        }

        [Test]
        public void NoSnowLeft_FliesBackToItsOwner()
        {
            var s = Start(depth: 0);
            Host.UseTool(s, 0, 4f, 6.5f);
            Host.SetPosition(s, 0, 8.5f, 8.5f);
            Run(s, 4f);
            Assert.AreEqual(8.5f, s.Drones[0].X, 0.01f);
            Assert.AreEqual(8.5f, s.Drones[0].Y, 0.01f);
        }
    }
}
