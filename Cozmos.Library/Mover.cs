namespace Cozmos.Library
{
    /// <summary>
    /// Drives a set distance or turns a set angle. Cozmo reports his own position, so this
    /// watches it, slows down near the end, and stops when he gets there.
    /// </summary>
    public class Mover
    {
        /// <summary>Millimeters per second. Below this, his wheels may not turn.</summary>
        private const float MinSpeed = 15;

        // He slows down near the end: this is the speed for each millimeter or degree that is left. With
        // more, he brakes later, and arrives sooner but less exactly.
        private const float DriveBraking = 3;
        private const float TurnBraking = 1.5f;

        /// <summary>He rolls on a little after the wheels stop, so stop this far early.</summary>
        private const float Tolerance = 2;

        private const int CheckIntervalMs = 30;

        /// <summary>Time for him to come to rest before the final measurement.</summary>
        private const int SettleTimeMs = 200;

        private readonly Reflexes _reflexes;
        private readonly Func<SensorState?> _getSensors;
        private readonly Action<int> _wait;
        private readonly object _oneMoveAtATime = new object();
        private volatile int _cancelCount;

        /// <param name="reflexes">Every wheel command goes through these.</param>
        /// <param name="getSensors">Returns the latest sensor readings.</param>
        /// <param name="wait">Waits for some milliseconds. Tests use a pretend wait.</param>
        public Mover(Reflexes reflexes, Func<SensorState?> getSensors, Action<int> wait)
        {
            _reflexes = reflexes;
            _getSensors = getSensors;
            _wait = wait;
        }

        /// <summary>Drives straight, and returns when done. Negative is backward.</summary>
        public MoveResult DriveDistance(float millimeters, Speed speed)
        {
            return DriveDistance(millimeters, Speeds.GetDriveSpeed(speed));
        }

        /// <param name="millimeters">Negative is backward.</param>
        /// <param name="wheelSpeed">Millimeters per second.</param>
        public MoveResult DriveDistance(float millimeters, float wheelSpeed)
        {
            int cancelCount = _cancelCount;
            lock (_oneMoveAtATime)
            {
                SensorState start = GetSensors();
                float heading = float.DegreesToRadians(start.HeadingDegrees);

                float GetDistance()
                {
                    // How far he is from the start, measured along the way he was facing.
                    SensorState now = GetSensors();
                    float x = now.PositionXMm - start.PositionXMm;
                    float y = now.PositionYMm - start.PositionYMm;
                    return x * MathF.Cos(heading) + y * MathF.Sin(heading);
                }

                bool Drive(float remaining)
                {
                    float wheels = Math.Clamp(remaining * DriveBraking, MinSpeed, wheelSpeed) * Math.Sign(millimeters);
                    return _reflexes.Drive(wheels, wheels);
                }

                return Move(millimeters, "mm", GetDistance, Drive, cancelCount);
            }
        }

        /// <summary>Turns on the spot, and returns when done. Positive is left.</summary>
        public MoveResult Turn(float degrees, Speed speed)
        {
            return Turn(degrees, Speeds.GetTurnSpeed(speed));
        }

        /// <param name="degrees">Positive is left.</param>
        /// <param name="wheelSpeed">Millimeters per second. One track goes forward this fast, and the other one backward.</param>
        public MoveResult Turn(float degrees, float wheelSpeed)
        {
            int cancelCount = _cancelCount;
            lock (_oneMoveAtATime)
            {
                float lastHeading = GetSensors().HeadingDegrees;
                float turned = 0;

                float GetAngle()
                {
                    // His heading jumps from 180 to -180, so add up the small changes instead.
                    float heading = GetSensors().HeadingDegrees;
                    turned += MathF.IEEERemainder(heading - lastHeading, 360);
                    lastHeading = heading;
                    return turned;
                }

                bool Drive(float remaining)
                {
                    float wheels = Math.Clamp(remaining * TurnBraking, MinSpeed, wheelSpeed) * Math.Sign(degrees);
                    return _reflexes.Drive(-wheels, wheels);
                }

                return Move(degrees, "degrees", GetAngle, Drive, cancelCount);
            }
        }

        /// <summary>Ends the current move, and any that are waiting for their turn.</summary>
        public void Cancel()
        {
            Interlocked.Increment(ref _cancelCount);
        }

        /// <param name="target">How far to go. The sign is the direction.</param>
        /// <param name="unit">The unit of the target, for the message.</param>
        /// <param name="getProgress">Returns how far he is now, in the same unit.</param>
        /// <param name="drive">Drives, given how much is left. Returns false if it is not safe.</param>
        /// <param name="cancelCount">The number of cancels when the move was asked for.</param>
        private MoveResult Move(
            float target, string unit, Func<float> getProgress, Func<float, bool> drive, int cancelCount)
        {
            string? problem = "he took too long, so something may be blocking him";
            float timeLimitMs = 3000 + Math.Abs(target) * 50;
            _reflexes.Stop();

            for (float time = 0; time < timeLimitMs; time += CheckIntervalMs)
            {
                float remaining = Math.Abs(target) - getProgress() * Math.Sign(target);
                if (remaining <= Tolerance)
                {
                    problem = null;
                    break;
                }
                if (_cancelCount != cancelCount)
                {
                    problem = "he was told to stop";
                    break;
                }
                if (!drive(remaining))
                {
                    problem = DescribeDanger();
                    break;
                }
                _wait(CheckIntervalMs);
            }

            _reflexes.Stop();
            _wait(SettleTimeMs);

            float amount = getProgress();
            string message = $"Moved {amount:F0} {unit}";
            if (problem != null)
            {
                message += $", then stopped: {problem}";
            }
            return new MoveResult(problem == null, amount, message);
        }

        private string DescribeDanger()
        {
            List<Hazard> hazards = _reflexes.GetHazards();
            return hazards.Count == 0
                ? "there was a danger, but it is over now"
                : string.Join(", ", hazards.Select(HazardText.Describe));
        }

        private SensorState GetSensors()
        {
            return _getSensors() ?? throw new CozmoException("Cozmo is not connected.");
        }
    }
}
