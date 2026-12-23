using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Cozmos.Library.Vision
{
    /// <summary>
    /// Puts photos on one picture, with a scale above each one that says how many degrees to turn
    /// to face something, and lines on the floor that say how far away it is.
    /// </summary>
    public static class PhotoSheet
    {
        public const int ScaleHeight = 30;

        private const int MaxColumns = 4;
        private const int Gap = 6;

        /// <summary>Millimeters. Further away, the lines would be too close together to be of use.</summary>
        private static readonly int[] Distances = { 100, 150, 200, 300, 500, 1000 };

        /// <param name="photos">From left to right. After four, a new row starts.</param>
        /// <param name="headingNow">The scales count from here, so they fit the next turn he makes.</param>
        public static byte[] Draw(List<Photo> photos, float headingNow)
        {
            if (photos.Count == 0)
            {
                throw new CozmoException("Cozmo did not take any photos.");
            }

            int columns = Math.Min(photos.Count, MaxColumns);
            int rows = (photos.Count + MaxColumns - 1) / MaxColumns;
            int cellWidth = Camera.Width + Gap;
            int cellHeight = ScaleHeight + Camera.Height + Gap;
            using Bitmap sheet = new Bitmap(columns * cellWidth - Gap, rows * cellHeight - Gap, PixelFormat.Format24bppRgb);
            using Graphics graphics = Graphics.FromImage(sheet);
            using Font font = new Font("Segoe UI", 12, FontStyle.Bold, GraphicsUnit.Pixel);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            for (int i = 0; i < photos.Count; i++)
            {
                int left = i % MaxColumns * cellWidth;
                int top = i / MaxColumns * cellHeight;
                graphics.SetClip(new Rectangle(left, top, Camera.Width, ScaleHeight + Camera.Height));
                DrawScale(graphics, font, left, top, photos[i].HeadingDegrees - headingNow);
                DrawPhoto(graphics, font, left, top + ScaleHeight, photos[i]);
            }

            using MemoryStream stream = new MemoryStream();
            ImageCodecInfo jpeg = ImageCodecInfo.GetImageEncoders().Single(encoder => encoder.FormatID == ImageFormat.Jpeg.Guid);
            using EncoderParameters settings = new EncoderParameters(1);
            settings.Param[0] = new EncoderParameter(Encoder.Quality, 90L);  // keeps the small numbers sharp
            sheet.Save(stream, jpeg, settings);
            return stream.ToArray();
        }

        /// <param name="middle">How many degrees he would have to turn to face the middle of this photo.</param>
        private static void DrawScale(Graphics graphics, Font font, int left, int top, float middle)
        {
            int first = (int)MathF.Ceiling((middle - CameraView.HalfWidthDegrees) / 5) * 5;
            for (int degrees = first; degrees <= middle + CameraView.HalfWidthDegrees; degrees += 5)
            {
                float x = left + CameraView.GetColumn(degrees - middle);
                bool hasNumber = degrees % 10 == 0;
                graphics.DrawLine(Pens.White, x, top + ScaleHeight - (hasNumber ? 10 : 5), x, top + ScaleHeight);
                if (hasNumber)
                {
                    int turn = (int)MathF.IEEERemainder(degrees, 360);  // -170 is shorter than 190
                    string text = turn.ToString("+0;-0;0");
                    float width = graphics.MeasureString(text, font).Width;
                    graphics.DrawString(text, font, Brushes.White, x - width / 2, top + 2);
                }
            }
        }

        private static void DrawPhoto(Graphics graphics, Font font, int left, int top, Photo photo)
        {
            using Bitmap picture = new Bitmap(new MemoryStream(photo.Jpeg));
            graphics.DrawImage(picture, left, top, Camera.Width, Camera.Height);

            using Pen pen = new Pen(Color.FromArgb(150, Color.Yellow));
            using Brush shadow = new SolidBrush(Color.FromArgb(160, Color.Black));
            float lastRow = float.MaxValue;
            foreach (int distance in Distances)
            {
                float row = CameraView.GetFloorRow(distance, photo.TiltDegrees);
                bool fits = row >= font.Height && row < Camera.Height && lastRow - row >= font.Height;
                if (!fits)
                {
                    continue;
                }
                lastRow = row;

                // Short lines at both sides leave most of the photo free.
                float y = top + row;
                graphics.DrawLine(pen, left, y, left + 50, y);
                graphics.DrawLine(pen, left + Camera.Width - 50, y, left + Camera.Width, y);
                string text = $"{distance} mm";
                SizeF size = graphics.MeasureString(text, font);
                graphics.FillRectangle(shadow, left, y - size.Height, size.Width, size.Height);
                graphics.DrawString(text, font, Brushes.Yellow, left, y - size.Height);
            }
        }
    }
}
