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
        public RhythmTuning Rhythm = new RhythmTuning();
        public SpinLockTuning SpinLock = new SpinLockTuning();
        public TypingTuning Typing = new TypingTuning();
        public CablesTuning Cables = new CablesTuning();
        public MazeTuning Maze = new MazeTuning();
    }

    /// <summary>Phone: type rows of arrows.</summary>
    [Serializable]
    public sealed class ArrowsTuning
    {
        public int Rows = 5;
        public float Length = 5f; // arrows per row at difficulty 1
        public int MinLength = 3;
        public int MaxLength = 9;
        public float Seconds = 50f;
    }

    /// <summary>Smart fridge: catch falling food in a basket, not snowballs.</summary>
    [Serializable]
    public sealed class CatchTuning
    {
        public float Catches = 14f; // food to catch at difficulty 1
        public int MinCatches = 5;
        public int MaxCatches = 24;
        public int MaxBadCatches = 3;
        public float FallSpeed = 0.35f; // board heights per second at difficulty 1
        public float SpeedPerDifficulty = 0.25f;
        public float SpawnSeconds = 0.8f;
        public float SnowballShare = 0.2f;
        public float BasketSpeed = 1.3f;
        public float BasketHalfWidth = 0.09f;
        public float BasketY = 0.1f;
        public float Seconds = 50f;
    }

    /// <summary>USB stick: press when the sliding plug lines up with the port.</summary>
    [Serializable]
    public sealed class PlugTuning
    {
        public float Plugs = 5f; // plugs to push in at difficulty 1
        public int MinPlugs = 2;
        public int MaxPlugs = 8;
        public float Speed = 0.8f; // board widths per second at difficulty 1
        public float SpeedPerDifficulty = 0.3f;
        public float Window = 0.08f; // how close counts as lined up
        public float MissLockout = 0.3f; // seconds a press is ignored after a miss
        public float Seconds = 45f;
    }

    /// <summary>Tablet: click the one X in a grid of symbols.</summary>
    [Serializable]
    public sealed class FindXTuning
    {
        public float Rounds = 5f; // grids to clear at difficulty 1
        public int MinRounds = 2;
        public int MaxRounds = 7;
        public int StartGrid = 5; // cells per side in the first round
        public int GridStep = 1; // more cells per side each round
        public int Symbols = 4; // other symbols mixed in (pictures in MinigameArt)
        public int MaxMistakes = 3;
        public float Seconds = 50f;
    }

    /// <summary>Game controller: flap a snowflake through gaps between icicles.</summary>
    [Serializable]
    public sealed class FlapTuning
    {
        public float Gaps = 14f; // gaps to pass at difficulty 1
        public int MinGaps = 5;
        public int MaxGaps = 20;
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
        public float TargetLength = 7f; // longest sequence to repeat at difficulty 1
        public int MinTarget = 4;
        public int MaxTarget = 9;
        public float FlashSeconds = 0.45f;
        public float GapSeconds = 0.15f;
        public float PauseSeconds = 0.6f; // before each show
        public float Seconds = 75f;
    }

    /// <summary>Smart watch: notes fall in four lanes; press the lane's direction as each reaches the line.</summary>
    [Serializable]
    public sealed class RhythmTuning
    {
        public float Notes = 40f; // notes at difficulty 1
        public int MinNotes = 12;
        public int MaxNotes = 60;
        public float NoteGap = 0.6f; // seconds between notes at difficulty 1
        public float MinNoteGap = 0.35f;
        public float FallSeconds = 1.6f; // seconds from the top to the line
        public float HitWindow = 0.12f; // seconds either side of the line that count
        public int MaxMisses = 5;
        public float Seconds = 50f;
    }

    /// <summary>Hard drive: stop each spinning ring with its gap at the top.</summary>
    [Serializable]
    public sealed class SpinLockTuning
    {
        public float Rings = 5f; // rings at difficulty 1
        public int MinRings = 2;
        public int MaxRings = 7;
        public float Speed = 140f; // degrees per second at difficulty 1
        public float SpeedPerDifficulty = 0.3f;
        public float SpeedPerRing = 0.1f; // each outer ring this much faster
        public float Window = 14f; // degrees from the top that count
        public float MissSpeedUp = 1.15f; // a miss makes that ring this much faster
        public float MaxSpeed = 400f;
        public float Seconds = 45f;
    }

    /// <summary>Laptop: type the words.</summary>
    [Serializable]
    public sealed class TypingTuning
    {
        public float Words = 10f; // words at difficulty 1
        public int MinWords = 3;
        public int MaxWords = 14;
        public float Seconds = 45f;
        public string[] WordList =
        {
            "snow", "frost", "sleet", "igloo", "mitten", "scarf", "shovel", "sled", "flake", "slush", "boots", "cocoa",
            "winter", "icicle", "pixel", "robot", "cable", "modem", "wifi", "phone", "laptop", "router", "gadget",
            "data", "byte", "code", "chip", "laser", "server", "cookie",
        };
    }

    /// <summary>Server blade: connect each coloured plug to the socket of its colour.</summary>
    [Serializable]
    public sealed class CablesTuning
    {
        public float Boards = 3f; // boards to wire at difficulty 1
        public int MinBoards = 1;
        public int MaxBoards = 5;
        public int Cables = 4; // plugs per board (one colour each from MinigameArt.cableColours)
        public int MaxMistakes = 3;
        public float Seconds = 50f;
    }

    /// <summary>Robot vacuum: steer through a small maze and eat every dust speck.</summary>
    [Serializable]
    public sealed class MazeTuning
    {
        public float Runs = 2f; // mazes to clean at difficulty 1
        public int MinRuns = 1;
        public int MaxRuns = 3;
        public float Seconds = 55f;
        /// <summary>Hand-made mazes, rows top to bottom split by '/': '#' wall, '.' dust, 'S' start.</summary>
        public string[] Layouts =
        {
            "#########/#S......#/#.##.##.#/#.#...#.#/#.##.##.#/#.......#/#########",
            "#########/#S#.....#/#.#.###.#/#...#...#/###.#.#.#/#.....#.#/#########",
            "#########/#S..#...#/#.#.#.#.#/#.#...#.#/#.#####.#/#.......#/#########",
            "#########/#.......#/#.#.#.#.#/#...S...#/#.#.#.#.#/#.......#/#########",
            "#########/#S....#.#/####..#.#/#.....#.#/#.###...#/#.......#/#########",
        };
    }
}
