namespace Core
{
    /// <summary>Robot vacuum: steer one cell per press through a small maze and eat every dust speck. Only the time bar
    /// loses.</summary>
    public sealed class MazeGame : Minigame
    {
        readonly MazeTuning t;
        int lastLayout = -1;

        /// <summary>Cells row by row, top row first.</summary>
        public bool[] Walls { get; private set; }
        public bool[] Dust { get; private set; }
        public int Width { get; private set; }
        public int Height { get; private set; }
        public int X { get; private set; }
        public int Y { get; private set; }
        public int DustLeft { get; private set; }
        public int DustTotal { get; private set; }
        public int Run { get; private set; }
        public int Runs { get; }
        /// <summary>Last direction moved (arrow codes), for the vacuum's facing.</summary>
        public int Facing { get; private set; } = 1;

        public MazeGame(MazeTuning tuning, float difficulty, int seed) : base(seed, tuning.Seconds)
        {
            t = tuning;
            Runs = Scale(t.Runs, difficulty, t.MinRuns, t.MaxRuns);
            NewMaze();
        }

        public override float Progress => (Run + (DustTotal - DustLeft) / (float)DustTotal) / Runs;

        void NewMaze()
        {
            int pick = Rng.Next(t.Layouts.Length);
            if (pick == lastLayout && t.Layouts.Length > 1) pick = (pick + 1) % t.Layouts.Length;
            lastLayout = pick;
            var rows = t.Layouts[pick].Split('/');
            Height = rows.Length;
            Width = rows[0].Length;
            Walls = new bool[Width * Height];
            Dust = new bool[Width * Height];
            DustLeft = 0;
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                {
                    char c = x < rows[y].Length ? rows[y][x] : '#';
                    int i = y * Width + x;
                    Walls[i] = c == '#';
                    if (c == '.') { Dust[i] = true; DustLeft++; }
                    if (c == 'S') { X = x; Y = y; }
                }
            DustTotal = DustLeft;
        }

        protected override void Play(float dt, MinigameInput input)
        {
            if (!input.DirPressed) return;
            int nx = X + input.DirX, ny = Y - input.DirY; // rows run top to bottom
            if (input.DirX != 0) Facing = input.DirX > 0 ? 1 : 3;
            else if (input.DirY != 0) Facing = input.DirY > 0 ? 0 : 2;
            if (nx < 0 || ny < 0 || nx >= Width || ny >= Height || Walls[ny * Width + nx]) return;
            X = nx;
            Y = ny;
            int i = Y * Width + X;
            if (!Dust[i]) return;
            Dust[i] = false;
            if (--DustLeft > 0) return;
            if (++Run >= Runs) { Win(); return; }
            NewMaze();
        }
    }
}
