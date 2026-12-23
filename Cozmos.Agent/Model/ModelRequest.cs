namespace Cozmos.Agent.Model
{
    /// <summary>What we ask of the model.</summary>
    public class ModelRequest
    {
        /// <summary>The whole conversation, oldest first.</summary>
        public required List<ModelMessage> Messages { get; init; }

        /// <summary>The definitions of the tools that the model can use.</summary>
        public List<object> Tools { get; init; } = new List<object>();

        /// <summary>How many tokens the reply can have.</summary>
        public required int MaxNewTokens { get; init; }

        public bool EnableThinking { get; init; }
    }
}
