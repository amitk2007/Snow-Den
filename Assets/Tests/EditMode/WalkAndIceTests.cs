using Core;
using NUnit.Framework;

namespace Core.Tests
{
    /// <summary>Deep snow as walls, boots, and ice blocks.</summary>
    public class WalkAndIceTests
    {
        static Content MakeContent()
        {
            var c = new Content();
            c.Rules.BaseWadeDepth = 1;
            c.Rules.IceBlockHits = 3;
            c.Tools.Add(new ToolSpec { Id = 0, Name = "Shovel", Behaviour = ToolBehaviour.Dig, Shape = ToolShape.Single, DepthPerHit = 2, Cooldown = 0.1f, StartOwned = true });
            c.Tools.Add(new ToolSpec { Id = 1, Name = "Tall boots", Behaviour = ToolBehaviour.Boots, WadeDepth = 2, Price = 100 });
            c.Tools.Add(new ToolSpec { Id = 2, Name = "Snowshoes", Behaviour = ToolBehaviour.Boots, WadeDepth = 3, Price = 500 });
            c.Tools.Add(new ToolSpec { Id = 3, Name = "Flame", Behaviour = ToolBehaviour.Flame, Shape = ToolShape.Single, DepthPerHit = 4, Cooldown = 0.1f });
            c.Tools.Add(new ToolSpec { Id = 4, Name = "Blower", Behaviour = ToolBehaviour.Blower, Shape = ToolShape.Single, DepthPerHit = 2, Cooldown = 0.1f });
            var d = new DistrictSpec { Index = 0, Width = 6, Height = 3, VanX = 0, VanY = 0 };
            int n = 18;
            d.StartDepth = new byte[n]; d.Solid = new bool[n]; d.Protected = new bool[n]; d.Street = new bool[n]; d.IceBlock = new bool[n];
            // Row 1, x = 0..5: clear, depth 1, depth 2, depth 3, ice block, depth 4.
            d.StartDepth[6 + 1] = 1; d.StartDepth[6 + 2] = 2; d.StartDepth[6 + 3] = 3; d.StartDepth[6 + 5] = 4;
            d.IceBlock[6 + 4] = true;
            c.Districts.Add(d);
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
        public void WithoutBoots_OnlyShallowSnowIsWalkable()
        {
            var s = Start();
            Assert.AreEqual(1, s.WadeDepth);
            Assert.IsTrue(s.Grid.CanWalk(0, 1, s.WadeDepth));
            Assert.IsTrue(s.Grid.CanWalk(1, 1, s.WadeDepth));
            Assert.IsFalse(s.Grid.CanWalk(2, 1, s.WadeDepth));
            Assert.IsFalse(s.Grid.CanWalk(4, 1, s.WadeDepth), "ice block");
            Assert.IsFalse(s.Grid.CanWalk(-1, 1, s.WadeDepth), "outside the map");
        }

        [Test]
        public void Boots_RaiseTheWadeDepth_IceBlocksStillBlock()
        {
            var s = Start();
            s.Owned[1] = true;
            Assert.AreEqual(2, s.WadeDepth);
            s.Owned[2] = true;
            Assert.AreEqual(3, s.WadeDepth);
            Assert.IsTrue(s.Grid.CanWalk(3, 1, s.WadeDepth));
            Assert.IsFalse(s.Grid.CanWalk(4, 1, s.WadeDepth));
            Assert.IsFalse(s.Grid.CanWalk(5, 1, s.WadeDepth));
        }

        [Test]
        public void BlocksMove_StopsWalkingIn_ButLetsYouWalkOut()
        {
            var s = Start();
            var g = s.Grid;
            // Standing on the depth-1 tile, stepping right into depth 2: blocked.
            Assert.IsTrue(g.BlocksMove(1.8f, 1.5f, 0.25f, 1.5f, 1.5f, 1));
            // Moving within the depth-1 tile: fine.
            Assert.IsFalse(g.BlocksMove(1.6f, 1.5f, 0.25f, 1.5f, 1.5f, 1));
            // Snow landed on the player at depth 2: they can walk out of it to the left.
            Assert.IsFalse(g.BlocksMove(2.3f, 1.5f, 0.25f, 2.5f, 1.5f, 1));
        }

        [Test]
        public void IceBlock_TakesOneHitPerHit_ThenBreaks()
        {
            var s = Start();
            Host.SetPosition(s, 0, 3.5f, 1.5f);
            Assert.AreEqual(3, s.Grid.BlockAt(4, 1));
            for (int hit = 1; hit <= 3; hit++)
            {
                Assert.IsTrue(Host.UseTool(s, 0, 4.5f, 1.5f));
                Assert.AreEqual(3 - hit, s.Grid.BlockAt(4, 1), "the shovel's depth per hit does not matter on ice");
                Host.Tick(s, 0.2f);
            }
            Assert.IsTrue(s.Grid.CanWalk(4, 1, 1));
        }

        [Test]
        public void IceBlock_FlameMeltsAtOnce_BlowerDoesNothing()
        {
            var s = Start();
            s.Owned[3] = true;
            s.Owned[4] = true;
            Host.SetPosition(s, 0, 3.5f, 1.5f);
            Host.SelectTool(s, 0, 4);
            Host.UseTool(s, 0, 4.5f, 1.5f);
            Assert.AreEqual(3, s.Grid.BlockAt(4, 1));
            Host.SelectTool(s, 0, 3);
            Host.UseTool(s, 0, 4.5f, 1.5f);
            Assert.AreEqual(0, s.Grid.BlockAt(4, 1));
        }

        [Test]
        public void Tools_OnlyReachTheTileInFront()
        {
            var s = Start();
            Host.SetPosition(s, 0, 1.5f, 1.05f);
            // Aiming two tiles to the right still digs only the tile next to the player.
            Assert.IsTrue(Host.UseTool(s, 0, 3.5f, 1.2f));
            Assert.AreEqual(0, s.Grid.Get(2, 1));
            Assert.AreEqual(3, s.Grid.Get(3, 1));
        }

        [Test]
        public void BlocksMove_RaisedTopStopsFeetBeforeTheTile()
        {
            var s = Start();
            var g = s.Grid;
            // Tile (2,1) is depth 2. A body above it walking down stops a gap before its top edge.
            Assert.IsFalse(g.BlocksMove(2.5f, 2.6f, 0.25f, 2.5f, 2.7f, 1, 0.25f));
            Assert.IsTrue(g.BlocksMove(2.5f, 2.45f, 0.25f, 2.5f, 2.6f, 1, 0.25f));
            Assert.IsFalse(g.BlocksMove(2.5f, 2.45f, 0.25f, 2.5f, 2.6f, 1, 0f));
        }

        [Test]
        public void IceBlock_CountsTowardsCleared_AndTakesNoSnow()
        {
            var s = Start();
            var g = s.Grid;
            Assert.AreEqual(5, g.SnowyAtStart);
            Assert.AreEqual(0, g.Raise(4, 1, 2, 4));
            g.Chip(4, 1, 99);
            Assert.AreEqual(1f / 5f, g.ClearedShare, 1e-4);
        }

        [Test]
        public void Packed_RoundTripsDepthBlockIceSalt()
        {
            var s = Start();
            var g = s.Grid;
            int block = g.Index(4, 1), deep = g.Index(5, 1);
            g.SetSalt(deep, true);
            var copy = new SnowGrid(6, 3, 4);
            copy.SetPacked(block, g.Packed(block));
            copy.SetPacked(deep, g.Packed(deep));
            Assert.AreEqual(3, copy.BlockAt(block));
            Assert.AreEqual(4, copy.Get(deep));
            Assert.IsTrue(copy.IsSalted(deep));
        }

        [Test]
        public void Checksum_MatchesForEqualGrids_ChangesWithOneTile()
        {
            var a = new SnowGrid(6, 3, 4);
            var b = new SnowGrid(6, 3, 4);
            for (int i = 0; i < a.Count; i++) { a.SetPacked(i, 3); b.SetPacked(i, 3); }
            Assert.AreEqual(a.Checksum(), b.Checksum());
            b.SetPacked(7, 2);
            Assert.AreNotEqual(a.Checksum(), b.Checksum());
            b.SetPacked(7, 3);
            Assert.AreEqual(a.Checksum(), b.Checksum());
        }
    }
}
