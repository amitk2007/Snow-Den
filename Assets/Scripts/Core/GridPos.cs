using System;

namespace Core
{
    /// <summary>A tile position on a district grid. Plain C#: no Unity types, so rules using it run in EditMode tests.</summary>
    public readonly struct GridPos : IEquatable<GridPos>
    {
        public readonly int X;
        public readonly int Y;

        public GridPos(int x, int y)
        {
            X = x;
            Y = y;
        }

        /// <summary>True when the position lies inside a grid of the given size.</summary>
        public bool IsInside(int width, int height)
        {
            return X >= 0 && Y >= 0 && X < width && Y < height;
        }

        /// <summary>Row-major index into a flat array of a grid with the given width.</summary>
        public int ToIndex(int width)
        {
            return Y * width + X;
        }

        public static GridPos FromIndex(int index, int width)
        {
            return new GridPos(index % width, index / width);
        }

        public bool Equals(GridPos other)
        {
            return X == other.X && Y == other.Y;
        }

        public override bool Equals(object obj)
        {
            return obj is GridPos other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }

        public override string ToString()
        {
            return $"({X}, {Y})";
        }

        public static bool operator ==(GridPos a, GridPos b)
        {
            return a.Equals(b);
        }

        public static bool operator !=(GridPos a, GridPos b)
        {
            return !a.Equals(b);
        }
    }
}
