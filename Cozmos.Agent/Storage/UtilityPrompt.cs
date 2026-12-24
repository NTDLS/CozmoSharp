namespace Cozmos.Agent.Storage
{
    /// <summary>A prompt that the program itself uses, for example to summarize a chat.</summary>
    public class UtilityPrompt
    {
        public string Name { get; set; } = "";

        public string Prompt { get; set; } = "";
    }
}
