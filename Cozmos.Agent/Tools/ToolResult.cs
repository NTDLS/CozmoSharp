namespace Cozmos.Agent.Tools
{
    /// <summary>What a tool tells the model.</summary>
    public class ToolResult
    {
        public ToolResult(string text, byte[]? photo = null)
        {
            Text = text;
            Photo = photo;
        }

        public string Text { get; }

        /// <summary>A JPEG file, if there is something to see.</summary>
        public byte[]? Photo { get; }

        /// <summary>He gave up in an emergency, and this is why. The model isn't asked again until the user writes.</summary>
        public string? EmergencyReason { get; init; }
    }
}
