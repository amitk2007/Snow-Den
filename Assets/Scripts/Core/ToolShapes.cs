using System.Collections.Generic;

namespace Core
{
    public enum ToolShape : byte { Single, Line, Cone, Wide }

    /// <summary>Which tiles a tool hits, from the tile in front of the player and the facing direction.</summary>
    public static class ToolShapes
    {
        /// <param name="front">The first tile hit (the tile the player aims at).</param>
        /// <param name="dx">Facing x (-1, 0, 1).</param>
        /// <param name="dy">Facing y (-1, 0, 1).</param>
        public static void Tiles(ToolShape shape, GridPos front, int dx, int dy, int reach, List<GridPos> into)
        {
            if (dx == 0 && dy == 0) dy = -1;
            if (reach < 1) reach = 1;
            int sx = -dy, sy = dx; // sideways
            switch (shape)
            {
                case ToolShape.Single:
                    into.Add(front);
                    break;
                case ToolShape.Line:
                    for (int k = 0; k < reach; k++) into.Add(new GridPos(front.X + dx * k, front.Y + dy * k));
                    break;
                case ToolShape.Wide:
                    for (int k = 0; k < reach; k++)
                    for (int s = -1; s <= 1; s++)
                        into.Add(new GridPos(front.X + dx * k + sx * s, front.Y + dy * k + sy * s));
                    break;
                case ToolShape.Cone:
                    for (int k = 0; k < reach; k++)
                    {
                        int half = k / 2 + (k > 0 ? 1 : 0);
                        for (int s = -half; s <= half; s++)
                            into.Add(new GridPos(front.X + dx * k + sx * s, front.Y + dy * k + sy * s));
                    }
                    break;
            }
        }

        /// <summary>Rounds an aim vector to one of the four facing directions.</summary>
        public static void Facing(float ax, float ay, out int dx, out int dy)
        {
            if (ax * ax + ay * ay < 1e-6f) { dx = 0; dy = -1; return; }
            if (System.Math.Abs(ax) >= System.Math.Abs(ay)) { dx = ax > 0 ? 1 : -1; dy = 0; }
            else { dx = 0; dy = ay > 0 ? 1 : -1; }
        }
    }
}
