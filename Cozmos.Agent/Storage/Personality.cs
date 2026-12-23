namespace Cozmos.Agent.Storage
{
    /// <summary>Tells the model who Cozmo is and how he behaves.</summary>
    public class Personality
    {
        public int Id { get; set; }

        public string Name { get; set; } = "";

        /// <summary>The system prompt: the instructions that every conversation starts with.</summary>
        public string Prompt { get; set; } = "";
    }
}
