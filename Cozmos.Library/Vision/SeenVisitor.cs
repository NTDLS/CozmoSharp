using System.Drawing;
using System.Numerics;

namespace Cozmos.Library.Vision
{
    /// <summary>A person, cat or dog in a photo.</summary>
    public class SeenVisitor
    {
        /// <summary>The face is about this far down from the top.</summary>
        private const float FacePart = 0.2f;

        /// <param name="kind">Who it is.</param>
        /// <param name="score">How sure he is, up to 1.</param>
        /// <param name="area">Where it is in the photo, in pixels.</param>
        /// <param name="tiltDegrees">How far his head looked up when he took the photo.</param>
        public SeenVisitor(Visitor kind, float score, RectangleF area, float tiltDegrees)
        {
            Kind = kind;
            Score = score;
            Area = area;

            Vector3 face = CameraView.GetDirection(area.X + area.Width / 2, area.Y + area.Height * FacePart, tiltDegrees);
            DegreesLeft = float.RadiansToDegrees(MathF.Atan2(face.Y, face.X));
            HeadDegrees = CameraView.GetHeadAngle(face);
        }

        public Visitor Kind { get; }

        public float Score { get; }

        public RectangleF Area { get; }

        /// <summary>How far to turn to face it. Negative is to his right.</summary>
        public float DegreesLeft { get; }

        /// <summary>The head angle that looks at its face, as far as he can tilt it.</summary>
        public float HeadDegrees { get; }

        /// <summary>Such as "a cat, 12 degrees to the left".</summary>
        public override string ToString()
        {
            string direction = Math.Abs(DegreesLeft) < 5
                ? "straight ahead"
                : $"{Math.Abs(DegreesLeft):F0} degrees to the {(DegreesLeft > 0 ? "left" : "right")}";
            return $"a {Kind.ToString().ToLowerInvariant()}, {direction}";
        }
    }
}
