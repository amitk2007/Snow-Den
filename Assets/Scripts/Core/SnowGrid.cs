using System.Collections.Generic;

namespace Core
{
    /// <summary>
    /// Snow depth per ground tile for one district. Only the host changes it. Tiles marked solid (buildings, walls)
    /// never hold snow and do not count towards the cleared share. A tile can instead hold an ice block: it takes no
    /// snow, blocks walking and loses one hit point per hit until it breaks. Changed tiles are remembered until taken.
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
        readonly byte[] block;
        readonly bool[] dirty;
        readonly List<int> dirtyList = new List<int>();
        int snowyAtStart;
        int clearedOfStart;
        readonly bool[] startedSnowy;

        public SnowGrid(int width, int height, int maxDepth)
        {
            Width = width;
            Height = height;
            MaxDepth = maxDepth < 1 ? 1 : (maxDepth > 7 ? 7 : maxDepth); // depth is packed into three bits
            int n = width * height;
            depth = new byte[n];
            solid = new bool[n];
            protectedTiles = new bool[n];
            ice = new bool[n];
            salt = new bool[n];
            block = new byte[n];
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
        public int BlockAt(int index) => block[index];
        public int BlockAt(int x, int y) => IsInside(x, y) ? block[Index(x, y)] : 0;

        /// <summary>Most hit points an ice block can have (it is packed into three bits).</summary>
        public const int MaxBlock = 7;

        /// <summary>Can a player who wades through snow up to <paramref name="wadeDepth"/> stand on this tile?</summary>
        public bool CanWalk(int x, int y, int wadeDepth)
        {
            if (!IsInside(x, y)) return false;
            int i = Index(x, y);
            return block[i] == 0 && depth[i] <= wadeDepth;
        }

        /// <summary>
        /// Would a round body of <paramref name="radius"/> moving from (fromX, fromY) to (x, y) push further into a tile
        /// it cannot walk on? Moving out of (or along) snow that landed on the player is always allowed. A blocked tile
        /// also reaches <paramref name="topGap"/> tiles up into the row above, because its raised top is drawn there.
        /// </summary>
        public bool BlocksMove(float x, float y, float radius, float fromX, float fromY, int wadeDepth, float topGap = 0f)
        {
            int x0 = Floor(x - radius), x1 = Floor(x + radius), y0 = Floor(y - radius - topGap), y1 = Floor(y + radius);
            for (int ty = y0; ty <= y1; ty++)
            for (int tx = x0; tx <= x1; tx++)
            {
                if (CanWalk(tx, ty, wadeDepth)) continue;
                float now = Overlap(x, y, radius, tx, ty, topGap);
                if (now <= 0f) continue;
                if (now > Overlap(fromX, fromY, radius, tx, ty, topGap) + 1e-4f) return true;
            }
            return false;
        }

        /// <summary>
        /// When a step along one axis is blocked by a wall the circle only grazes (a corner, or a corridor wall the feet
        /// poke into), the smallest sideways shift (across the step, at most <paramref name="maxNudge"/>) that lets the
        /// step through. 0 when the step is free or no shift that small helps. The caller steers that way, so walking
        /// into a corridor or past a corner slides round it instead of stopping dead.
        /// </summary>
        public float NudgeAround(float x, float y, float radius, float stepX, float stepY, int wadeDepth, float topGap,
            float maxNudge)
        {
            if (!BlocksMove(x + stepX, y + stepY, radius, x, y, wadeDepth, topGap)) return 0f;
            bool horizontal = System.Math.Abs(stepX) >= System.Math.Abs(stepY);
            const float step = 0.02f;
            for (float o = step; o <= maxNudge + 1e-4f; o += step)
            {
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    float ox = horizontal ? 0f : o * sign, oy = horizontal ? o * sign : 0f;
                    if (BlocksMove(x + ox, y + oy, radius, x, y, wadeDepth, topGap)) continue;
                    if (BlocksMove(x + ox + stepX, y + oy + stepY, radius, x + ox, y + oy, wadeDepth, topGap)) continue;
                    return o * sign;
                }
            }
            return 0f;
        }

