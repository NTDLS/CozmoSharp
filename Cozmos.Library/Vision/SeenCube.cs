namespace Cozmos.Library.Vision
{
    /// <summary>A cube in a photo, and where it is. Everything is measured from his camera.</summary>
    public class SeenCube
    {
        public SeenCube(Cube cube, bool canBePickedUp, float aheadMm, float leftMm, float sideAngleDegrees, float score)
        {
            Cube = cube;
            CanBePickedUp = canBePickedUp;
            AheadMm = aheadMm;
            LeftMm = leftMm;
            SideAngleDegrees = sideAngleDegrees;
            Score = score;
        }

        public Cube Cube { get; }

        /// <summary>
        /// True if the bar on the side that he sees is at the bottom or top. If the cube lies on its
        /// side there is nothing for his arm to hold, no matter where he comes from.
        /// </summary>
        public bool CanBePickedUp { get; }

        /// <summary>How far ahead the marker on the cube is.</summary>
        public float AheadMm { get; }

        /// <summary>How far to the left it is. Negative is to his right.</summary>
        public float LeftMm { get; }

        /// <summary>
        /// Which way the side with the marker points. 0 is straight back at him, and positive is
        /// more to his left.
        /// </summary>
        public float SideAngleDegrees { get; }

        /// <summary>How well the marker matched, up to 1.</summary>
        public float Score { get; }

        /// <summary>How far to turn to face it. Negative is to his right.</summary>
        public float DegreesLeft
        {
            get { return float.RadiansToDegrees(MathF.Atan2(LeftMm, AheadMm)); }
        }

        public float DistanceMm
        {
            get { return MathF.Sqrt(AheadMm * AheadMm + LeftMm * LeftMm); }
        }
    }
}
