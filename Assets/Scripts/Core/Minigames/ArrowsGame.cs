namespace Core
{
    /// <summary>Phone: a row of arrows to type in order. A wrong arrow starts the row again (it only costs time).</summary>
    public sealed class ArrowsGame : Minigame
    {
        readonly ArrowsTuning t;
        readonly int length;
        /// <summary>The current row: 0 up, 1 right, 2 down, 3 left.</summary>
        public int[] Sequence { get; private set; }
        public int Row { get; private set; }
        public int Position { get; private set; }
        public int Rows => t.Rows;
        /// <summary>The last wrong press, for the view's shake (counts up).</summary>
        public int Mistakes { get; private set; }

        public ArrowsGame(ArrowsTuning tuning, float difficulty, int seed) : base(seed, tuning.Seconds)
        {
            t = tuning;
            length = Scale(t.Length, difficulty, t.MinLength, t.MaxLength);
            NewRow();
        }

        public override float Progress => (Row + (float)Position / Sequence.Length) / t.Rows;

        void NewRow()
        {
            Sequence = new int[length];
            for (int i = 0; i < length; i++) Sequence[i] = Rng.Next(4);
            Position = 0;
        }

        protected override void Play(float dt, MinigameInput input)
        {
            if (!input.DirPressed || (input.DirX == 0 && input.DirY == 0)) return;
            int code = input.DirY > 0 ? 0 : input.DirX > 0 ? 1 : input.DirY < 0 ? 2 : 3;
            if (code != Sequence[Position])
            {
                Position = 0;
                Mistakes++;
                return;
            }
            if (++Position < Sequence.Length) return;
            if (++Row >= t.Rows)
            {
                Position = Sequence.Length;
                Row = t.Rows - 1;
                Win();
                return;
            }
            NewRow();
        }
    }
}