        /// <summary>How far a circle reaches into a tile's box (its top raised by gap); 0 or less when apart.</summary>
        static float Overlap(float cx, float cy, float r, int tx, int ty, float gap)
        {
            float left = tx, right = tx + 1, bottom = ty, top = ty + 1 + gap;
            float nx = System.Math.Max(left, System.Math.Min(cx, right));
            float ny = System.Math.Max(bottom, System.Math.Min(cy, top));
            float dx = cx - nx, dy = cy - ny;
            if (dx == 0f && dy == 0f)
            {
                // Centre inside the box: deeper the further it is from the nearest edge.
                float edge = System.Math.Min(System.Math.Min(cx - left, right - cx), System.Math.Min(cy - bottom, top - cy));
                return r + edge;
            }
            return r - (float)System.Math.Sqrt(dx * dx + dy * dy);
        }

        static int Floor(float v) => (int)System.Math.Floor(v);

        bool IsClear(int i) => depth[i] == 0 && block[i] == 0;

        /// <summary>Sets up a tile before play: starting depth, solid and protected flags. Counts the start snow.</summary>
        public void SetupTile(int x, int y, int startDepth, bool isSolid, bool isProtected, int iceBlock = 0)
        {
            int i = Index(x, y);
            solid[i] = isSolid;
            protectedTiles[i] = isProtected;
            block[i] = (byte)(isSolid || isProtected ? 0 : ClampBlock(iceBlock));
            depth[i] = (byte)(isSolid || block[i] > 0 ? 0 : Clamp(startDepth));
            startedSnowy[i] = !IsClear(i);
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
                if (IsClear(i)) clearedOfStart++;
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
            if (solid[i] || protectedTiles[i] || block[i] > 0) return 0;
            int before = depth[i];
            int limit = cap < MaxDepth ? cap : MaxDepth;
            if (before >= limit) return 0;
            int after = before + amount;
            if (after > limit) after = limit;
            Write(i, after);
            return after - before;
        }

        public void SetDepth(int index, int value) => Write(index, Clamp(value));

        /// <summary>Takes up to <paramref name="amount"/> hit points off an ice block; returns how many it lost.</summary>
        public int Chip(int x, int y, int amount)
        {
            if (!IsInside(x, y) || amount <= 0) return 0;
            int i = Index(x, y);
            int before = block[i];
            if (before == 0) return 0;
            int after = before - amount;
            if (after < 0) after = 0;
            WriteBlock(i, after);
            return before - after;
        }

        void WriteBlock(int i, int value)
        {
            if (solid[i]) value = 0;
            if (block[i] == value) return;
            bool wasClear = IsClear(i);
            block[i] = (byte)value;
            if (value > 0) { depth[i] = 0; salt[i] = false; }
            Recount(i, wasClear);
            MarkDirty(i);
        }

        void Recount(int i, bool wasClear)
        {
            if (!startedSnowy[i]) return;
            bool now = IsClear(i);
            if (wasClear && !now) clearedOfStart--;
            if (!wasClear && now) clearedOfStart++;
        }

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
            bool wasClear = IsClear(i);
            depth[i] = (byte)value;
            Recount(i, wasClear);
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

        /// <summary>
        /// Packs one tile into a byte: bits 0-2 depth, bits 3-5 ice block hit points, bit 6 ice, bit 7 salt.
        /// </summary>
        public byte Packed(int i) => (byte)(depth[i] | (block[i] << 3) | (ice[i] ? 0x40 : 0) | (salt[i] ? 0x80 : 0));

        /// <summary>
        /// A fingerprint of every tile (FNV-1a over the packed bytes). Two grids with the same checksum hold the same
        /// snow; the host sends it so clients can spot a grid that went out of step.
        /// </summary>
        public uint Checksum()
        {
            uint h = 2166136261;
            for (int i = 0; i < Count; i++)
            {
                h ^= Packed(i);
                h *= 16777619;
            }
            return h;
        }

        public void SetPacked(int i, byte value)
        {
            WriteBlock(i, (value >> 3) & 0x07);
            Write(i, Clamp(value & 0x07));
            SetIce(i, (value & 0x40) != 0);
            SetSalt(i, (value & 0x80) != 0);
        }

        int Clamp(int value) => value < 0 ? 0 : (value > MaxDepth ? MaxDepth : value);
        static int ClampBlock(int value) => value < 0 ? 0 : (value > MaxBlock ? MaxBlock : value);
    }
}
