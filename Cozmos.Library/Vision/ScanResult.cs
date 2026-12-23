namespace Cozmos.Library.Vision
{
    /// <summary>What Cozmo saw when he looked around.</summary>
    public class ScanResult
    {
        public ScanResult(bool isComplete, string message, List<Photo> photos, float finalHeadingDegrees)
        {
            IsComplete = isComplete;
            Message = message;
            Photos = photos;
            FinalHeadingDegrees = finalHeadingDegrees;
        }

        /// <summary>False if something ended it early. The photos up to then are still there.</summary>
        public bool IsComplete { get; }

        public string Message { get; }

        /// <summary>In the order to show them, from left to right.</summary>
        public List<Photo> Photos { get; }

        /// <summary>Which way he faces now that it is over.</summary>
        public float FinalHeadingDegrees { get; }

        /// <summary>All photos in one JPEG file. The scale above each one says how far to turn.</summary>
        public byte[] DrawSheet()
        {
            return PhotoSheet.Draw(Photos, FinalHeadingDegrees);
        }
    }
}
