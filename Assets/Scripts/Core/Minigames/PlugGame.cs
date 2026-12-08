using System;

namespace Core
{
    /// <summary>USB stick: the plug slides left and right; press when it lines up with the port. A miss flips the plug
    /// upside down and only costs time.</summary>
    public sealed class PlugGame : Minigame
    {
        readonly PlugTuning t;
        readonly float speed;
        int direction = 1;
        float lockout;

        public float PlugX { get; private set; }
        public float PortX { get; private set; }
        public float Window => t.Window;
        public bool Flipped { get; private set; }
        public int Needed { get; }
        public int Plugged { get; private set; }
        public int Misses { get; private set; }

        public PlugGame(PlugTuning tuning, float difficulty, int seed) : base(seed, tuning.Seconds)
        {
            t = tuning;
            Needed = Scale(t.Plugs, difficulty, t.MinPlugs, t.MaxPlugs);
            speed = t.Speed * (1f + (difficulty - 1f) * t.SpeedPerDifficulty);
            NewPort();
        }

        public override float Progress => (float)Plugged / Needed;

        void NewPort()
        {
            PortX = Range(0.15f, 0.85f);
            Flipped = false;
        }

        protected override void Play(float dt, MinigameInput input)
        {
            PlugX += direction * speed * dt;
            if (PlugX >= 1f) { PlugX = 1f; direction = -1; }
            else if (PlugX <= 0f) { PlugX = 0f; direction = 1; }

            if (lockout > 0f) { lockout -= dt; return; }
            if (!input.Confirm) return;
            if (Math.Abs(PlugX - PortX) <= t.Window)
            {
                if (++Plugged >= Needed) { Win(); return; }
                NewPort();
            }
            else
            {
                Flipped = !Flipped;
                Misses++;
                lockout = t.MissLockout;
            }
        }
    }
}
