namespace Cozmos.Agent.Storage
{
    /// <summary>One saved conversation.</summary>
    public class Session
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public int PersonalityId { get; set; }

        /// <summary>How many tokens the conversation took after the last reply.</summary>
        public int TokenCount { get; set; }

        /// <summary>What happened in the older part of the conversation, or empty if nothing is summarized yet.</summary>
        public string Summary { get; set; } = "";

        /// <summary>The last message that is part of the summary, or 0.</summary>
        public int LastSummarizedId { get; set; }
    }
}
