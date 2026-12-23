namespace Cozmos.Api
{
    /// <summary>The "Cozmo" part of appsettings.json.</summary>
    public class ApiSettings
    {
        public int Port { get; init; } = 5560;

        /// <summary>Connects to Cozmo by itself, and keeps trying until he answers.</summary>
        public bool ConnectAtStart { get; init; } = true;

        /// <summary>Records from the PC's microphone while the talk key is held down.</summary>
        public bool HoldToTalk { get; init; } = true;

        /// <summary>The LLM cannot make him louder than this.</summary>
        public int MaxVolumePercent { get; init; } = 5;
    }
}
