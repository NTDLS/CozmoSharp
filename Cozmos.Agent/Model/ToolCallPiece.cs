namespace Cozmos.Agent.Model
{
    /// <summary>A small part of a tool call. The first one has the id and the name, and all have some of the arguments.</summary>
    public class ToolCallPiece
    {
        /// <summary>Which call this belongs to, because the model can write several in one reply.</summary>
        public int Index { get; init; }

        public string Id { get; init; } = "";

        public string Name { get; init; } = "";

        public string Arguments { get; init; } = "";
    }
}
