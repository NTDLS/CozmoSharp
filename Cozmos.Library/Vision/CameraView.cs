using System.Numerics;

namespace Cozmos.Library.Vision
{
    /// <summary>Works out where in a photo something appears, from its direction and distance.</summary>
    public static class CameraView
    {
        /// <summary>
        /// How strongly his camera magnifies, in pixels. 300 means that it sees 56 degrees from
        /// left to right.
        /// </summary>
        private const float FocalLength = 300;

        /// <summary>His camera points down a little, even when his head is level.</summary>
        private const float CameraTiltDegrees = -4;

        /// <summary>About how high his camera is above the floor.</summary>
        private const float CameraHeightMm = 45;

        /// <summary>How far to each side he can see, in degrees.</summary>
        public static readonly float HalfWidthDegrees =
            float.RadiansToDegrees(MathF.Atan(Camera.Width / 2f / FocalLength));

        /// <summary>Pixels from the left edge. Positive degrees are to his left.</summary>
        public static float GetColumn(float degreesLeft)
        {
            return Camera.Width / 2f - FocalLength * MathF.Tan(float.DegreesToRadians(degreesLeft));
        }

        /// <summary>
        /// The opposite: the direction of a point in a photo, for each millimeter ahead of him. Y is how
        /// far it is to his left, and Z is how far up, whichever way his head is tilted.
        /// </summary>
        public static Vector3 GetDirection(float column, float row, float tiltDegrees)
        {
            float right = (column - Camera.Width / 2f) / FocalLength;
            float down = (row - Camera.Height / 2f) / FocalLength;
            (float sin, float cos) = MathF.SinCos(float.DegreesToRadians(tiltDegrees + CameraTiltDegrees));

            float ahead = cos + down * sin;
            float up = sin - down * cos;
            return new Vector3(1, -right / ahead, up / ahead);
        }

        /// <summary>The head angle that puts something in the middle of the photo, as far as he can tilt it.</summary>
        public static float GetHeadAngle(float distanceMm, float heightMm)
        {
            return GetHeadAngle(new Vector3(1, 0, (heightMm - CameraHeightMm) / distanceMm));
        }

        /// <summary>The same for a direction from GetDirection.</summary>
        public static float GetHeadAngle(Vector3 direction)
        {
            float ahead = MathF.Sqrt(direction.X * direction.X + direction.Y * direction.Y);
            float up = float.RadiansToDegrees(MathF.Atan2(direction.Z, ahead));
            return Math.Clamp(up - CameraTiltDegrees, CozmoRobot.MinHeadDegrees, CozmoRobot.MaxHeadDegrees);
        }

        /// <summary>
        /// Pixels from the top edge for a point on a flat floor. It can be outside the photo.
        /// </summary>
        /// <param name="distanceMm">How far ahead of his camera it is.</param>
        /// <param name="tiltDegrees">How far his head looks up.</param>
        public static float GetFloorRow(float distanceMm, float tiltDegrees)
        {
            float down = MathF.Atan(CameraHeightMm / distanceMm)
                + float.DegreesToRadians(tiltDegrees + CameraTiltDegrees);
            return Camera.Height / 2f + FocalLength * MathF.Tan(down);
        }
    }
}
