namespace Cozmos.Library.Vision
{
    /// <summary>Which cube a marker is on, and which way up.</summary>
    public class CubeMatch
    {
        public CubeMatch(Cube cube, bool isUpright, float score)
        {
            Cube = cube;
            IsUpright = isUpright;
            Score = score;
        }

        public Cube Cube { get; }

        /// <summary>True if the bar is at the bottom or at the top.</summary>
        public bool IsUpright { get; }

        /// <summary>How well it matched, up to 1.</summary>
        public float Score { get; }
    }
}
