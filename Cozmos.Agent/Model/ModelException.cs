namespace Cozmos.Agent.Model
{
    /// <summary>A problem with the model server, with a message that is fit to show to the user.</summary>
    public class ModelException : Exception
    {
        /// <param name="message">What to tell the user.</param>
        /// <param name="canRetry">False if the same request would only fail again.</param>
        public ModelException(string message, bool canRetry = true)
            : base(message)
        {
            CanRetry = canRetry;
        }

        public bool CanRetry { get; }
    }
}
