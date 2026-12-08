using System;
using System.Collections.Generic;

namespace Core
{
    /// <summary>Smart watch: notes fall in four lanes (up, right, down, left) to a line; press the lane's direction as
    /// a note reaches it. A note that passes, or a press with no note there, is a miss; too many misses lose.</summary>
    public sealed class RhythmGame : Minigame
    {
        public enum NoteState : byte { Falling, Hit, Missed }

        public struct Note
        {
            public int Lane;
            public float Time; // clock time it reaches the line
            public NoteState State;
        }

        readonly RhythmTuning t;
        int resolved;

        public readonly List<Note> Notes = new List<Note>();
        public float Clock { get; private set; }
        public float FallSeconds => t.FallSeconds;
        public float HitWindow => t.HitWindow;
        public int Misses { get; private set; }
        public int MaxMisses => t.MaxMisses;
        public int Hits { get; private set; }
        /// <summary>Lane and clock of the last press, for a short flash.</summary>
        public int LastLane { get; private set; } = -1;
        public bool LastWasHit { get; private set; }
        public int Presses { get; private set; }

        public RhythmGame(RhythmTuning tuning, float difficulty, int seed) : base(seed, tuning.Seconds)
        {
            t = tuning;
            int count = Scale(t.Notes, difficulty, t.MinNotes, t.MaxNotes);
            float gap = Math.Max(t.MinNoteGap, t.NoteGap / Math.Max(0.1f, difficulty));
            int lane = -1;
            for (int i = 0; i < count; i++)
            {
                int next = Rng.Next(4);
                if (next == lane) next = (next + 1 + Rng.Next(3)) % 4; // no long runs in one lane
                lane = next;
                Notes.Add(new Note { Lane = lane, Time = t.FallSeconds + i * gap });
            }
        }

        public override float Progress => (float)resolved / Notes.Count;

        protected override void Play(float dt, MinigameInput input)
        {
            Clock += dt;

            if (input.DirPressed)
            {
                int lane = input.DirY > 0 ? 0 : input.DirX > 0 ? 1 : input.DirY < 0 ? 2 : input.DirX < 0 ? 3 : -1;
                if (lane >= 0)
                {
                    Presses++;
                    LastLane = lane;
                    LastWasHit = false;
                    for (int i = 0; i < Notes.Count; i++)
                    {
                        var n = Notes[i];
                        if (n.State != NoteState.Falling || n.Lane != lane || Math.Abs(n.Time - Clock) > t.HitWindow) continue;
                        n.State = NoteState.Hit;
                        Notes[i] = n;
                        Hits++;
                        resolved++;
                        LastWasHit = true;
                        break;
                    }
                    if (!LastWasHit && Miss()) return;
                }
            }

            for (int i = 0; i < Notes.Count; i++)
            {
                var n = Notes[i];
                if (n.State != NoteState.Falling || Clock - n.Time <= t.HitWindow) continue;
                n.State = NoteState.Missed;
                Notes[i] = n;
                resolved++;
                if (Miss()) return;
            }
            if (resolved >= Notes.Count) Win();
        }

        /// <summary>Counts a miss; true when it lost the game.</summary>
        bool Miss()
        {
            if (++Misses < t.MaxMisses) return false;
            Lose();
            return true;
        }
    }
}
