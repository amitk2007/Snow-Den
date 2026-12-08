using System;
using System.Collections.Generic;

namespace Core
{
    /// <summary>Snowman with a webcam: four lights (up, right, down, left) flash a sequence; repeat it by clicking the
    /// lights or with the direction keys. Each round adds one light. One wrong light loses.</summary>
    public sealed class SimonGame : Minigame
    {
        /// <summary>Where each light sits on the board (0 up, 1 right, 2 down, 3 left, the same codes as the arrows).</summary>
        public static readonly float[] LightX = { 0.5f, 0.68f, 0.5f, 0.32f };
        public static readonly float[] LightY = { 0.8f, 0.5f, 0.2f, 0.5f };

        readonly SimonTuning t;
        float timer;
        int showIndex;

        public readonly List<int> Sequence = new List<int>();
        public int Target { get; }
        public bool Showing { get; private set; }
        /// <summary>The light lit by the show right now, or -1.</summary>
        public int Lit { get; private set; } = -1;
        public int InputIndex { get; private set; }
        /// <summary>The light the player pressed last (for a short flash), and how many presses so far.</summary>
        public int LastPressed { get; private set; } = -1;
        public int Presses { get; private set; }

        public SimonGame(SimonTuning tuning, float difficulty, int seed) : base(seed, tuning.Seconds)
        {
            t = tuning;
            Target = Scale(t.TargetLength, difficulty, t.MinTarget, t.MaxTarget);
            for (int i = 0; i < Math.Min(t.StartLength, Target); i++) Sequence.Add(Rng.Next(4));
            StartShow();
        }

        public override float Progress => (float)(Sequence.Count - 1) / Target;

        void StartShow()
        {
            Showing = true;
            showIndex = 0;
            Lit = -1;
            timer = t.PauseSeconds;
            InputIndex = 0;
        }

        protected override void Play(float dt, MinigameInput input)
        {
            if (Showing) { Show(dt); return; }

            int pressed = -1;
            if (input.DirPressed)
                pressed = input.DirY > 0 ? 0 : input.DirX > 0 ? 1 : input.DirY < 0 ? 2 : input.DirX < 0 ? 3 : -1;
            else if (input.Click && input.PointerX >= 0f && input.PointerX <= 1f && input.PointerY >= 0f && input.PointerY <= 1f)
            {
                float dx = input.PointerX - 0.5f, dy = input.PointerY - 0.5f;
                pressed = Math.Abs(dx) > Math.Abs(dy) ? (dx > 0 ? 1 : 3) : (dy > 0 ? 0 : 2);
            }
            if (pressed < 0) return;

            LastPressed = pressed;
            Presses++;
            if (pressed != Sequence[InputIndex]) { Lose(); return; }
            if (++InputIndex < Sequence.Count) return;
            if (Sequence.Count >= Target) { Win(); return; }
            Sequence.Add(Rng.Next(4));
            StartShow();
        }

        void Show(float dt)
        {
            timer -= dt;
            if (timer > 0f) return;
            if (Lit >= 0)
            {
                Lit = -1;
                showIndex++;
                timer = t.GapSeconds;
                return;
            }
            if (showIndex >= Sequence.Count) { Showing = false; return; }
            Lit = Sequence[showIndex];
            timer = t.FlashSeconds;
        }
    }
}
