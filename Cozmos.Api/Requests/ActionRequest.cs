namespace Cozmos.Api.Requests
{
    /// <summary>What every action that takes a while has in common.</summary>
    public abstract class ActionRequest
    {
        /// <summary>True answers at once, while he is still busy. False answers when he is done.</summary>
        public bool Background { get; init; }
    }
}
