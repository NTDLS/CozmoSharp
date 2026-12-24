namespace Cozmos.Library.Vision
{
    /// <summary>
    /// Works out the camera settings that give a well-lit picture.
    /// Cozmo does not adjust to the light by himself.
    /// </summary>
    public class AutoBrightness
    {
        // Average pixel brightness, from 0 to 255.
        private const float Target = 90;
        private const float Tolerance = 15;

        private const int MaxExposureMs = 66;
        private const float MinGain = 0.1f;
        private const float MaxGain = 3.9f;
        private const float MaxLight = MaxExposureMs * MaxGain;

        /// <summary>Gives each change time to show up in the pictures.</summary>
        private static readonly TimeSpan TimeBetweenChanges = TimeSpan.FromMilliseconds(400);

        /// <summary>Exposure multiplied by gain: how much light we ask for in total.</summary>
        private float _light = MaxExposureMs;
        private TimeSpan _lastChange;

        /// <summary>How long each picture collects light. Longer is brighter, but blurs movement.</summary>
        public int ExposureMs
        {
            get { return Math.Clamp((int)Math.Round(_light), 1, MaxExposureMs); }
        }

        /// <summary>How much the picture is amplified. Higher is brighter, but adds noise.</summary>
        public float Gain
        {
            get { return Math.Clamp(_light / ExposureMs, MinGain, MaxGain); }
        }

        /// <summary>How much light we ask for. 1 is the most, so more is only possible with the headlight.</summary>
        public float LightLevel
        {
            get { return _light / MaxLight; }
        }

        /// <summary>Returns true if the settings changed and should be sent to Cozmo.</summary>
        public bool Update(float brightness, TimeSpan now)
        {
            bool isGoodEnough = Math.Abs(brightness - Target) <= Tolerance;
            if (isGoodEnough || now - _lastChange < TimeBetweenChanges)
            {
                return false;
            }

            // At most double or halve it each time, so that the picture settles without flickering.
            float change = Math.Clamp(Target / Math.Max(brightness, 1), 0.5f, 2);
            float light = Math.Clamp(_light * change, MinGain, MaxLight);
            if (light == _light)
            {
                return false;
            }

            _light = light;
            _lastChange = now;
            return true;
        }
    }
}
