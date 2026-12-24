using Cozmos.Agent.Model;

namespace Cozmos.Agent.Storage
{
    /// <summary>One saved message of a session.</summary>
    public class ChatMessage
    {
        public const string User = "user";
        public const string Assistant = "assistant";
        public const string Tool = "tool";

        /// <summary>Written by the program itself, to keep him going in agent mode.</summary>
        public const string Automatic = "automatic";

        public int Id { get; set; }

        public int SessionId { get; set; }

        /// <summary>Who wrote it: <see cref="User"/>, <see cref="Assistant"/>, <see cref="Tool"/> or <see cref="Automatic"/>.</summary>
        public string Role { get; set; } = "";

        /// <summary>What was said, or the result of a tool.</summary>
        public string Text { get; set; } = "";

        /// <summary>What the model thought before it answered. This is never sent back to the model.</summary>
        public string Thinking { get; set; } = "";

        /// <summary>False if the user stopped the reply, or if something else cut it off.</summary>
        public bool IsComplete { get; set; } = true;

        /// <summary>The tools that the model wants to use. Each one gets its own message with the result.</summary>
        public List<ToolCall> ToolCalls { get; set; } = new List<ToolCall>();

        /// <summary>For the result of a tool: which call it answers.</summary>
        public string ToolCallId { get; set; } = "";

        /// <summary>For the result of a tool: what was used, to show to the user. For example "drive {"distanceMm": 100}".</summary>
        public string ToolText { get; set; } = "";

        /// <summary>A JPEG file that came with the result of a tool, or null.</summary>
        public byte[]? Photo { get; set; }
    }
}
