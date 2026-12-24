using System.Drawing;
using System.Drawing.Drawing2D;

namespace Cozmos.Library.Vision
{
    /// <summary>
    /// Notices when something moves in front of the camera. This only works while Cozmo himself keeps still.
    /// Give it a few photos a second.
    /// </summary>
    public class MovementDetector
    {
        // Each photo is shrunk to this many patches, which also averages out the noise of the camera.
        private const int Columns = 40;
        private const int Rows = 30;

        // Measured with real photos. When nothing moves, no patch changes by more than about 8.
        private const float MinChange = 20;
        private const int MinPatches = 12;

        /// <summary>Black is about 10 to 20, and changes a little by itself.</summary>
        private const float DarkPatch = 40;
        private const int MinBrightPatches = 60;

        /// <summary>One bad photo is not a movement, so the next one has to agree.</summary>
        private const int PhotosToBeSure = 2;

        /// <summary>After this many quiet photos we compare with a newer one, because daylight changes slowly.</summary>
        private const int PhotosToCompare = 4;

        private float[]? _before;
        private int _quietPhotos;
        private int _changedPhotos;

        /// <summary>Returns true if something moved since the photos before this one.</summary>
        public bool Add(byte[] jpeg)
        {
            float[] now = Shrink(jpeg);
            if (_before == null)
            {
                _before = now;
                return false;
            }

            if (CountChanges(_before, now) >= MinPatches)
            {
                _changedPhotos++;
                return _changedPhotos >= PhotosToBeSure;
            }

            _changedPhotos = 0;
            _quietPhotos++;
            if (_quietPhotos >= PhotosToCompare)
            {
                _before = now;
                _quietPhotos = 0;
            }
            return false;
        }

        private static int CountChanges(float[] before, float[] now)
        {
            float brightness = CompareBrightness(before, now);
            return before.Zip(now).Count(pair => Math.Abs(pair.First - pair.Second * brightness) > MinChange);
        }

        /// <summary>
        /// The camera adjusts itself to the light, which makes everything brighter or darker at once. This is by how
        /// much. Dark patches can't tell, and with his headlight most of a photo can be black.
        /// </summary>
        private static float CompareBrightness(float[] before, float[] now)
        {
            float[] ratios = before.Zip(now)
                .Where(pair => pair.First > DarkPatch && pair.Second > DarkPatch)
                .Select(pair => pair.First / pair.Second)
                .Order().ToArray();
            return ratios.Length < MinBrightPatches ? 1 : Math.Clamp(ratios[ratios.Length / 2], 0.5f, 2);
        }

        /// <summary>The brightness of each patch, from 0 to 255.</summary>
        private static float[] Shrink(byte[] jpeg)
        {
            using Bitmap photo = new Bitmap(new MemoryStream(jpeg));
            using Bitmap small = new Bitmap(Columns, Rows);
            using (Graphics graphics = Graphics.FromImage(small))
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBilinear;
                graphics.PixelOffsetMode = PixelOffsetMode.Half;
                graphics.DrawImage(photo, 0, 0, Columns, Rows);
            }

            float[] patches = new float[Columns * Rows];
            for (int i = 0; i < patches.Length; i++)
            {
                Color color = small.GetPixel(i % Columns, i / Columns);
                patches[i] = 0.299f * color.R + 0.587f * color.G + 0.114f * color.B;
            }
            return patches;
        }
    }
}
