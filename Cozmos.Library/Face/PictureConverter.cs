using System.Drawing;
using System.Drawing.Drawing2D;

namespace Cozmos.Library.Face
{
    /// <summary>
    /// Turns any picture into one for Cozmo's screen. It is made to fit, and everything brighter
    /// than the average of the picture is on. Simple drawings with light lines on black work best.
    /// </summary>
    public static class PictureConverter
    {
        /// <summary>Darker than this is always off, even in a very dark picture.</summary>
        private const float DarkestOn = 0.08f;

        public static ScreenImage Convert(Image picture)
        {
            // A picture with too much fine detail does not fit in one message, so then
            // use bigger dots.
            ScreenImage image = Convert(picture, 1);
            for (int dotSize = 2; !ScreenEncoder.Fits(image); dotSize *= 2)
            {
                image = Convert(picture, dotSize);
            }
            return image;
        }

        private static ScreenImage Convert(Image picture, int dotSize)
        {
            float scale = Math.Min(
                (float)ScreenImage.Width / picture.Width,
                (float)ScreenImage.Height / picture.Height) / dotSize;
            int width = Math.Max(1, (int)(picture.Width * scale));
            int height = Math.Max(1, (int)(picture.Height * scale));

            using Bitmap small = new Bitmap(width, height);
            using (Graphics graphics = Graphics.FromImage(small))
            {
                graphics.Clear(Color.Black);  // shows through where the picture is transparent
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                graphics.DrawImage(picture, 0, 0, width, height);
            }

            float limit = Math.Max(DarkestOn, GetAverageBrightness(small));
            int left = (ScreenImage.Width - width * dotSize) / 2;
            int top = (ScreenImage.Height - height * dotSize) / 2;
            ScreenImage image = new ScreenImage();
            for (int x = 0; x < width * dotSize; x++)
            {
                for (int y = 0; y < height * dotSize; y++)
                {
                    float brightness = small.GetPixel(x / dotSize, y / dotSize).GetBrightness();
                    image.SetPixel(left + x, top + y, brightness >= limit);
                }
            }
            return image;
        }

        private static float GetAverageBrightness(Bitmap bitmap)
        {
            float total = 0;
            for (int x = 0; x < bitmap.Width; x++)
            {
                for (int y = 0; y < bitmap.Height; y++)
                {
                    total += bitmap.GetPixel(x, y).GetBrightness();
                }
            }
            return total / (bitmap.Width * bitmap.Height);
        }
    }
}
