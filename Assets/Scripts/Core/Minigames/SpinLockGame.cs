using System;

namespace Core
{
    /// <summary>Hard drive: rings spin, each with a gap. Press to stop the current ring (innermost first) when its gap
    /// is at the top. A miss makes that ring spin faster; only the time bar loses.</summary>
    public sealed class SpinLockGame : Minigame
    {
        readonly SpinLockTuning t;

        /// <summary>Where each ring's gap is, in degrees clockwise from the top.</summary>
        public float[] Angles { get; }
        /// <summary>Degrees per second; odd rings turn the other way.</summary>
        public float[] Speeds { get; }
        public int Rings { get; }
        /// <summary>The ring a press stops next; rings below it are locked.</summary>
        public int Current { get; private set; }
        public int Misses { get; private set; }
        public float Window => t.Window;

        public SpinLockGame(SpinLockTuning tuning, float difficulty, int seed) : base(seed, tuning.Seconds)
        {
            t = tuning;
            Rings = Scale(t.Rings, difficulty, t.MinRings, t.MaxRings);
            Angles = new float[Rings];
            Speeds = new float[Rings];
            float speed = t.Speed * (1f + (difficulty - 1f) * t.SpeedPerDifficulty);
            for (int i = 0; i < Rings; i++)
            {
                Angles[i] = Range(60f, 300f);
                Speeds[i] = Math.Min(t.MaxSpeed, speed * (1f + t.SpeedPerRing * i));
            }
        }

        public override float Progress => (float)Current / Rings;

        /// <summary>Degrees between an angle and the top, 0..180.</summary>
        public static float FromTop(float angle)
        {
            float a = ((angle % 360f) + 360f) % 360f;
            return Math.Min(a, 360f - a);
        }

        protected override void Play(float dt, MinigameInput input)
        {
            for (int i = Current; i < Rings; i++)
            {
                float dir = i % 2 == 0 ? 1f : -1f;
                Angles[i] = ((Angles[i] + dir * Speeds[i] * dt) % 360f + 360f) % 360f;
            }
            if (!input.Confirm) return;
            if (FromTop(Angles[Current]) <= t.Window)
            {
                Angles[Current] = 0f;
                if (++Current >= Rings) Win();
            }
            else
            {
                Misses++;
                Speeds[Current] = Math.Min(t.MaxSpeed, Speeds[Current] * t.MissSpeedUp);
            }
        }
    }
}
