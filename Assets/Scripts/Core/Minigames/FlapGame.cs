using System;
using System.Collections.Generic;

namespace Core
{
    /// <summary>Game controller: a snowflake falls; each press flaps it up. Icicle columns scroll in from the right with
    /// a gap each; touching one loses. The flake waits in the air until the first flap.</summary>
    public sealed class FlapGame : Minigame
    {
        public struct Column
        {
            public float X, GapY;
            public bool Passed;
        }

        readonly FlapTuning t;
        bool started;

        public readonly List<Column> Columns = new List<Column>();
        public float FlakeX => t.FlakeX;
        public float FlakeY { get; private set; } = 0.5f;
        public float FlakeSpeed { get; private set; }
        public float FlakeRadius => t.FlakeRadius;
        public float ColumnHalfWidth => t.ColumnHalfWidth;
        public float GapSize => t.GapSize;
        public bool Started => started;
        public int Needed { get; }
        public int Passed { get; private set; }

        public FlapGame(FlapTuning tuning, float difficulty, int seed) : base(seed, tuning.Seconds)
        {
            t = tuning;
            Needed = Scale(t.Gaps, difficulty, t.MinGaps, t.MaxGaps);
            float edge = t.GapSize * 0.5f + 0.08f;
            for (int i = 0; i < Needed; i++)
                Columns.Add(new Column { X = 1.1f + i * t.ColumnSpacing, GapY = Range(edge, 1f - edge) });
        }

        public override float Progress => (float)Passed / Needed;

        protected override void Play(float dt, MinigameInput input)
        {
            if (input.Confirm) { started = true; FlakeSpeed = t.FlapSpeed; }
            if (!started) return;

            FlakeSpeed -= t.Gravity * dt;
            FlakeY += FlakeSpeed * dt;
            if (FlakeY < t.FlakeRadius) { FlakeY = t.FlakeRadius; FlakeSpeed = 0f; }
            if (FlakeY > 1f - t.FlakeRadius) { FlakeY = 1f - t.FlakeRadius; FlakeSpeed = 0f; }

            float half = t.GapSize * 0.5f;
            for (int i = 0; i < Columns.Count; i++)
            {
                var c = Columns[i];
                c.X -= t.ScrollSpeed * dt;
                if (Math.Abs(c.X - t.FlakeX) < t.ColumnHalfWidth + t.FlakeRadius
                    && (FlakeY - t.FlakeRadius < c.GapY - half || FlakeY + t.FlakeRadius > c.GapY + half))
                {
                    Columns[i] = c;
                    Lose();
                    return;
                }
                if (!c.Passed && c.X + t.ColumnHalfWidth < t.FlakeX - t.FlakeRadius)
                {
                    c.Passed = true;
                    Passed++;
                }
                Columns[i] = c;
            }
            if (Passed >= Needed) Win();
        }
    }
}
