namespace Cozmos.Api.Replies
{
    public class ErrorReply
    {
        public ErrorReply(string error)
        {
            Error = error;
        }

        /// <summary>What went wrong, and what to do about it.</summary>
        public string Error { get; }
    }
}
