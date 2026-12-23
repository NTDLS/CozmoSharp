namespace Cozmos.Library
{
    /// <summary>
    /// Decides when Cozmo's battery is low. The voltage dips for a moment whenever his motors
    /// work hard, so it has to stay low for a while before it counts.
    /// </summary>
    public class BatteryMonitor
    {
        /// <summary>Anki's own documentation calls anything below this low.</summary>
        private const float LowVolts = 3.5f;

        /// <summary>A little higher, so that the warning does not flicker on and off.</summary>
        private const float FineVolts = 3.65f;

        private static readonly TimeSpan TimeToBelieve = TimeSpan.FromSeconds(10);

        private readonly Func<TimeSpan> _getTime;
        private TimeSpan? _lowSince;
        private volatile bool _isLow;

        /// <param name="getTime">A clock that only goes forward. Tests use a pretend one.</param>
        public BatteryMonitor(Func<TimeSpan> getTime)
        {
            _getTime = getTime;
        }

        /// <summary>Always false while he is charging.</summary>
        public bool IsLow
        {
            get { return _isLow; }
        }

        /// <summary>Call this with every new sensor reading.</summary>
        public void HandleReading(float volts, bool isCharging)
        {
            if (isCharging || volts >= FineVolts)
            {
                _isLow = false;
            }

            if (isCharging || volts >= LowVolts)
            {
                _lowSince = null;
                return;
            }

            _lowSince ??= _getTime();
            if (_getTime() - _lowSince >= TimeToBelieve)
            {
                _isLow = true;
            }
        }
    }
}
