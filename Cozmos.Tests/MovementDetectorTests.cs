using Cozmos.Library.Vision;
using System.Drawing.Imaging;

namespace Cozmos.Tests
{
    /// <summary>Tests if he notices movement, with a real photo that is changed a little.</summary>
    [TestClass]
    public class MovementDetectorTests
    {
        private readonly MovementDetector _detector = new MovementDetector();

        [TestMethod]
        public void IgnoresNoiseAndBrightness()
        {
            for (int i = 0; i < 12; i++)
            {
                // The camera adjusts itself, and daylight gets darker all the time.
                Assert.IsFalse(_detector.Add(MakePhoto(1 - i * 0.03f, 0, i)));
            }
        }

        [TestMethod]
        public void IgnoresFlickeringBlackInTheDark()
        {
            // With his headlight on, only what is close is bright. Real photos showed black going from 17 to 20.
            for (int i = 0; i < 12; i++)
            {
                Assert.IsFalse(_detector.Add(MakeDarkPhoto(i % 4 < 2 ? 17 : 20, 100)));
            }
            Assert.IsFalse(_detector.Add(MakeDarkPhoto(17, 160)));
            Assert.IsTrue(_detector.Add(MakeDarkPhoto(17, 160)));
        }

        /// <summary>Something bright in front of a black room.</summary>
        private static byte[] MakeDarkPhoto(int black, int left)
        {
            using Bitmap photo = new Bitmap(320, 240, PixelFormat.Format24bppRgb);
            using (Graphics graphics = Graphics.FromImage(photo))
            {
                graphics.Clear(Color.FromArgb(black, black, black));
                graphics.FillRectangle(Brushes.Silver, left, 0, 110, 240);
            }
            using MemoryStream stream = new MemoryStream();
            photo.Save(stream, ImageFormat.Jpeg);
            return stream.ToArray();
        }

        [TestMethod]
        public void IgnoresOneBadPhoto()
        {
            _detector.Add(MakePhoto(1, 0, 1));
            Assert.IsFalse(_detector.Add(MakePhoto(1, 60, 2)));
            Assert.IsFalse(_detector.Add(MakePhoto(1, 0, 3)));
            Assert.IsFalse(_detector.Add(MakePhoto(1, 60, 4)));
        }

        [TestMethod]
        [DataRow(40)]
        [DataRow(120)]
        public void NoticesSomethingThatAppears(int size)
        {
            for (int i = 0; i < 6; i++)
            {
                Assert.IsFalse(_detector.Add(MakePhoto(1, 0, i)));
            }
            Assert.IsFalse(_detector.Add(MakePhoto(1, size, 7)));
            Assert.IsTrue(_detector.Add(MakePhoto(1, size, 8)));
        }

        /// <param name="brightness">1 is unchanged.</param>
        /// <param name="catSize">The size of a dark shape in the corner, in pixels, or 0 for none.</param>
        /// <param name="seed">Each number gives different noise.</param>
        private static byte[] MakePhoto(float brightness, int catSize, int seed)
        {
            Random random = new Random(seed);
            using Bitmap photo = new Bitmap(Path.Combine(AppContext.BaseDirectory, "TestData", "LampPhoto.jpg"));
            using Bitmap result = new Bitmap(photo.Width, photo.Height, PixelFormat.Format24bppRgb);
            for (int x = 0; x < photo.Width; x++)
            {
                for (int y = 0; y < photo.Height; y++)
                {
                    bool isCat = x < catSize && y < catSize;
                    Color color = isCat ? Color.FromArgb(30, 30, 30) : photo.GetPixel(x, y);
                    float noise = random.Next(-12, 13);
                    result.SetPixel(x, y, Color.FromArgb(
                        Change(color.R, brightness, noise), Change(color.G, brightness, noise), Change(color.B, brightness, noise)));
                }
            }
            using MemoryStream stream = new MemoryStream();
            result.Save(stream, ImageFormat.Jpeg);
            return stream.ToArray();
        }

        private static int Change(int value, float brightness, float noise)
        {
            return (int)Math.Clamp(value * brightness + noise, 0, 255);
        }
    }
}
