namespace Cozmos.Library.Vision
{
    /// <summary>What happened when Cozmo tried to pick up a cube.</summary>
    public class CubeLiftResult
    {
        public CubeLiftResult(bool isComplete, string message)
        {
            IsComplete = isComplete;
            Message = message;
        }

        /// <summary>True if he has it.</summary>
        public bool IsComplete { get; }

        public string Message { get; }
    }
}
