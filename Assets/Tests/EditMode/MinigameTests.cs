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
                    if (!it.Snowball && it.Y < lowest && it.Y > g.BasketY) { lowest = it.Y; target = it.X; }
                foreach (var it in g.Items) // a snowball about to land where the basket is going: wait beside it
                    if (it.Snowball && it.Y > g.BasketY && it.Y < g.BasketY + 0.2f && System.Math.Abs(it.X - target) < g.BasketHalfWidth * 2.5f)
                        target = it.X + (target >= it.X ? 1f : -1f) * g.BasketHalfWidth * 3f;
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

        // ------------------------------------------------------------------ Plug (USB stick)

        [Test]
        public void Plug_PerfectInputWins_AtHardest()
        {
            var g = (PlugGame)Minigames.Create(MinigameKind.Plug, Tuning, 2f, 4);
            for (int guard = 0; guard < 60 * 120 && g.Result == MinigameResult.Playing; guard++)
                g.Step(Dt, new MinigameInput { Confirm = System.Math.Abs(g.PlugX - g.PortX) <= g.Window * 0.5f });
            Assert.AreEqual(MinigameResult.Won, g.Result);
            Assert.AreEqual(0, g.Misses);
        }

        [Test]
        public void Plug_MissFlipsThePlug_AndOnlyCostsTime()
        {
            var g = (PlugGame)Minigames.Create(MinigameKind.Plug, Tuning, 1f, 4);
            while (System.Math.Abs(g.PlugX - g.PortX) < 0.3f) g.Step(Dt, default);
            g.Step(Dt, new MinigameInput { Confirm = true });
            Assert.IsTrue(g.Flipped);
            Assert.AreEqual(1, g.Misses);
            g.Step(Dt, new MinigameInput { Confirm = true });
            Assert.AreEqual(1, g.Misses, "a press right after a miss is ignored");
            Assert.AreEqual(MinigameResult.Playing, g.Result);
            for (int i = 0; i < 60 * 120 && g.Result == MinigameResult.Playing; i++) g.Step(Dt, default);
            Assert.AreEqual(MinigameResult.Lost, g.Result, "only the time bar loses");
        }

        // ------------------------------------------------------------------ Find the X (Tablet)

        static MinigameInput ClickCell(FindXGame g, int cell) => new MinigameInput
        {
            Click = true, Confirm = true,
            PointerX = (cell % g.Grid + 0.5f) / g.Grid,
            PointerY = (cell / g.Grid + 0.5f) / g.Grid,
        };

        [Test]
        public void FindX_PerfectInputWins_AtHardest()
        {
            var g = (FindXGame)Minigames.Create(MinigameKind.FindX, Tuning, 2f, 8);
            int firstGrid = g.Grid;
            for (int guard = 0; guard < 100 && g.Result == MinigameResult.Playing; guard++)
                g.Step(Dt, ClickCell(g, g.XCell));
            Assert.AreEqual(MinigameResult.Won, g.Result);
            Assert.Greater(g.Grid, firstGrid, "the grid grows each round");
            Assert.AreEqual(1, System.Array.FindAll(g.Cells, c => c == 0).Length, "exactly one X");
        }

        [Test]
        public void FindX_ThreeWrongClicks_Loses()
        {
            var g = (FindXGame)Minigames.Create(MinigameKind.FindX, Tuning, 1f, 8);
            int wrong = (g.XCell + 1) % g.Cells.Length;
            for (int i = 0; i < Tuning.FindX.MaxMistakes - 1; i++) g.Step(Dt, ClickCell(g, wrong));
            Assert.AreEqual(MinigameResult.Playing, g.Result);
            g.Step(Dt, ClickCell(g, wrong));
            Assert.AreEqual(MinigameResult.Lost, g.Result);
            Assert.Greater(g.TimeLeft, 0f);
        }

        // ------------------------------------------------------------------ Flap (Game controller)

        [Test]
        public void Flap_GoodPlayWins_AtHardest()
        {
            var g = (FlapGame)Minigames.Create(MinigameKind.Flap, Tuning, 2f, 6);
            for (int guard = 0; guard < 60 * 120 && g.Result == MinigameResult.Playing; guard++)
            {
                float target = 0.5f;
                foreach (var c in g.Columns)
                    if (c.X + g.ColumnHalfWidth > g.FlakeX - g.FlakeRadius) { target = c.GapY; break; }
                g.Step(Dt, new MinigameInput { Confirm = g.FlakeY < target - 0.06f && g.FlakeSpeed <= 0f });
            }
            Assert.AreEqual(MinigameResult.Won, g.Result);
            Assert.AreEqual(g.Needed, g.Passed);
        }

        [Test]
        public void Flap_HittingAnIcicle_Loses()
        {
            var g = (FlapGame)Minigames.Create(MinigameKind.Flap, Tuning, 1f, 6);
            g.Step(Dt, new MinigameInput { Confirm = true });
            for (int guard = 0; guard < 60 * 120 && g.Result == MinigameResult.Playing; guard++)
                g.Step(Dt, new MinigameInput { Confirm = g.FlakeY < 0.9f && g.FlakeSpeed <= 0f }); // hug the top
            Assert.AreEqual(MinigameResult.Lost, g.Result);
            Assert.Greater(g.TimeLeft, 0f, "lost by the icicle, not the clock");
        }

        // ------------------------------------------------------------------ Simon snowman

        static MinigameInput Light(int i) => new MinigameInput
        {
            Click = true, Confirm = true, PointerX = SimonGame.LightX[i], PointerY = SimonGame.LightY[i],
        };

        [Test]
        public void Simon_PerfectInputWins_AtHardest()
        {
            var g = (SimonGame)Minigames.Create(MinigameKind.Simon, Tuning, 2f, 2);
            for (int guard = 0; guard < 60 * 120 && g.Result == MinigameResult.Playing; guard++)
            {
                g.Step(Dt, g.Showing ? default : Light(g.Sequence[g.InputIndex]));
                g.Step(Dt, default);
            }
            Assert.AreEqual(MinigameResult.Won, g.Result);
            Assert.AreEqual(g.Target, g.Sequence.Count);
        }

        [Test]
        public void Simon_OneWrongLight_Loses_AndInputWhileShowingIsIgnored()
        {
            var g = (SimonGame)Minigames.Create(MinigameKind.Simon, Tuning, 1f, 2);
            Assert.IsTrue(g.Showing);
            g.Step(Dt, Light((g.Sequence[0] + 1) % 4));
            Assert.AreEqual(MinigameResult.Playing, g.Result, "clicks during the show do nothing");
            while (g.Showing) g.Step(Dt, default);
            g.Step(Dt, new MinigameInput { DirPressed = true, DirY = g.Sequence[0] == 0 ? -1 : 1 }); // arrows work too
            Assert.AreEqual(MinigameResult.Lost, g.Result);
        }

        // ------------------------------------------------------------------ Rhythm (Smart watch)

        [Test]
        public void Rhythm_PerfectInputWins_AtHardest()
        {
            var g = (RhythmGame)Minigames.Create(MinigameKind.Rhythm, Tuning, 2f, 3);
            for (int guard = 0; guard < 60 * 120 && g.Result == MinigameResult.Playing; guard++)
            {
                var input = default(MinigameInput);
                foreach (var n in g.Notes)
                    if (n.State == RhythmGame.NoteState.Falling && System.Math.Abs(n.Time - g.Clock) <= g.HitWindow * 0.5f)
                    {
                        input = Dir(n.Lane);
                        break;
                    }
                g.Step(Dt, input);
            }
            Assert.AreEqual(MinigameResult.Won, g.Result);
            Assert.AreEqual(0, g.Misses);
        }

        [Test]
        public void Rhythm_FiveMisses_Loses()
        {
            var g = (RhythmGame)Minigames.Create(MinigameKind.Rhythm, Tuning, 1f, 3);
            g.Step(Dt, Dir(0)); // a press with no note near is a miss too
            Assert.AreEqual(1, g.Misses);
            for (int guard = 0; guard < 60 * 120 && g.Result == MinigameResult.Playing; guard++) g.Step(Dt, default);
            Assert.AreEqual(MinigameResult.Lost, g.Result);
            Assert.AreEqual(Tuning.Rhythm.MaxMisses, g.Misses);
            Assert.Greater(g.TimeLeft, 0f);
        }

        // ------------------------------------------------------------------ Spin lock (Hard drive)

        [Test]
        public void SpinLock_PerfectInputWins_AtHardest()
        {
            var g = (SpinLockGame)Minigames.Create(MinigameKind.SpinLock, Tuning, 2f, 5);
            for (int guard = 0; guard < 60 * 120 && g.Result == MinigameResult.Playing; guard++)
                g.Step(Dt, new MinigameInput { Confirm = g.Current < g.Rings && SpinLockGame.FromTop(g.Angles[g.Current]) <= g.Window * 0.5f });
            Assert.AreEqual(MinigameResult.Won, g.Result);
            Assert.AreEqual(0, g.Misses);
        }

        [Test]
        public void SpinLock_MissSpeedsTheRingUp_AndOnlyCostsTime()
        {
            var g = (SpinLockGame)Minigames.Create(MinigameKind.SpinLock, Tuning, 1f, 5);
            while (SpinLockGame.FromTop(g.Angles[0]) < 60f) g.Step(Dt, default);
            float before = g.Speeds[0];
            g.Step(Dt, new MinigameInput { Confirm = true });
            Assert.AreEqual(1, g.Misses);
            Assert.AreEqual(0, g.Current);
            Assert.Greater(g.Speeds[0], before);
            Assert.AreEqual(MinigameResult.Playing, g.Result);
        }

        // ------------------------------------------------------------------ Typing (Laptop)

        [Test]
        public void Typing_PerfectInputWins_AtHardest_InAnyCase()
        {
            var g = (TypingGame)Minigames.Create(MinigameKind.Typing, Tuning, 2f, 9);
            for (int guard = 0; guard < 1000 && g.Result == MinigameResult.Playing; guard++)
            {
                string c = g.Word[g.Position].ToString();
                g.Step(Dt, new MinigameInput { Typed = guard % 2 == 0 ? c.ToUpperInvariant() : c });
            }
            Assert.AreEqual(MinigameResult.Won, g.Result);
            Assert.AreEqual(g.Needed, g.Done);
        }

        [Test]
        public void Typing_WrongLetterClearsTheWord()
        {
            var g = (TypingGame)Minigames.Create(MinigameKind.Typing, Tuning, 1f, 9);
            g.Step(Dt, new MinigameInput { Typed = g.Word.Substring(0, 1) });
            Assert.AreEqual(1, g.Position);
            g.Step(Dt, new MinigameInput { Typed = " " });
            Assert.AreEqual(1, g.Position, "spaces are ignored");
            g.Step(Dt, new MinigameInput { Typed = g.Word[1] == 'z' ? "q" : "z" });
            Assert.AreEqual(0, g.Position);
            Assert.AreEqual(1, g.Mistakes);
            Assert.AreEqual(MinigameResult.Playing, g.Result);
        }

        // ------------------------------------------------------------------ Cables (Server blade)

        static MinigameInput ClickAt(float x, float y) => new MinigameInput { Click = true, Confirm = true, PointerX = x, PointerY = y };

        static void PlayCablesPerfectly(CablesGame g)
        {
            for (int guard = 0; guard < 200 && g.Result == MinigameResult.Playing; guard++)
            {
                int plug = System.Array.IndexOf(g.Connected, false);
                int socket = System.Array.IndexOf(g.Sockets, g.Plugs[plug]);
                g.Step(Dt, ClickAt(CablesGame.LeftX, CablesGame.RowY(plug, g.Count)));
                g.Step(Dt, ClickAt(CablesGame.RightX, CablesGame.RowY(socket, g.Count)));
            }
        }

        [Test]
        public void Cables_PerfectInputWins_AtHardest()
        {
            var g = (CablesGame)Minigames.Create(MinigameKind.Cables, Tuning, 2f, 12);
            PlayCablesPerfectly(g);
            Assert.AreEqual(MinigameResult.Won, g.Result);
            Assert.AreEqual(0, g.Mistakes);
        }

        [Test]
        public void Cables_ThreeWrongSockets_Loses()
        {
            var g = (CablesGame)Minigames.Create(MinigameKind.Cables, Tuning, 1f, 12);
            for (int i = 0; i < Tuning.Cables.MaxMistakes; i++)
            {
                int wrong = (System.Array.IndexOf(g.Sockets, g.Plugs[0]) + 1) % g.Count;
                g.Step(Dt, ClickAt(CablesGame.LeftX, CablesGame.RowY(0, g.Count)));
                Assert.AreEqual(0, g.Selected);
                g.Step(Dt, ClickAt(CablesGame.RightX, CablesGame.RowY(wrong, g.Count)));
                Assert.AreEqual(-1, g.Selected, "a wrong socket drops the plug");
            }
            Assert.AreEqual(MinigameResult.Lost, g.Result);
            Assert.IsFalse(g.Connected[0]);
        }

        // ------------------------------------------------------------------ Maze (Robot vacuum)

        /// <summary>Steps one cell towards the nearest dust by breadth-first search.</summary>
        static MinigameInput TowardsDust(MazeGame g)
        {
            int w = g.Width, h = g.Height, start = g.Y * w + g.X;
            var from = new int[w * h];
            for (int i = 0; i < from.Length; i++) from[i] = -2;
            var queue = new System.Collections.Generic.Queue<int>();
            queue.Enqueue(start);
            from[start] = -1;
            int[] dx = { 0, 1, 0, -1 }, dy = { -1, 0, 1, 0 }; // up, right, down, left (rows run top to bottom)
            while (queue.Count > 0)
            {
                int c = queue.Dequeue();
                if (c != start && g.Dust[c])
                {
                    while (from[c] != start) c = from[c];
                    int code = c == start - w ? 0 : c == start + 1 ? 1 : c == start + w ? 2 : 3;
                    return Dir(code);
                }
                for (int k = 0; k < 4; k++)
                {
                    int x = c % w + dx[k], y = c / w + dy[k];
                    if (x < 0 || y < 0 || x >= w || y >= h) continue;
                    int n = y * w + x;
                    if (g.Walls[n] || from[n] != -2) continue;
                    from[n] = c;
                    queue.Enqueue(n);
                }
            }
            return default;
        }

        static void PlayMazePerfectly(MazeGame g)
        {
            for (int guard = 0; guard < 2000 && g.Result == MinigameResult.Playing; guard++)
            {
                g.Step(Dt, TowardsDust(g));
                g.Step(Dt, default);
            }
        }

        [Test]
        public void Maze_PerfectInputWins_AtHardest()
        {
            var g = (MazeGame)Minigames.Create(MinigameKind.Maze, Tuning, 2f, 4);
            int runs = g.Runs;
            PlayMazePerfectly(g);
            Assert.AreEqual(MinigameResult.Won, g.Result);
            Assert.AreEqual(runs, g.Run);
        }

        [Test]
        public void Maze_WallsBlock_AndOnlyTheClockLoses()
        {
            var g = (MazeGame)Minigames.Create(MinigameKind.Maze, Tuning, 1f, 4);
            for (int i = 0; i < 20; i++) { g.Step(Dt, Dir(0)); g.Step(Dt, default); } // into the top wall
            Assert.IsFalse(g.Walls[g.Y * g.Width + g.X], "never inside a wall");
            for (int i = 0; i < 60 * 120 && g.Result == MinigameResult.Playing; i++) g.Step(Dt, default);
            Assert.AreEqual(MinigameResult.Lost, g.Result);
        }

        [Test]
        public void Maze_EveryLayout_HasAStart_AndAllDustReachable()
        {
            foreach (var layout in Tuning.Maze.Layouts)
            {
                var rows = layout.Split('/');
                Assert.AreEqual(1, layout.Split('S').Length - 1, layout);
                var t = new MazeTuning { Layouts = new[] { layout }, Runs = 1, MinRuns = 1, MaxRuns = 1, Seconds = 999 };
                var g = new MazeGame(t, 1f, 1);
                PlayMazePerfectly(g);
                Assert.AreEqual(MinigameResult.Won, g.Result, layout);
                foreach (var r in rows) Assert.AreEqual(rows[0].Length, r.Length, layout);
            }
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

        [Test]
        public void ClicksOffTheBoard_AreIgnored()
        {
            var simon = (SimonGame)Minigames.Create(MinigameKind.Simon, Tuning, 1f, 2);
            while (simon.Showing) simon.Step(Dt, default);
            simon.Step(Dt, ClickAt(0.5f, 1.3f)); // the header above the board
            simon.Step(Dt, ClickAt(-0.2f, 0.5f));
            Assert.AreEqual(MinigameResult.Playing, simon.Result);
            Assert.AreEqual(0, simon.Presses);

            var cables = (CablesGame)Minigames.Create(MinigameKind.Cables, Tuning, 1f, 12);
            cables.Step(Dt, ClickAt(CablesGame.LeftX, CablesGame.RowY(0, cables.Count)));
            cables.Step(Dt, ClickAt(1.4f, 0.5f));
            cables.Step(Dt, ClickAt(0.9f, -0.3f));
            Assert.AreEqual(0, cables.Mistakes);
            Assert.AreEqual(0, cables.Selected, "the plug is still held");
        }

        [Test]
        public void EveryKind_HasItsOwnGame()
        {
            var types = new System.Collections.Generic.HashSet<System.Type>();
            foreach (MinigameKind kind in System.Enum.GetValues(typeof(MinigameKind)))
                Assert.IsTrue(types.Add(Minigames.Create(kind, Tuning, 1f, 1).GetType()), kind.ToString());
        }

        /// <summary>Good input at the easiest, a normal and the hardest difficulty always wins in time.</summary>
        [Test]
        public void EveryGame_IsWinnable_AtEveryDifficulty([Values(0.3f, 1f, 2f)] float difficulty)
        {
            foreach (MinigameKind kind in System.Enum.GetValues(typeof(MinigameKind)))
                for (int seed = 1; seed <= 5; seed++)
                {
                    var g = Minigames.Create(kind, Tuning, difficulty, seed);
                    PlayWell(g);
                    Assert.AreEqual(MinigameResult.Won, g.Result, $"{kind} seed {seed}");
                }
        }

        static void PlayWell(Minigame g)
        {
            switch (g)
            {
                case ArrowsGame a: PlayArrowsPerfectly(a); return;
                case CatchGame c: PlayCatchWell(c); return;
                case CablesGame c: PlayCablesPerfectly(c); return;
                case MazeGame m: PlayMazePerfectly(m); return;
            }
            for (int guard = 0; guard < 60 * 200 && g.Result == MinigameResult.Playing; guard++)
            {
                var input = default(MinigameInput);
                switch (g)
                {
                    case PlugGame p: input.Confirm = System.Math.Abs(p.PlugX - p.PortX) <= p.Window * 0.5f; break;
                    case FindXGame f: input = ClickCell(f, f.XCell); break;
                    case FlapGame fl:
                        float target = 0.5f;
                        foreach (var c in fl.Columns)
                            if (c.X + fl.ColumnHalfWidth > fl.FlakeX - fl.FlakeRadius) { target = c.GapY; break; }
                        input.Confirm = !fl.Started || (fl.FlakeY < target - 0.06f && fl.FlakeSpeed <= 0f);
                        break;
                    case SimonGame s: if (!s.Showing && guard % 2 == 0) input = Light(s.Sequence[s.InputIndex]); break;
                    case RhythmGame r:
                        foreach (var n in r.Notes)
                            if (n.State == RhythmGame.NoteState.Falling && System.Math.Abs(n.Time - r.Clock) <= r.HitWindow * 0.5f) { input = Dir(n.Lane); break; }
                        break;
                    case SpinLockGame sl: input.Confirm = SpinLockGame.FromTop(sl.Angles[sl.Current]) <= sl.Window * 0.5f; break;
                    case TypingGame t: input.Typed = t.Word[t.Position].ToString(); break;
                }
                g.Step(Dt, input);
            }
        }
    }
}
