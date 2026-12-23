namespace Cozmos.Library.Protocol
{
    /// <summary>
    /// Numbered packets count 0, 1, 2 ... 65533, and then start again at 0.
    /// </summary>
    public static class SequenceNumber
    {
        /// <summary>Used when there is no number, for example before anything has been received.</summary>
        public const int None = 0xFFFF;

        private const int Count = 0xFFFE;

        public static int Next(int sequence)
        {
            return (sequence + 1) % Count;
        }

        /// <summary>How many steps forward it takes to get from one number to another.</summary>
        public static int Distance(int from, int to)
        {
            return (to - from + Count) % Count;
        }
    }
}
