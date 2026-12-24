namespace Cozmos.Library.Vision
{
    /// <summary>
    /// Decides when he needs his infrared light. People can't see it, but his camera can. It only reaches
    /// things that are close, and it makes their colors wrong, so it is off while there is enough light.
    /// </summary>
    public class Headlight
    {
        /// <summary>Even with the most light we can ask for, the picture is darker than this. Black is about 10.</summary>
        private const float DarkBrightness = 50;

        /// <summary>He asks for less than this part of the most, so there must be light in the room again.</summary>
        private const float EnoughLight = 0.25f;

        /// <summary>Something close to him reflects a lot of it. Without this, he would switch on and off all the time.</summary>
        private static readonly TimeSpan TimeBetweenChanges = TimeSpan.FromSeconds(10);

        private volatile bool _isOn;
        private TimeSpan? _lastChange;

        public bool IsOn
        {
            get { return _isOn; }
        }

        /// <summary>Returns true if it has to be switched on or off.</summary>
        /// <param name="brightness">Of the newest picture, from 0 to 255.</param>
        /// <param name="lightLevel">See AutoBrightness.LightLevel.</param>
        /// <param name="now">The time since he started.</param>
        public bool Update(float brightness, float lightLevel, TimeSpan now)
        {
            bool isNeeded = _isOn ? lightLevel >= EnoughLight : lightLevel >= 1 && brightness < DarkBrightness;
            if (isNeeded == _isOn || now - _lastChange < TimeBetweenChanges)
            {
                return false;
            }

            _isOn = isNeeded;
            _lastChange = now;
            return true;
        }
    }
}
