namespace Cozmos.Library.Reactions
{
    /// <summary>What happened when Cozmo was asked for a reaction.</summary>
    public class ReactionResult
    {
        public ReactionResult(bool isComplete, string message)
        {
            IsComplete = isComplete;
            Message = message;
        }

        /// <summary>False if something ended it early.</summary>
        public bool IsComplete { get; }

        /// <summary>For example "Celebrate ended early: edge detected".</summary>
        public string Message { get; }
    }
}
