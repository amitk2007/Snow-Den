using NUnit.Framework;

namespace Core.Tests
{
    public class GridPosTests
    {
        [Test]
        public void IndexRoundTrips()
        {
            const int width = 32;
            var pos = new GridPos(5, 7);

            int index = pos.ToIndex(width);

            Assert.AreEqual(7 * width + 5, index);
            Assert.AreEqual(pos, GridPos.FromIndex(index, width));
        }

        [TestCase(0, 0, true)]
        [TestCase(31, 31, true)]
        [TestCase(-1, 0, false)]
        [TestCase(0, 32, false)]
        public void IsInsideChecksBounds(int x, int y, bool expected)
        {
            Assert.AreEqual(expected, new GridPos(x, y).IsInside(32, 32));
        }
    }
}
