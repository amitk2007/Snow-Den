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
        public PlugTuning Plug = new PlugTuning();
        public FindXTuning FindX = new FindXTuning();
        public FlapTuning Flap = new FlapTuning();
        public SimonTuning Simon = new SimonTuning();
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

    /// <summary>USB stick: press when the sliding plug lines up with the port.</summary>
    [Serializable]
    public sealed class PlugTuning
    {
        public float Plugs = 3f; // plugs to push in at difficulty 1
        public int MinPlugs = 2;
        public int MaxPlugs = 5;
        public float Speed = 0.8f; // board widths per second at difficulty 1
        public float SpeedPerDifficulty = 0.3f;
        public float Window = 0.08f; // how close counts as lined up
        public float MissLockout = 0.3f; // seconds a press is ignored after a miss
        public float Seconds = 35f;
    }

    /// <summary>Tablet: click the one X in a grid of symbols.</summary>
    [Serializable]
    public sealed class FindXTuning
    {
        public float Rounds = 3f; // grids to clear at difficulty 1
        public int MinRounds = 2;
        public int MaxRounds = 5;
        public int StartGrid = 5; // cells per side in the first round
        public int GridStep = 1; // more cells per side each round
        public int Symbols = 4; // other symbols mixed in (pictures in MinigameArt)
        public int MaxMistakes = 3;
        public float Seconds = 40f;
    }

    /// <summary>Game controller: flap a snowflake through gaps between icicles.</summary>
    [Serializable]
    public sealed class FlapTuning
    {
        public float Gaps = 8f; // gaps to pass at difficulty 1
        public int MinGaps = 5;
        public int MaxGaps = 12;
        public float Gravity = 2.2f;
        public float FlapSpeed = 0.9f;
        public float GapSize = 0.32f;
        public float ScrollSpeed = 0.35f;
        public float ColumnSpacing = 0.5f;
        public float ColumnHalfWidth = 0.04f;
        public float FlakeX = 0.25f;
        public float FlakeRadius = 0.03f;
        public float Seconds = 50f;
    }

    /// <summary>Snowman with a webcam: repeat the lights it flashes.</summary>
    [Serializable]
    public sealed class SimonTuning
    {
        public int StartLength = 3;
        public float TargetLength = 6f; // longest sequence to repeat at difficulty 1
        public int MinTarget = 4;
        public int MaxTarget = 8;
        public float FlashSeconds = 0.45f;
        public float GapSeconds = 0.15f;
        public float PauseSeconds = 0.6f; // before each show
        public float Seconds = 60f;
    }
}
