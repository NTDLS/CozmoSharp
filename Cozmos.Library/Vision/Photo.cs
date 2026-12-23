namespace Cozmos.Library.Vision
{
    /// <summary>A camera picture, and where he was looking when he took it.</summary>
    public class Photo
    {
        public Photo(byte[] jpeg, float headingDegrees, float tiltDegrees)
        {
            Jpeg = jpeg;
            HeadingDegrees = headingDegrees;
            TiltDegrees = tiltDegrees;
        }

        public byte[] Jpeg { get; }

        /// <summary>Which way he faced. Positive is left.</summary>
        public float HeadingDegrees { get; }

        /// <summary>How far his head looked up, including any tilt of his body.</summary>
        public float TiltDegrees { get; }
    }
}
