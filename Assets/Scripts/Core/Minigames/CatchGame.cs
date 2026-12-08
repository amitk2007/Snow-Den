using System.Collections.Generic;

namespace Core
{
    /// <summary>Smart fridge: food and snowballs fall; move the basket to catch the food. Catching too many snowballs
    /// loses.</summary>
    public sealed class CatchGame : Minigame
    {
        public struct Item
        {
            public float X, Y;
            public bool Snowball;
            public int Look; // which food picture
        }

        readonly CatchTuning t;
        readonly float fallSpeed;
        float spawnIn;
        public readonly List<Item> Items = new List<Item>();
        public float BasketX { get; private set; } = 0.5f;
        public float BasketHalfWidth => t.BasketHalfWidth;
        public float BasketY => t.BasketY;
        public int Needed { get; }
        public int Caught { get; private set; }
        public int BadCatches { get; private set; }
        public int MaxBadCatches => t.MaxBadCatches;

        public CatchGame(CatchTuning tuning, float difficulty, int seed) : base(seed, tuning.Seconds)
        {
            t = tuning;
            Needed = Scale(t.Catches, difficulty, t.MinCatches, t.MaxCatches);
            fallSpeed = t.FallSpeed * (1f + (difficulty - 1f) * t.SpeedPerDifficulty);
        }

        public override float Progress => (float)Caught / Needed;

        protected override void Play(float dt, MinigameInput input)
        {
            float step = t.BasketSpeed * dt;
            if (input.UsePointer)
            {
                float d = input.PointerX - BasketX;
                BasketX += d > step ? step : d < -step ? -step : d;
            }
            else BasketX += input.AxisX * step;
            BasketX = BasketX < t.BasketHalfWidth ? t.BasketHalfWidth : BasketX > 1f - t.BasketHalfWidth ? 1f - t.BasketHalfWidth : BasketX;

            spawnIn -= dt;
            if (spawnIn <= 0f)
            {
                spawnIn = t.SpawnSeconds;
                Items.Add(new Item { X = Range(0.06f, 0.94f), Y = 1.05f, Snowball = Rng.NextDouble() < t.SnowballShare, Look = Rng.Next(4) });
            }

            for (int i = Items.Count - 1; i >= 0; i--)
            {
                var it = Items[i];
                float before = it.Y;
                it.Y -= fallSpeed * dt;
                if (before > t.BasketY && it.Y <= t.BasketY && System.Math.Abs(it.X - BasketX) <= t.BasketHalfWidth)
                {
                    Items.RemoveAt(i);
                    if (it.Snowball)
                    {
                        if (++BadCatches >= t.MaxBadCatches) { Lose(); return; }
                    }
                    else if (++Caught >= Needed) { Win(); return; }
                    continue;
                }
                if (it.Y < -0.1f) { Items.RemoveAt(i); continue; }
                Items[i] = it;
            }
        }
    }
}
