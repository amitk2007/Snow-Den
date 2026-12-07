using System.Collections.Generic;

namespace Core
{
    /// <summary>
    /// Snow depth per ground tile for one district. Only the host changes it. Tiles marked solid (buildings, walls)
    /// never hold snow and do not count towards the cleared share. Changed tiles are remembered until taken.
    /// </summary>
    public sealed class SnowGrid
    {
        public int Width { get; }
        public int Height { get; }
        public int MaxDepth { get; }

        readonly byte[] depth;
        readonly bool[] solid;
        readonly bool[] protectedTiles;
        readonly bool[] ice;
        readonly bool[] salt;
        readonly bool[] dirty;
        readonly List<int> dirtyList = new List<int>();
        int snowyAtStart;
        int clearedOfStart;
        readonly bool[] startedSnowy;

        public SnowGrid(int width, int height, int maxDepth)
        {
            Width = width;
            Height = height;
            MaxDepth = maxDepth;
            int n = width * height;
            depth = new byte[n];
            solid = new bool[n];
            protectedTiles = new bool[n];
            ice = new bool[n];
            salt = new bool[n];
            dirty = new bool[n];
            startedSnowy = new bool[n];
        }

        public int Count => Width * Height;

        public bool IsInside(int x, int y) => x >= 0 && y >= 0 && x < Width && y < Height;
        public bool IsInside(GridPos p) => IsInside(p.X, p.Y);
        public int Index(int x, int y) => y * Width + x;

        public int Get(int x, int y) => IsInside(x, y) ? depth[Index(x, y)] : 0;
        public int Get(int index) => depth[index];
        public bool IsSolid(int x, int y) => !IsInside(x, y) || solid[Index(x, y)];
        public bool IsProtected(int x, int y) => IsInside(x, y) && protectedTiles[Index(x, y)];
        public bool IsIce(int index) => ice[index];
        public bool IsIce(int x, int y) => IsInside(x, y) && ice[Index(x, y)];
        public bool IsSalted(int index) => salt[index];

        /// <summary>Sets up a tile before play: starting depth, solid and protected flags. Counts the start snow.</summary>
        public void SetupTile(int x, int y, int startDepth, bool isSolid, bool isProtected)
        {
            int i = Index(x, y);
            solid[i] = isSolid;
            protectedTiles[i] = isProtected;
            depth[i] = (byte)(isSolid ? 0 : Clamp(startDepth));
            startedSnowy[i] = depth[i] > 0;
        }

        /// <summary>Call once after all SetupTile calls (and after loading saved depths).</summary>
        public void RecountStart()
        {
            snowyAtStart = 0;
            clearedOfStart = 0;
            for (int i = 0; i < depth.Length; i++)
            {
                if (!startedSnowy[i]) continue;
                snowyAtStart++;
                if (depth[i] == 0) clearedOfStart++;
            }
        }

        public bool StartedSnowy(int index) => startedSnowy[index];
        public void MarkStartedSnowy(int index, bool value) => startedSnowy[index] = value;

        /// <summary>Share of the tiles that had snow at the start which are now clear, 0..1.</summary>
        public float ClearedShare => snowyAtStart == 0 ? 1f : (float)clearedOfStart / snowyAtStart;

        public int SnowyAtStart => snowyAtStart;

        /// <summary>Lowers a tile by up to <paramref name="amount"/>; returns how much snow was removed.</summary>
        public int Lower(int x, int y, int amount)
        {
            if (!IsInside(x, y) || amount <= 0) return 0;
            int i = Index(x, y);
            int before = depth[i];
            if (before == 0) return 0;
            int after = before - amount;
            if (after < 0) after = 0;
            Write(i, after);
            return before - after;
        }

        /// <summary>Adds snow to a tile, up to <paramref name="cap"/>. Solid and protected tiles take none.</summary>
        public int Raise(int x, int y, int amount, int cap)
        {
            if (!IsInside(x, y) || amount <= 0) return 0;
            int i = Index(x, y);
            if (solid[i] || protectedTiles[i]) return 0;
            int before = depth[i];
            int limit = cap < MaxDepth ? cap : MaxDepth;
            if (before >= limit) return 0;
            int after = before + amount;
            if (after > limit) after = limit;
            Write(i, after);
            return after - before;
        }

        public void SetDepth(int index, int value) => Write(index, Clamp(value));

        public void SetIce(int index, bool value)
        {
            if (ice[index] == value) return;
            ice[index] = value;
            MarkDirty(index);
        }

        public void SetSalt(int index, bool value)
        {
            if (salt[index] == value) return;
            salt[index] = value;
            MarkDirty(index);
        }

        void Write(int i, int value)
        {
            if (solid[i]) value = 0;
            int before = depth[i];
            if (before == value) return;
            if (startedSnowy[i])
            {
                if (before == 0) clearedOfStart--;
                if (value == 0) clearedOfStart++;
            }
            depth[i] = (byte)value;
            if (value == 0) salt[i] = false;
            MarkDirty(i);
        }

        void MarkDirty(int i)
        {
            if (dirty[i]) return;
            dirty[i] = true;
            dirtyList.Add(i);
        }

        public bool HasChanges => dirtyList.Count > 0;

        /// <summary>Moves the changed tile indices into <paramref name="into"/> and forgets them.</summary>
        public void TakeChanges(List<int> into)
        {
            for (int k = 0; k < dirtyList.Count; k++)
            {
                into.Add(dirtyList[k]);
                dirty[dirtyList[k]] = false;
            }
            dirtyList.Clear();
        }

        /// <summary>Packs depth, ice and salt into one byte per tile: bits 0-3 depth, bit 6 ice, bit 7 salt.</summary>
        public byte Packed(int i) => (byte)(depth[i] | (ice[i] ? 0x40 : 0) | (salt[i] ? 0x80 : 0));

        public void SetPacked(int i, byte value)
        {
            Write(i, Clamp(value & 0x0F));
            SetIce(i, (value & 0x40) != 0);
            SetSalt(i, (value & 0x80) != 0);
        }

        int Clamp(int value) => value < 0 ? 0 : (value > MaxDepth ? MaxDepth : value);
    }
}
