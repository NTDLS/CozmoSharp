using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using Cozmos.Library.Vision;

namespace Cozmos.Tests
{
    /// <summary>Draws a marker into a pretend photo, and looks for it there.</summary>
    [TestClass]
    public class CubeFinderTests
    {
        /// <summary>The lamp above its bar.</summary>
        private static readonly string[] Lamp =
        {
            "..####################..",
            ".######################.",
            "########################",
            "###..................###",
            "###..................###",
            "###......###.###.....###",
            "###.....#########....###",
            "###....##..##..###...###",
            "###...##..##....###..###",
            "###..##..##...#####..###",
            "###..###..##.######..###",
            "###...###..##..###...###",
            "###....###..#####....###",
            "###.....###..###.....###",
            "###......###..#......###",
            "###.......###........###",
            "###........#.........###",
            "###..#######.######..###",
            "###..#######.######..###",
            "###..................###",
            "###..................###",
            "########################",
            ".######################.",
            "..####################.."
        };

        [TestMethod]
        [DataRow(RotateFlipType.RotateNoneFlipNone, true)]
        [DataRow(RotateFlipType.Rotate180FlipNone, true)]
        [DataRow(RotateFlipType.RotateNoneFlipX, true)]  // two sides of the cube show it as in a mirror
        [DataRow(RotateFlipType.Rotate90FlipNone, false)]
        [DataRow(RotateFlipType.Rotate270FlipNone, false)]
        public void KnowsWhichCubeItIsAndIfItCanBePickedUp(RotateFlipType turn, bool canBePickedUp)
        {
            SeenCube cube = CubeFinder.Find(TakePhoto(160, 48, turn), 0).Single();
            Assert.AreEqual(Cube.Lamp, cube.Cube);
            Assert.AreEqual(canBePickedUp, cube.CanBePickedUp);
        }

        [TestMethod]
        [DataRow(80, 72, 14.9f, 110)]
        [DataRow(160, 48, 0, 166)]
        [DataRow(240, 32, -14.9f, 248)]
        public void KnowsWhereItIs(int column, int size, float degreesLeft, float distanceMm)
        {
            SeenCube cube = CubeFinder.Find(TakePhoto(column, size, RotateFlipType.RotateNoneFlipNone), 0).Single();
            Assert.AreEqual(degreesLeft, cube.DegreesLeft, 1);
            Assert.AreEqual(distanceMm, cube.DistanceMm, distanceMm * 0.1f);
        }

        /// <summary>Cozmo took this one himself. Everything but the cube is painted over.</summary>
        [TestMethod]
        public void FindsARealCube()
        {
            SeenCube cube = CubeFinder.Find(ReadPhoto("LampPhoto.jpg"), 0).Single();
            Assert.AreEqual(Cube.Lamp, cube.Cube);
            Assert.IsTrue(cube.CanBePickedUp);
            Assert.AreEqual(1, cube.DegreesLeft, 1);
        }

        [TestMethod]
        public void KnowsIfHeHoldsACube()
        {
            Assert.AreEqual(Cube.Lamp, CubeFinder.FindHeld(ReadPhoto("HeldLampPhoto.jpg"))?.Cube);
            Assert.IsNull(CubeFinder.FindHeld(ReadPhoto("LampPhoto.jpg")));  // this one is on the table
        }

        private static byte[] ReadPhoto(string name)
        {
            return File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "TestData", name));
        }

        [TestMethod]
        public void IsNotFooledByOtherSquares()
        {
            Assert.IsEmpty(CubeFinder.Find(TakePhoto(160, 0, RotateFlipType.RotateNoneFlipNone), 0));
        }

        /// <param name="column">The middle of the marker.</param>
        /// <param name="size">The width of the marker in pixels, or 0 for none.</param>
        /// <param name="turn">How the cube lies.</param>
        private static byte[] TakePhoto(int column, int size, RotateFlipType turn)
        {
            using Bitmap marker = new Bitmap(Lamp.Length, Lamp.Length);
            for (int row = 0; row < Lamp.Length; row++)
            {
                for (int x = 0; x < Lamp.Length; x++)
                {
                    marker.SetPixel(x, row, Lamp[row][x] == '#' ? Color.FromArgb(40, 40, 40) : Color.LightGray);
                }
            }
            marker.RotateFlip(turn);

            using Bitmap photo = new Bitmap(Camera.Width, Camera.Height);
            using Graphics graphics = Graphics.FromImage(photo);
            graphics.Clear(Color.LightGray);
            graphics.FillRectangle(Brushes.Black, 10, 10, 40, 40);
            graphics.DrawRectangle(new Pen(Color.Black, 5), 260, 15, 40, 40);
            if (size > 0)
            {
                graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
                graphics.PixelOffsetMode = PixelOffsetMode.Half;  // avoids a shift by half a square
                graphics.DrawImage(marker, column - size / 2, 120 - size / 2, size, size);
            }

            using MemoryStream stream = new MemoryStream();
            photo.Save(stream, ImageFormat.Jpeg);
            return stream.ToArray();
        }
    }
}
