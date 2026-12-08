namespace Core
{
    /// <summary>Laptop: type the words shown, any case. A wrong letter clears the word; only the time bar loses.</summary>
    public sealed class TypingGame : Minigame
    {
        readonly TypingTuning t;
        int lastPick = -1;

        public string Word { get; private set; }
        /// <summary>Letters of the word typed so far.</summary>
        public int Position { get; private set; }
        public int Needed { get; }
        public int Done { get; private set; }
        public int Mistakes { get; private set; }

        public TypingGame(TypingTuning tuning, float difficulty, int seed) : base(seed, tuning.Seconds)
        {
            t = tuning;
            Needed = Scale(t.Words, difficulty, t.MinWords, t.MaxWords);
            NextWord();
        }

        public override float Progress => (Done + (float)Position / Word.Length) / Needed;

        void NextWord()
        {
            var list = t.WordList;
            int pick = Rng.Next(list.Length);
            if (pick == lastPick && list.Length > 1) pick = (pick + 1) % list.Length;
            lastPick = pick;
            Word = list[pick].ToLowerInvariant();
            Position = 0;
        }

        protected override void Play(float dt, MinigameInput input)
        {
            if (string.IsNullOrEmpty(input.Typed)) return;
            foreach (char raw in input.Typed)
            {
                if (char.IsWhiteSpace(raw)) continue;
                if (char.ToLowerInvariant(raw) != Word[Position])
                {
                    Mistakes++;
                    Position = 0;
                    continue;
                }
                if (++Position < Word.Length) continue;
                if (++Done >= Needed) { Win(); return; }
                NextWord();
            }
        }
    }
}
