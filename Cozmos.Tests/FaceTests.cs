using Cozmos.Library.Face;

namespace Cozmos.Tests
{
    [TestClass]
    public class FaceTests
    {
        /// <summary>Each line of the file is a name, the pixels, and what PyCozmo encodes them to.</summary>
        [TestMethod]
        public void EncodesImagesLikePyCozmo()
        {
            string[] lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "TestData", "ScreenImages.txt"));
            Assert.IsNotEmpty(lines);
            foreach (string line in lines)
            {
                string[] parts = line.Split(' ');
                byte[] pixels = Convert.FromHexString(parts[1]);
                ScreenImage image = new ScreenImage();
                for (int i = 0; i < ScreenImage.Width * ScreenImage.Height; i++)
                {
                    bool isOn = (pixels[i / 8] & (0x80 >> (i % 8))) != 0;
                    image.SetPixel(i % ScreenImage.Width, i / ScreenImage.Width, isOn);
                }
                string encoded = Convert.ToHexString(ScreenEncoder.Encode(image)).ToLowerInvariant();
                Assert.AreEqual(parts[2], encoded, parts[0]);
            }
        }

        [TestMethod]
        [DataRow(Emotion.Neutral, 8, 30)]
        [DataRow(Emotion.Happy, 8, 30)]
        [DataRow(Emotion.Excited, 8, 30)]
        [DataRow(Emotion.Sad, 8, 30)]
        [DataRow(Emotion.Angry, 6, 16)]
        [DataRow(Emotion.Surprised, 6, 16)]
        [DataRow(Emotion.Scared, 18, 60)]
        [DataRow(Emotion.Curious, 8, 30)]
        [DataRow(Emotion.Bored, 8, 30)]
        [DataRow(Emotion.Sleepy, 8, 40)]
        public void EyesBlinkAndStayOnTheScreen(Emotion emotion, int minBlinks, int maxBlinks)
        {
            Eyes eyes = new Eyes(new Random(1)) { Emotion = emotion };
            for (int i = 0; i < 30; i++)
            {
                eyes.DrawNextFrame();  // changing from neutral
            }

            int openEyes = CountPixels(EyePainter.Draw(EyeStyle.Get(emotion), 1, 0, 0));
            int blinks = 0;
            bool wasClosed = false;
            for (int i = 0; i < 30 * 60; i++)
            {
                ScreenImage image = eyes.DrawNextFrame();
                int pixels = CountPixels(image);
                bool isClosed = pixels < openEyes * 0.6;
                if (isClosed && !wasClosed)
                {
                    blinks++;
                }
                wasClosed = isClosed;

                Assert.IsGreaterThan(0, pixels, "The eyes must never disappear.");
                Assert.IsLessThanOrEqualTo(openEyes, pixels, "The eyes must never grow.");
                for (int y = 0; y < ScreenImage.Height; y++)
                {
                    Assert.IsFalse(image.GetPixel(0, y) || image.GetPixel(ScreenImage.Width - 1, y),
                        "The eyes must not reach the sides.");
                }
            }
            Assert.IsTrue(blinks >= minBlinks && blinks <= maxBlinks, $"{blinks} blinks in a minute");
        }

        [TestMethod]
        public void NoEmotionIsCutOffByTheTopOrBottom()
        {
            foreach (Emotion emotion in Enum.GetValues<Emotion>())
            {
                EyeStyle style = EyeStyle.Get(emotion);
                int middle = CountPixels(EyePainter.Draw(style, 1, 0, 0));
                Assert.AreEqual(middle, CountPixels(EyePainter.Draw(style, 1, 0, -20)), $"{emotion}, top");
                Assert.AreEqual(middle, CountPixels(EyePainter.Draw(style, 1, 0, 20)), $"{emotion}, bottom");
            }
        }

        [TestMethod]
        public void SurpriseDoesNotBlinkAtFirst()
        {
            for (int seed = 0; seed < 50; seed++)
            {
                Eyes eyes = new Eyes(new Random(seed)) { Emotion = Emotion.Surprised };
                for (int i = 0; i < 30 * 4 - 1; i++)
                {
                    int pixels = CountPixels(eyes.DrawNextFrame());
                    Assert.IsGreaterThan(900, pixels);
                }
            }
        }

        [TestMethod]
        public void ChangesSmoothlyFromOneEmotionToAnother()
        {
            Eyes eyes = new Eyes(new Random(1));
            int small = CountPixels(eyes.DrawNextFrame());
            eyes.Emotion = Emotion.Surprised;
            int previous = small;
            for (int i = 0; i < 10; i++)
            {
                int pixels = CountPixels(eyes.DrawNextFrame());
                Assert.IsTrue(pixels >= previous && pixels - previous < 200, $"frame {i}: {previous} to {pixels}");
                previous = pixels;
            }
            Assert.IsGreaterThan(small + 300, previous);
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
