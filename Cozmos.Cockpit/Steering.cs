using Cozmos.Library;

namespace Cozmos.Cockpit
{
    /// <summary>
    /// Turns held keys and buttons into wheel speeds.
    /// </summary>
    public class Steering
    {
        private readonly Func<float, float, bool> _drive;
        private readonly Action _stop;
        private readonly HashSet<Direction> _held = new HashSet<Direction>();

        /// <param name="drive">Sets the wheel speeds, and returns false if that is not safe.</param>
        /// <param name="stop">Stops Cozmo.</param>
        public Steering(Func<float, float, bool> drive, Action stop)
        {
            _drive = drive;
            _stop = stop;
        }

        /// <summary>For driving straight, in millimeters per second.</summary>
        public float DriveSpeed { get; set; } = Speeds.GetDriveSpeed(Speed.Normal);

        /// <summary>For turning on the spot, in millimeters per second.</summary>
        public float TurnSpeed
        {
            get { return DriveSpeed * Speeds.TurnFactor; }
        }

        /// <summary>True if he was stopped by a danger, and the controls are still held.</summary>
        public bool IsRefused { get; private set; }

        public void Press(Direction direction)
        {
            if (_held.Contains(direction))
            {
                return;  // Windows repeats a key that is held down
            }
            if (_held.Count == 0)
            {
                _stop();  // a fresh press is what lets him drive again after a danger
            }
            _held.Add(direction);
            Update();
        }

        public void Release(Direction direction)
        {
            if (_held.Remove(direction))
            {
                if (_held.Count == 0)
                {
                    Stop();
                }
                else
                {
                    Update();
                }
            }
        }

        public void Stop()
        {
            _held.Clear();
            IsRefused = false;
            _stop();
        }

        /// <summary>Call this from a timer, because he only drives while he keeps being told to.</summary>
        public void Update()
        {
            if (_held.Count == 0)
            {
                return;
            }

            float forward = Amount(Direction.Forward) - Amount(Direction.Backward);
            float right = Amount(Direction.Right) - Amount(Direction.Left);
            float leftWheel = forward * DriveSpeed + right * TurnSpeed;
            float rightWheel = forward * DriveSpeed - right * TurnSpeed;

            if (IsRefused && leftWheel == 0 && rightWheel == 0)
            {
                return;  // opposite controls cancel out, but that is not letting go
            }
            IsRefused = !_drive(leftWheel, rightWheel);
        }

        private float Amount(Direction direction)
        {
            return _held.Contains(direction) ? 1 : 0;
        }
    }
}
