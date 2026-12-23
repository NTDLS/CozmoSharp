using System.Drawing;
using Cozmos.Library.Face;
using Icon = Cozmos.Library.Face.Icon;

namespace Cozmos.Tests
{
    [TestClass]
    public class ScreenTests
    {
        [TestMethod]
        public void EveryIconHasADrawingThatFits()
        {
            foreach (Icon icon in Enum.GetValues<Icon>())
            {
                ScreenImage image = IconPainter.Draw(icon);
                Assert.IsGreaterThan(50, CountPixels(image), icon.ToString());
                Assert.IsTrue(ScreenEncoder.Fits(image), icon.ToString());
            }
        }

        [TestMethod]
        public void ShortTextStandsStill()
        {
            foreach (string text in new[] { "Hi", "Hello Josh!", "I like the red ball" })
            {
                List<ScreenImage> frames = TextPainter.Draw(text, 90);
                Assert.HasCount(90, frames);
                Assert.IsTrue(frames.All(frame => frame == frames[0]), text);
                Assert.IsGreaterThan(50, CountPixels(frames[0]), text);
            }
        }

        [TestMethod]
        public void LongTextScrollsToTheEnd()
        {
            List<ScreenImage> frames = TextPainter.Draw("This is a much longer message that has to scroll", 30);
            Assert.IsGreaterThan(200, frames.Count);
            Assert.AreEqual(0, CountPixels(frames[0]));
            Assert.IsGreaterThan(200, CountPixels(frames[frames.Count / 2]));
            Assert.AreEqual(0, CountPixels(frames[^1]));
        }

        [TestMethod]
        public void TextWithNothingInItIsBlank()
        {
            Assert.AreEqual(0, CountPixels(TextPainter.Draw(" \r\n ", 5)[0]));
        }

        [TestMethod]
        public void PicturesKeepTheirShape()
        {
            // A white square on the left half of a wide black picture.
            using Bitmap picture = new Bitmap(256, 64);
            using (Graphics graphics = Graphics.FromImage(picture))
            {
                graphics.Clear(Color.Black);
                graphics.FillRectangle(Brushes.White, 0, 0, 128, 64);
            }
            ScreenImage image = PictureConverter.Convert(picture);
            Assert.IsTrue(image.GetPixel(10, 16));
            Assert.IsFalse(image.GetPixel(100, 16));
            Assert.AreEqual(64 * 32, CountPixels(image), 64);
        }

        [TestMethod]
        [DataRow(1, 1)]
        [DataRow(3000, 5)]
        [DataRow(5, 3000)]
        [DataRow(640, 480)]
        public void AnyPictureFits(int width, int height)
        {
            Random random = new Random(1);
            using Bitmap picture = new Bitmap(width, height);
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    picture.SetPixel(x, y, random.Next(2) == 0 ? Color.White : Color.Black);
                }
            }
            Assert.IsTrue(ScreenEncoder.Fits(PictureConverter.Convert(picture)));
        }

        private static int CountPixels(ScreenImage image)
        {
            int count = 0;
            for (int x = 0; x < ScreenImage.Width; x++)
            {
                for (int y = 0; y < ScreenImage.Height; y++)
                {
                    count += image.GetPixel(x, y) ? 1 : 0;
                }
            }
            return count;
        }
    }
}
