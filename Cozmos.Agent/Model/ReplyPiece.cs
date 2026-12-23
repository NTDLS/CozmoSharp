namespace Cozmos.Agent.Model
{
    /// <summary>A small part of a reply, as it arrives from the model. Usually only one of these is set.</summary>
    public class ReplyPiece
    {
        /// <summary>The next part of what the model thinks, before it answers.</summary>
        public string Thinking { get; init; } = "";

        /// <summary>The next part of the answer.</summary>
        public string Text { get; init; } = "";

        /// <summary>The next parts of the tool calls.</summary>
        public List<ToolCallPiece> ToolCalls { get; init; } = new List<ToolCallPiece>();

        /// <summary>True if the model had to stop because it ran out of room.</summary>
        public bool IsCutOff { get; init; }

        /// <summary>How many tokens the whole conversation takes, including this reply. Comes last.</summary>
        public int? TokenCount { get; init; }
    }
}
