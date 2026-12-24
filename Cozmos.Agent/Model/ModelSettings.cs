namespace Cozmos.Agent.Model
{
    /// <summary>Which model to talk to, where it runs, and how much it may write.</summary>
    public class ModelSettings
    {
        /// <summary>For example "http://192.168.1.50:8000".</summary>
        public string ServerUrl { get; set; } = "";

        /// <summary>Empty if the server doesn't need one.</summary>
        public string ApiKey { get; set; } = "";

        public string ModelName { get; set; } = "";

        /// <summary>Lets the model think before it answers. That takes longer.</summary>
        public bool EnableThinking { get; set; }

        /// <summary>
        /// How hard it thinks, such as "low" or "high". The model decides which words it knows. Empty leaves
        /// it to the model. Only used while thinking is on.
        /// </summary>
        public string ReasoningEffort { get; set; } = "";

        /// <summary>
        /// How much the model varies its words, from 0 (nearly always the same reply) to 2 (wild). Null leaves it
        /// to the server.
        /// </summary>
        public decimal? Temperature { get; set; }

        /// <summary>How many tokens a conversation can take, including the next reply.</summary>
        public int ContextLength { get; set; } = 60_000;

        /// <summary>How many tokens the model can write in one reply, including its thoughts.</summary>
        public int MaxNewTokens { get; set; } = 8_000;

        /// <summary>When a turn ends with more tokens than this, the older part is summarized.</summary>
        public int CompactionTarget { get; set; } = 50_000;

        /// <summary>
        /// How many of the newest photos the model gets each time. More than the server allows is an error,
        /// and vLLM can be set to allow only one.
        /// </summary>
        public int MaxPhotos { get; set; } = 1;

        public bool IsComplete => ServerUrl != "" && ModelName != "";
    }
}
