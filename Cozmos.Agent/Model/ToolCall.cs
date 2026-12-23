namespace Cozmos.Agent.Model
{
    /// <summary>The model wants to use one of its tools.</summary>
    public class ToolCall
    {
        /// <summary>Connects the call to its result.</summary>
        public string Id { get; set; } = "";

        public string Name { get; set; } = "";

        /// <summary>The values for the tool, as a JSON object.</summary>
        public string Arguments { get; set; } = "";
    }
}
