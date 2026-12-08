using System;

namespace Core
{
    public enum MinigameResult : byte { Playing, Won, Lost }

    /// <summary>One frame of player input for a mini-game. Board units run 0..1 left to right and bottom to top.</summary>
    public struct MinigameInput
    {
        /// <summary>A direction pressed this frame (-1, 0, 1 each), only on the frame it went down.</summary>
        public int DirX, DirY;
        public bool DirPressed;
        /// <summary>Held direction, -1..1 (keys), for games that steer.</summary>
        public float AxisX, AxisY;
        /// <summary>Space or left click this frame.</summary>
        public bool Confirm;
        /// <summary>Left click this frame, with the pointer position on the board.</summary>
        public bool Click;
        public float PointerX, PointerY;
        /// <summary>The pointer moved last: steer towards it instead of the keys.</summary>
        public bool UsePointer;
        /// <summary>Letters typed this frame.</summary>
        public string Typed;
    }

    /// <summary>
    /// A van mini-game: plain rules, stepped by the window on the cracker's computer. It is won or lost once; a time bar
    /// runs out to lose. Randomness comes only from the seed, so the same seed plays the same game.
    /// </summary>
    public abstract class Minigame
    {
        public MinigameResult Result { get; private set; }
        public float TimeLimit { get; private set; }
        public float TimeLeft { get; private set; }
        /// <summary>How far through the game the player is, 0..1.</summary>
        public abstract float Progress { get; }
        protected readonly Random Rng;

        protected Minigame(int seed, float seconds)
        {
            Rng = new Random(seed);
            TimeLimit = TimeLeft = Math.Max(1f, seconds);
        }

        public void Step(float dt, MinigameInput input)
        {
            if (Result != MinigameResult.Playing) return;
            Play(dt, input);
            if (Result != MinigameResult.Playing) return;
            TimeLeft -= dt;
            if (TimeLeft <= 0f)
            {
                TimeLeft = 0f;
                Result = MinigameResult.Lost;
            }
        }

        protected abstract void Play(float dt, MinigameInput input);
        protected void Win() => Result = MinigameResult.Won;
        protected void Lose() => Result = MinigameResult.Lost;

        /// <summary>A count scaled by difficulty and clamped.</summary>
        protected static int Scale(float baseValue, float difficulty, int min, int max) =>
            Math.Max(min, Math.Min(max, (int)Math.Round(baseValue * difficulty)));

        protected float Range(float a, float b) => a + (float)Rng.NextDouble() * (b - a);
    }

    public static class Minigames
    {
        public static Minigame Create(MinigameKind kind, MinigameTuning t, float difficulty, int seed)
        {
            switch (kind)
            {
                case MinigameKind.Catch: return new CatchGame(t.Catch, difficulty, seed);
                case MinigameKind.Plug: return new PlugGame(t.Plug, difficulty, seed);
                case MinigameKind.FindX: return new FindXGame(t.FindX, difficulty, seed);
                case MinigameKind.Flap: return new FlapGame(t.Flap, difficulty, seed);
                case MinigameKind.Simon: return new SimonGame(t.Simon, difficulty, seed);
                case MinigameKind.Rhythm: return new RhythmGame(t.Rhythm, difficulty, seed);
                case MinigameKind.SpinLock: return new SpinLockGame(t.SpinLock, difficulty, seed);
                case MinigameKind.Typing: return new TypingGame(t.Typing, difficulty, seed);
                case MinigameKind.Cables: return new CablesGame(t.Cables, difficulty, seed);
                case MinigameKind.Maze: return new MazeGame(t.Maze, difficulty, seed);
                case MinigameKind.Arrows: return new ArrowsGame(t.Arrows, difficulty, seed);
                default: throw new ArgumentOutOfRangeException(nameof(kind), kind, "no mini-game for this kind");
            }
        }
    }
}
