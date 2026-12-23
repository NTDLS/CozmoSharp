namespace Cozmos.Library.Face
{
    /// <summary>Draws one picture of Cozmo's eyes.</summary>
    public static class EyePainter
    {
        /// <summary>From the middle of one eye to the middle of the other.</summary>
        private const int EyeDistance = 48;

        /// <summary>A closed eye is still a thin line.</summary>
        private const float ClosedHeight = 2;

        /// <param name="style">The shape of the eyes.</param>
        /// <param name="openness">From 0 (closed) to 1 (open).</param>
        /// <param name="lookX">Pixels to the right of center.</param>
        /// <param name="lookY">Pixels below center.</param>
        public static ScreenImage Draw(EyeStyle style, float openness, int lookX, int lookY)
        {
            ScreenImage image = new ScreenImage();
            int middle = ScreenImage.Width / 2 + lookX;
            DrawEye(image, style, style.LeftEyeSize, openness, middle - EyeDistance / 2, lookY, isLeft: true);
            DrawEye(image, style, style.RightEyeSize, openness, middle + EyeDistance / 2, lookY, isLeft: false);
            return image;
        }

        private static void DrawEye(
            ScreenImage image, EyeStyle style, float size, float openness, int centerX, int lookY, bool isLeft)
        {
            float width = style.Width * size;
            float height = style.Height * size;
            float radius = Math.Min(style.CornerRadius * size, Math.Min(width, height) / 2);

            // Keep the whole eye on the screen, and move it by whole pixels so its shape stays the same.
            float room = MathF.Floor(Math.Max(0, (ScreenImage.Height - height) / 2));
            float centerY = ScreenImage.Height / 2 + Math.Clamp(lookY, -room, room);

            // A blink squeezes the part of the eye that shows, toward the middle of that part.
            float shownHeight = height * (1 - style.TopLid);
            float squeeze = Math.Clamp(openness, Math.Min(1, ClosedHeight / shownHeight), 1);
            float blinkY = height * (style.TopLid - style.BottomLid) / 2;

            for (int pixelX = 0; pixelX < ScreenImage.Width; pixelX++)
            {
                for (int pixelY = 0; pixelY < ScreenImage.Height; pixelY++)
                {
                    // The middle of this pixel, measured from the middle of the eye.
                    float x = pixelX + 0.5f - centerX;
                    float y = pixelY + 0.5f - centerY;
                    y = blinkY + (y - blinkY) / squeeze;

                    // From -1 at the outer corner of the eye to 1 at the inner corner.
                    float inward = x / (width / 2) * (isLeft ? 1 : -1);
                    float topLidY = height * (style.TopLid - 0.5f) + style.TopLidSlant * size * inward;
                    float bottomLidY = height * (0.5f - style.BottomLid * (1 - inward * inward));

                    if (IsInRoundedRectangle(x, y, width, height, radius) && y >= topLidY && y <= bottomLidY)
                    {
                        image.SetPixel(pixelX, pixelY, true);
                    }
                }
            }
        }

        private static bool IsInRoundedRectangle(float x, float y, float width, float height, float radius)
        {
            x = Math.Abs(x);
            y = Math.Abs(y);
            if (x > width / 2 || y > height / 2)
            {
                return false;
            }

            // How far this point is into a corner area, or 0 if it is not in one.
            float cornerX = Math.Max(0, x + 0.5f - (width / 2 - radius));
            float cornerY = Math.Max(0, y + 0.5f - (height / 2 - radius));
            return cornerX * cornerX + cornerY * cornerY <= radius * radius;
        }
    }
}
