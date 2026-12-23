using System.Drawing;
using System.Drawing.Text;

namespace Cozmos.Library.Face
{
    /// <summary>
    /// Draws text for Cozmo's screen: big if it fits on one line, smaller if it fits on two,
    /// and otherwise big and scrolling.
    /// </summary>
    public static class TextPainter
    {
        private const string FontName = "Segoe UI";
        private const int BigSize = 24;
        private const int SmallSize = 14;

        /// <summary>Pixels per frame, 30 frames a second.</summary>
        private const int ScrollSpeed = 2;

        /// <summary>Returns the pictures to show, one for each frame.</summary>
        /// <param name="text">The text. Line breaks count as spaces.</param>
        /// <param name="frameCount">How long to show it. Scrolling text always gets to its end.</param>
        public static List<ScreenImage> Draw(string text, int frameCount)
        {
            text = string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
            using Font bigFont = new Font(FontName, BigSize, FontStyle.Bold, GraphicsUnit.Pixel);
            using Font smallFont = new Font(FontName, SmallSize, FontStyle.Bold, GraphicsUnit.Pixel);

            if (Measure(text, bigFont) <= ScreenImage.Width)
            {
                return Enumerable.Repeat(DrawLines(bigFont, text), frameCount).ToList();
            }

            string[]? lines = SplitInTwo(text, smallFont);
            if (lines != null)
            {
                return Enumerable.Repeat(DrawLines(smallFont, lines), frameCount).ToList();
            }

            return DrawScrolling(text, bigFont, frameCount);
        }

        /// <summary>Returns two lines that both fit on the screen, or null if that cannot be done.</summary>
        private static string[]? SplitInTwo(string text, Font font)
        {
            // Try every space, starting from the middle, so that the lines are about as long.
            IEnumerable<int> spaces = Enumerable.Range(0, text.Length)
                .Where(i => text[i] == ' ')
                .OrderBy(i => Math.Abs(i - text.Length / 2));
            foreach (int space in spaces)
            {
                string[] lines = { text.Substring(0, space), text.Substring(space + 1) };
                if (lines.All(line => Measure(line, font) <= ScreenImage.Width))
                {
                    return lines;
                }
            }
            return null;
        }

        private static ScreenImage DrawLines(Font font, params string[] lines)
        {
            using Bitmap bitmap = new Bitmap(ScreenImage.Width, ScreenImage.Height);
            int lineHeight = ScreenImage.Height / lines.Length;
            for (int i = 0; i < lines.Length; i++)
            {
                int left = (ScreenImage.Width - Measure(lines[i], font)) / 2;
                DrawLine(bitmap, lines[i], font, left, i * lineHeight, lineHeight);
            }
            return CopyPart(bitmap, 0);
        }

        /// <summary>The text comes in from the right, and leaves on the left.</summary>
        private static List<ScreenImage> DrawScrolling(string text, Font font, int frameCount)
        {
            int textWidth = Measure(text, font);
            using Bitmap bitmap = new Bitmap(textWidth + 2 * ScreenImage.Width, ScreenImage.Height);
            DrawLine(bitmap, text, font, ScreenImage.Width, 0, ScreenImage.Height);

            List<ScreenImage> once = new List<ScreenImage>();
            for (int left = 0; left <= textWidth + ScreenImage.Width; left += ScrollSpeed)
            {
                once.Add(CopyPart(bitmap, left));
            }

            List<ScreenImage> frames = new List<ScreenImage>(once);
            while (frames.Count + once.Count <= frameCount)
            {
                frames.AddRange(once);
            }
            return frames;
        }

        private static void DrawLine(Bitmap bitmap, string text, Font font, int left, int top, int height)
        {
            using Graphics graphics = Graphics.FromImage(bitmap);
            graphics.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;  // no gray edges
            int textTop = top + (height - font.Height) / 2;
            graphics.DrawString(text, font, Brushes.White, left, textTop, StringFormat.GenericTypographic);
        }

        private static int Measure(string text, Font font)
        {
            using Bitmap bitmap = new Bitmap(1, 1);
            using Graphics graphics = Graphics.FromImage(bitmap);
            graphics.TextRenderingHint = TextRenderingHint.SingleBitPerPixelGridFit;
            return (int)Math.Ceiling(graphics.MeasureString(text, font, PointF.Empty, StringFormat.GenericTypographic).Width);
        }

        private static ScreenImage CopyPart(Bitmap bitmap, int left)
        {
            ScreenImage image = new ScreenImage();
            for (int x = 0; x < ScreenImage.Width; x++)
            {
                for (int y = 0; y < ScreenImage.Height; y++)
                {
                    image.SetPixel(x, y, bitmap.GetPixel(left + x, y).R > 127);
                }
            }
            return image;
        }
    }
}
