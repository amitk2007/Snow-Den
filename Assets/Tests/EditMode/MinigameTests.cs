using Core;
using NUnit.Framework;

namespace Core.Tests
{
    /// <summary>The van mini-games: each can be won with good input at the hardest setting and lost by its rule.</summary>
    public class MinigameTests
    {
        const float Dt = 1f / 60f;
        static readonly MinigameTuning Tuning = new MinigameTuning();

        static MinigameInput Dir(int code)
        {
            var i = new MinigameInput { DirPressed = true };
            if (code == 0) i.DirY = 1; else if (code == 1) i.DirX = 1; else if (code == 2) i.DirY = -1; else i.DirX = -1;
            return i;
        }

        // ------------------------------------------------------------------ Arrows (Phone)

        static void PlayArrowsPerfectly(ArrowsGame g)
        {
            for (int guard = 0; guard < 1000 && g.Result == MinigameResult.Playing; guard++)
            {
                g.Step(Dt, Dir(g.Sequence[g.Position]));
                g.Step(Dt, default);
            }
        }

        [Test]
        public void Arrows_PerfectInputWins_AtHardest()
        {
            var g = (ArrowsGame)Minigames.Create(MinigameKind.Arrows, Tuning, 2f, 7);
            PlayArrowsPerfectly(g);
            Assert.AreEqual(MinigameResult.Won, g.Result);
            Assert.AreEqual(1f, g.Progress, 1e-4f);
        }

        [Test]
        public void Arrows_WrongKeyResetsRow()
        {
            var g = (ArrowsGame)Minigames.Create(MinigameKind.Arrows, Tuning, 1f, 3);
            g.Step(Dt, Dir(g.Sequence[0]));
            g.Step(Dt, default);
            Assert.AreEqual(1, g.Position);
            g.Step(Dt, Dir((g.Sequence[1] + 1) % 4));
            Assert.AreEqual(0, g.Position);
            Assert.AreEqual(0, g.Row);
            Assert.AreEqual(MinigameResult.Playing, g.Result, "a wrong key only costs time");
        }

        [Test]
        public void Arrows_TimeRunsOut_Loses()
        {
            var g = Minigames.Create(MinigameKind.Arrows, Tuning, 1f, 3);
            for (int i = 0; i < 60 * 120 && g.Result == MinigameResult.Playing; i++) g.Step(Dt, default);
            Assert.AreEqual(MinigameResult.Lost, g.Result);
            Assert.AreEqual(0f, g.TimeLeft);
        }

        // ------------------------------------------------------------------ Catch (Smart fridge)

        /// <summary>Moves the basket under the lowest falling food, keeping away from snowballs about to land.</summary>
        static void PlayCatchWell(CatchGame g)
        {
            for (int guard = 0; guard < 60 * 200 && g.Result == MinigameResult.Playing; guard++)
            {
                float target = g.BasketX;
                float lowest = float.MaxValue;
                foreach (var it in g.Items)
                    if (!it.Snowball && it.Y < lowest && it.Y > 0f) { lowest = it.Y; target = it.X; }
                g.Step(Dt, new MinigameInput { UsePointer = true, PointerX = target });
            }
        }

        [Test]
        public void Catch_GoodPlayWins_AtHardest()
        {
            var g = (CatchGame)Minigames.Create(MinigameKind.Catch, Tuning, 2f, 11);
            PlayCatchWell(g);
            Assert.AreEqual(MinigameResult.Won, g.Result);
            Assert.GreaterOrEqual(g.Caught, g.Needed);
        }

        [Test]
        public void Catch_ThreeSnowballs_Loses()
        {
            var g = (CatchGame)Minigames.Create(MinigameKind.Catch, Tuning, 1f, 1);
            for (int guard = 0; guard < 60 * 200 && g.Result == MinigameResult.Playing; guard++)
            {
                float target = g.BasketX;
                float lowest = float.MaxValue;
                foreach (var it in g.Items)
                    if (it.Snowball && it.Y < lowest && it.Y > 0f) { lowest = it.Y; target = it.X; }
                g.Step(Dt, new MinigameInput { UsePointer = true, PointerX = target });
            }
            Assert.AreEqual(MinigameResult.Lost, g.Result);
            Assert.AreEqual(Tuning.Catch.MaxBadCatches, g.BadCatches);
        }

        // ------------------------------------------------------------------ all games

        [Test]
        public void Difficulty_MakesItLonger()
        {
            var easy = (ArrowsGame)Minigames.Create(MinigameKind.Arrows, Tuning, 0.5f, 1);
            var hard = (ArrowsGame)Minigames.Create(MinigameKind.Arrows, Tuning, 2f, 1);
            Assert.Less(easy.Sequence.Length, hard.Sequence.Length);
            var few = (CatchGame)Minigames.Create(MinigameKind.Catch, Tuning, 0.5f, 1);
            var many = (CatchGame)Minigames.Create(MinigameKind.Catch, Tuning, 2f, 1);
            Assert.Less(few.Needed, many.Needed);
        }

        [Test]
        public void SameSeed_SameGame()
        {
            var a = (ArrowsGame)Minigames.Create(MinigameKind.Arrows, Tuning, 1f, 42);
            var b = (ArrowsGame)Minigames.Create(MinigameKind.Arrows, Tuning, 1f, 42);
            CollectionAssert.AreEqual(a.Sequence, b.Sequence);
        }

        [Test]
        public void FinishedGame_IgnoresInput()
        {
            var g = (ArrowsGame)Minigames.Create(MinigameKind.Arrows, Tuning, 0.5f, 9);
            PlayArrowsPerfectly(g);
            float left = g.TimeLeft;
            g.Step(5f, Dir(0));
            Assert.AreEqual(MinigameResult.Won, g.Result);
            Assert.AreEqual(left, g.TimeLeft);
        }
    }
}
