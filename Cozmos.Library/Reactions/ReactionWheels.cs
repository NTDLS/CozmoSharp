namespace Cozmos.Library.Reactions
{
    /// <summary>
    /// Moves his wheels during a reaction. He keeps checking which way he faces, so that quick
    /// turns to both sides still end where they started.
    /// </summary>
    public class ReactionWheels
    {
        /// <summary>Millimeters per second. Below this, his wheels may not turn.</summary>
        private const float MinSpeed = 15;

        /// <summary>Degrees. This is close enough.</summary>
        private const float Tolerance = 3;

        private readonly Reflexes _reflexes;
        private readonly Func<SensorState?> _getSensors;
        private float _lastHeading;
        private float _turned;

        public ReactionWheels(Reflexes reflexes, Func<SensorState?> getSensors)
        {
            _reflexes = reflexes;
            _getSensors = getSensors;
        }

        /// <summary>Call this first. The way he faces now becomes 0 degrees.</summary>
        public void Start()
        {
            _reflexes.Stop();
            _turned = 0;
            _lastHeading = _getSensors()?.HeadingDegrees ?? 0;
        }

        /// <summary>Call this often during a step. Returns false if it is not safe to drive.</summary>
        public bool Update(ReactionStep step)
        {
            MeasureTurn();
            if (step.TurnTo != null)
            {
                float remaining = step.TurnTo.Value - _turned;
                if (Math.Abs(remaining) > Tolerance)
                {
                    // Slow down near the end, so that he does not turn too far.
                    float speed = Math.Clamp(Math.Abs(remaining) * 4, MinSpeed, step.WheelSpeed);
                    speed *= Math.Sign(remaining);
                    return _reflexes.Drive(-speed, speed);
                }
            }
            else if (step.DriveDirection != 0)
            {
                float speed = step.WheelSpeed * step.DriveDirection;
                return _reflexes.Drive(speed, speed);
            }
            return _reflexes.Drive(0, 0);
        }

        public void Stop()
        {
            _reflexes.Stop();
        }

        private void MeasureTurn()
        {
            // His heading jumps from 180 to -180, so add up the small changes instead.
            float heading = _getSensors()?.HeadingDegrees ?? _lastHeading;
            _turned += MathF.IEEERemainder(heading - _lastHeading, 360);
            _lastHeading = heading;
        }
    }
}
