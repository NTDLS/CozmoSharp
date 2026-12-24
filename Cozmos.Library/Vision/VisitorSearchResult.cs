namespace Cozmos.Library.Vision
{
    /// <summary>What happened when Cozmo looked or waited for a visitor.</summary>
    public class VisitorSearchResult
    {
        public VisitorSearchResult(SeenVisitor? visitor, string message)
        {
            Visitor = visitor;
            Message = message;
        }

        /// <summary>Who he saw, or null if there was nobody.</summary>
        public SeenVisitor? Visitor { get; }

        public string Message { get; }
    }
}
