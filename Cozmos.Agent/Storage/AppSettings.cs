using Cozmos.Library;

namespace Cozmos.Agent.Storage
{
    /// <summary>
    /// What the app remembers for the next time, whichever chat is open. To add something, give it a property
    /// here, and a line in both GetAppSettings and SaveAppSettings of <see cref="CozmoDatabase"/>.
    /// </summary>
    public class AppSettings
    {
        /// <summary>How loud he is, from 0 to 100.</summary>
        public int Volume { get; set; } = 5;

        /// <summary>Where the AI models are that run on this PC, such as the one that recognizes visitors.</summary>
        public string LocalModelsFolder { get; set; } = ModelFile.DefaultFolder;
    }
}
