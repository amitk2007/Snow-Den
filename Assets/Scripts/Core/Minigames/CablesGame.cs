namespace Core
{
    /// <summary>Server blade: coloured plugs on the left, sockets on the right in another order. Click a plug, then the
    /// socket of its colour. A wrong socket is a mistake; too many lose.</summary>
    public sealed class CablesGame : Minigame
    {
        public const float LeftX = 0.15f, RightX = 0.85f;

        readonly CablesTuning t;

        /// <summary>Colour of each plug, top to bottom.</summary>
        public int[] Plugs { get; private set; }
        /// <summary>Colour of each socket, top to bottom.</summary>
        public int[] Sockets { get; private set; }
        /// <summary>Per plug: wired to its socket.</summary>
        public bool[] Connected { get; private set; }
        public int Count => t.Cables;
        /// <summary>The plug picked up, or -1.</summary>
        public int Selected { get; private set; } = -1;
        public int BoardIndex { get; private set; }
        public int Boards { get; }
        public int Mistakes { get; private set; }
        public int MaxMistakes => t.MaxMistakes;

        public CablesGame(CablesTuning tuning, float difficulty, int seed) : base(seed, tuning.Seconds)
        {
            t = tuning;
            Boards = Scale(t.Boards, difficulty, t.MinBoards, t.MaxBoards);
            NewBoard();
        }

        public override float Progress
        {
            get
            {
                int done = 0;
                foreach (bool c in Connected) if (c) done++;
                return (BoardIndex + (float)done / Count) / Boards;
            }
        }

        /// <summary>Board height of row <paramref name="i"/> of <paramref name="n"/>, top row first.</summary>
        public static float RowY(int i, int n) => 1f - (i + 0.5f) / n;

        void NewBoard()
        {
            Plugs = Shuffled();
            Sockets = Shuffled();
            if (Count > 1)
                while (System.Linq.Enumerable.SequenceEqual(Plugs, Sockets)) Sockets = Shuffled(); // never straight across
            Connected = new bool[Count];
            Selected = -1;
        }

        int[] Shuffled()
        {
            var a = new int[Count];
            for (int i = 0; i < a.Length; i++) a[i] = i;
            for (int i = a.Length - 1; i > 0; i--)
            {
                int j = Rng.Next(i + 1);
                (a[i], a[j]) = (a[j], a[i]);
            }
            return a;
        }

        protected override void Play(float dt, MinigameInput input)
        {
            if (!input.Click || input.PointerX < 0f || input.PointerX > 1f || input.PointerY < 0f || input.PointerY > 1f) return;
            int row = (int)((1f - input.PointerY) * Count);
            if (row >= Count) row = Count - 1;
            if (input.PointerX < 0.5f)
            {
                Selected = Connected[row] ? -1 : row;
                return;
            }
            if (Selected < 0) return;
            if (Sockets[row] == Plugs[Selected])
            {
                Connected[Selected] = true;
                Selected = -1;
                foreach (bool c in Connected) if (!c) return;
                if (++BoardIndex >= Boards) { Win(); return; }
                NewBoard();
            }
            else
            {
                Selected = -1;
                if (++Mistakes >= t.MaxMistakes) Lose();
            }
        }
    }
}
