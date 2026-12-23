namespace Cozmos.Library.Vision
{
    /// <summary>
    /// Turns Cozmo and takes photos on the way. His tracks slip, so equal turns to both sides
    /// would not bring him back. Every turn is therefore worked out again from the heading he
    /// really has, and every photo keeps the heading it was really taken at.
    /// </summary>
    public class Scanner
    {
        /// <summary>His camera sees about 56 degrees, so photos this far apart overlap a little.</summary>
        private const float StepDegrees = 45;

        private readonly Mover _mover;
        private readonly Func<Photo> _takePhoto;
        private readonly Func<SensorState?> _getSensors;
        private volatile int _cancelCount;

        /// <param name="mover">Turns him.</param>
        /// <param name="takePhoto">Takes a photo once he stands still.</param>
        /// <param name="getSensors">Returns the latest sensor readings.</param>
        public Scanner(Mover mover, Func<Photo> takePhoto, Func<SensorState?> getSensors)
        {
            _mover = mover;
            _takePhoto = takePhoto;
            _getSensors = getSensors;
        }

        /// <summary>Looks ahead, left and right.</summary>
        public ScanResult ScanSides()
        {
            ScanResult result = Scan(new[] { 0, StepDegrees, -StepDegrees }, 0);

            // Show them from left to right, even if there are fewer because something stopped him.
            int[] order = { 1, 0, 2 };
            List<Photo> photos = order.Where(i => i < result.Photos.Count).Select(i => result.Photos[i]).ToList();
            return new ScanResult(result.IsComplete, result.Message, photos, result.FinalHeadingDegrees);
        }

        /// <summary>Turns right in a full circle, so that the photos also go from left to right.</summary>
        public ScanResult ScanCircle()
        {
            int count = (int)(360 / StepDegrees);
            float[] angles = Enumerable.Range(0, count).Select(i => -i * StepDegrees).ToArray();
            return Scan(angles, -360);
        }

        /// <summary>Ends the scan. The current turn has to be ended with Mover.Cancel.</summary>
        public void Cancel()
        {
            Interlocked.Increment(ref _cancelCount);
        }

        /// <param name="angles">Where to take photos, measured from where he faces now.</param>
        /// <param name="lastAngle">Where to end up.</param>
        private ScanResult Scan(float[] angles, float lastAngle)
        {
            int cancelCount = _cancelCount;
            List<Photo> photos = new List<Photo>();
            float startHeading = GetHeading();
            float turned = 0;  // keeps counting past 180, unlike his heading
            string? problem = null;

            foreach (float angle in angles.Append(lastAngle))
            {
                // Measure instead of adding up what he was told, since he can also slide while he stands.
                turned += MathF.IEEERemainder(GetHeading() - startHeading - turned, 360);
                float remaining = angle - turned;
                if (_cancelCount != cancelCount)
                {
                    problem = "he was told to stop";
                    break;
                }
                if (Math.Abs(remaining) > 1)
                {
                    MoveResult turn = _mover.Turn(remaining);
                    turned += turn.Amount;
                    if (!turn.IsComplete)
                    {
                        problem = turn.Message;
                        break;
                    }
                }
                if (photos.Count < angles.Length)
                {
                    photos.Add(_takePhoto());
                }
            }

            string message = problem == null
                ? $"Took {photos.Count} photos, and faces the way he did before"
                : $"Took {photos.Count} of {angles.Length} photos, and does not face the way he did before: {problem}";
            return new ScanResult(problem == null, message, photos, GetHeading());
        }

        private float GetHeading()
        {
            SensorState sensors = _getSensors() ?? throw new CozmoException("Contact with Cozmo was lost.");
            return sensors.HeadingDegrees;
        }
    }
}
