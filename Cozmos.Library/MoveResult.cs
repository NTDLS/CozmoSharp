namespace Cozmos.Library
{
    /// <summary>What happened when Cozmo was asked to move a set distance or angle.</summary>
    public class MoveResult
    {
        public MoveResult(bool isComplete, float amount, string message)
        {
            IsComplete = isComplete;
            Amount = amount;
            Message = message;
        }

        /// <summary>False if something stopped him early.</summary>
        public bool IsComplete { get; }

        /// <summary>How far he really moved, in millimeters or degrees.</summary>
        public float Amount { get; }

        /// <summary>For example "Moved 80 mm, then stopped: edge detected".</summary>
        public string Message { get; }
    }
}
