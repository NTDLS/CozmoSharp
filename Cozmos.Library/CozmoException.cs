namespace Cozmos.Library
{
    /// <summary>A problem with Cozmo, with a message that is fit to show to the user.</summary>
    public class CozmoException : Exception
    {
        public CozmoException(string message)
            : base(message)
        {
        }
    }
}
