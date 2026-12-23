namespace Cozmos.Library
{
    /// <summary>
    /// Decides whether Cozmo may drive, and stops him when there is danger.
    /// Every wheel command goes through here.
    ///
    /// Sensor readings, the watchdog timer and the app all call this from different threads,
    /// so each public method takes the lock.
    /// </summary>
    public class Reflexes
    {
        /// <summary>Millimeters per second.</summary>
        public const float MaxForwardSpeed = 150;

        /// <summary>
        /// Slower than forward, because he cannot sense an edge behind him. Turning on the spot does not
        /// count, although one track runs backward then.
        /// </summary>
        public const float MaxReverseSpeed = 40;

        /// <summary>Drive must be called again within this time, or he stops.</summary>
        private static readonly TimeSpan DriveTimeout = TimeSpan.FromMilliseconds(400);

        /// <summary>With no sensor readings for this long, we have lost contact.</summary>
        private static readonly TimeSpan ContactTimeout = TimeSpan.FromMilliseconds(500);

        /// <summary>A danger must be gone for this long before it counts as over.</summary>
        private static readonly TimeSpan ClearDelay = TimeSpan.FromMilliseconds(300);

        private readonly Action<float, float> _sendWheelSpeeds;
        private readonly Func<TimeSpan> _getTime;
        private readonly object _lock = new object();

        /// <summary>The current dangers, and when each was last seen.</summary>
        private readonly Dictionary<Hazard, TimeSpan> _hazards = new Dictionary<Hazard, TimeSpan>();

        private TimeSpan _lastSensors;
        private TimeSpan _lastDrive;
        private bool _isDriving;
        private bool _mustStopFirst;

        /// <param name="sendWheelSpeeds">Sends the left and right wheel speeds to Cozmo.</param>
        /// <param name="getTime">A clock that only goes forward. Tests use a pretend one.</param>
        public Reflexes(Action<float, float> sendWheelSpeeds, Func<TimeSpan> getTime)
        {
            _sendWheelSpeeds = sendWheelSpeeds;
            _getTime = getTime;

            // No readings have arrived yet, so he may not drive.
            _lastSensors = getTime();
            _hazards[Hazard.ContactLost] = getTime();
        }

        public List<Hazard> GetHazards()
        {
            lock (_lock)
            {
                return _hazards.Keys.Order().ToList();
            }
        }

        /// <summary>
        /// Sets the wheel speeds in millimeters per second. Call it repeatedly to keep driving.
        /// Returns false if it is not safe. After a danger, Stop must be called before he will
        /// drive again, so that a key which is still held down cannot restart him.
        /// </summary>
        public bool Drive(float left, float right)
        {
            if (left == 0 && right == 0)
            {
                Stop();
                return true;
            }

            lock (_lock)
            {
                if (_mustStopFirst || !IsSafe(left, right))
                {
                    StopWheels();
                    return false;
                }

                // Slow both wheels by the same factor, so that the turn keeps its shape.
                float limit = left + right < 0 ? MaxReverseSpeed : MaxForwardSpeed;
                float fastest = Math.Max(Math.Abs(left), Math.Abs(right));
                float factor = Math.Min(1, limit / fastest);
                _isDriving = true;
                _lastDrive = _getTime();
                _sendWheelSpeeds(left * factor, right * factor);
                return true;
            }
        }

        public void Stop()
        {
            lock (_lock)
            {
                _mustStopFirst = false;
                _isDriving = false;
                _sendWheelSpeeds(0, 0);
            }
        }

        /// <summary>Call this with every new sensor reading.</summary>
        public void HandleSensors(SensorState sensors)
        {
            lock (_lock)
            {
                _lastSensors = _getTime();
                UpdateHazard(Hazard.Edge, sensors.IsEdgeDetected);
                UpdateHazard(Hazard.PickedUp, sensors.IsPickedUp);
                UpdateHazard(Hazard.Falling, sensors.IsFalling);
                UpdateHazard(Hazard.ContactLost, false);
            }
        }

        /// <summary>Call this often. It notices when readings or drive commands stop arriving.</summary>
        public void CheckTimeouts()
        {
            lock (_lock)
            {
                TimeSpan now = _getTime();
                if (now - _lastSensors > ContactTimeout)
                {
                    UpdateHazard(Hazard.ContactLost, true);
                }
                if (_isDriving && now - _lastDrive > DriveTimeout)
                {
                    StopWheels();
                }
            }
        }

        private void UpdateHazard(Hazard hazard, bool isPresent)
        {
            TimeSpan now = _getTime();
            if (isPresent)
            {
                if (!_hazards.ContainsKey(hazard))
                {
                    StopWheels();
                    _mustStopFirst = true;
                }
                _hazards[hazard] = now;
            }
            else if (_hazards.TryGetValue(hazard, out TimeSpan lastSeen) && now - lastSeen >= ClearDelay)
            {
                _hazards.Remove(hazard);
            }
        }

        private bool IsSafe(float left, float right)
        {
            if (_hazards.Count == 0)
            {
                return true;
            }

            // At an edge he may still back straight away from it.
            bool onlyAtEdge = _hazards.Count == 1 && _hazards.ContainsKey(Hazard.Edge);
            bool isStraightBack = left < 0 && left == right;
            return onlyAtEdge && isStraightBack;
        }

        private void StopWheels()
        {
            if (_isDriving)
            {
                _isDriving = false;
                _sendWheelSpeeds(0, 0);
            }
        }
    }
}
