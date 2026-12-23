namespace Cozmos.Agent.Model
{
    /// <summary>A model that the server offers.</summary>
    public class ModelInfo
    {
        public ModelInfo(string name, int? contextSize)
        {
            Name = name;
            ContextSize = contextSize;
        }

        public string Name { get; }

        /// <summary>How many tokens fit in a conversation, or null if the server doesn't say.</summary>
        public int? ContextSize { get; }
    }
}
