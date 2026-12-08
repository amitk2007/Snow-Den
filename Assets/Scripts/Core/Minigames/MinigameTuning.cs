using System;

namespace Core
{
    /// <summary>Every number of the van mini-games. The values live in <c>Assets/Data/Config/MinigameConfig.asset</c>;
    /// difficulty 1 is a normal device, up to 2 for the hardest, down to about 0.3 with all the eases.</summary>
    [Serializable]
    public sealed class MinigameTuning
    {
        public ArrowsTuning Arrows = new ArrowsTuning();
        public CatchTuning Catch = new CatchTuning();
    }

    /// <summary>Phone: type rows of arrows.</summary>
    [Serializable]
    public sealed class ArrowsTuning
    {
        public int Rows = 3;
        public float Length = 5f; // arrows per row at difficulty 1
        public int MinLength = 3;
        public int MaxLength = 9;
        public float Seconds = 40f;
    }

    /// <summary>Smart fridge: catch falling food in a basket, not snowballs.</summary>
    [Serializable]
    public sealed class CatchTuning
    {
        public float Catches = 8f; // food to catch at difficulty 1
        public int MinCatches = 5;
        public int MaxCatches = 18;
        public int MaxBadCatches = 3;
        public float FallSpeed = 0.35f; // board heights per second at difficulty 1
        public float SpeedPerDifficulty = 0.25f;
        public float SpawnSeconds = 0.8f;
        public float SnowballShare = 0.2f;
        public float BasketSpeed = 1.3f;
        public float BasketHalfWidth = 0.09f;
        public float BasketY = 0.1f;
        public float Seconds = 45f;
    }
}
