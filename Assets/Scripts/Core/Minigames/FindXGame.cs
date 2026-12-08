namespace Core
{
    /// <summary>Tablet: a grid of symbols hides exactly one X; click it. The grid grows each round. Too many wrong
    /// clicks lose.</summary>
    public sealed class FindXGame : Minigame
    {
        readonly FindXTuning t;

        /// <summary>Cells row by row from the bottom-left; 0 is the X, 1..Symbols are the other symbols.</summary>
        public int[] Cells { get; private set; }
        public int Grid { get; private set; }
        public int XCell { get; private set; }
        public int Round { get; private set; }
        public int Rounds { get; }
        public int Mistakes { get; private set; }
        public int MaxMistakes => t.MaxMistakes;

        public FindXGame(FindXTuning tuning, float difficulty, int seed) : base(seed, tuning.Seconds)
        {
            t = tuning;
            Rounds = Scale(t.Rounds, difficulty, t.MinRounds, t.MaxRounds);
            NewGrid();
        }

        public override float Progress => (float)Round / Rounds;

        void NewGrid()
        {
            Grid = t.StartGrid + Round * t.GridStep;
            Cells = new int[Grid * Grid];
            for (int i = 0; i < Cells.Length; i++) Cells[i] = 1 + Rng.Next(System.Math.Max(1, t.Symbols));
            XCell = Rng.Next(Cells.Length);
            Cells[XCell] = 0;
        }

        protected override void Play(float dt, MinigameInput input)
        {
            if (!input.Click || input.PointerX < 0f || input.PointerX >= 1f || input.PointerY < 0f || input.PointerY >= 1f) return;
            int cell = (int)(input.PointerY * Grid) * Grid + (int)(input.PointerX * Grid);
            if (cell == XCell)
            {
                if (++Round >= Rounds) { Win(); return; }
                NewGrid();
            }
            else if (++Mistakes >= t.MaxMistakes) Lose();
        }
    }
}
