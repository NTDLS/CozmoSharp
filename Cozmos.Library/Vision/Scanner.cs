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

        /// <summary>He faces something when it is no further to the side than this.</summary>
        private const float FacingDegrees = 3;

        /// <summary>His tracks slip, so one turn may not be enough to face something.</summary>
        private const int MaxFacingTurns = 4;

        private readonly Mover _mover;
        private readonly Func<Photo> _takePhoto;
        private readonly Func<SensorState?> _getSensors;
        private readonly Func<Photo, List<SeenCube>> _findCubes;
        private readonly Func<Photo, List<SeenVisitor>> _findVisitors;
        private volatile int _cancelCount;

        /// <param name="mover">Turns him.</param>
        /// <param name="takePhoto">Takes a photo once he stands still.</param>
        /// <param name="getSensors">Returns the latest sensor readings.</param>
        /// <param name="findCubes">Returns the cubes in a photo, nearest first.</param>
        /// <param name="findVisitors">Returns the people, cats and dogs in a photo, the most certain one first.</param>
        public Scanner(
            Mover mover, Func<Photo> takePhoto, Func<SensorState?> getSensors,
            Func<Photo, List<SeenCube>> findCubes, Func<Photo, List<SeenVisitor>> findVisitors)
        {
            _mover = mover;
            _takePhoto = takePhoto;
            _getSensors = getSensors;
            _findCubes = findCubes;
            _findVisitors = findVisitors;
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

        /// <summary>
        /// Looks ahead, to both sides and then behind him, until he sees a cube. Then he turns to face it.
        /// If there is none, he ends up facing the way he did before.
        /// </summary>
        /// <param name="cube">Which cube to look for, or null for any.</param>
        public CubeSearchResult FindCube(Cube? cube)
        {
            SeenCube? Find(Photo photo)
            {
                SeenCube? seen = _findCubes(photo).FirstOrDefault(other => cube == null || other.Cube == cube);
                cube = seen?.Cube ?? cube;  // so that he does not swap it for another one while he turns
                return seen;
            }

            (SeenCube? found, string problem) = FindAndFace(
                Find, seen => seen.DegreesLeft, () => cube?.ToString() ?? "a cube");
            return new CubeSearchResult(found, found == null ? problem : DescribePosition(found));
        }

        /// <summary>The same for a person, cat or dog.</summary>
        /// <param name="kind">Who to look for, or null for anybody.</param>
        public VisitorSearchResult FindVisitor(Visitor? kind)
        {
            SeenVisitor? Find(Photo photo)
            {
                SeenVisitor? seen = _findVisitors(photo).FirstOrDefault(other => kind == null || other.Kind == kind);
                kind = seen?.Kind ?? kind;
                return seen;
            }

            (SeenVisitor? found, string problem) = FindAndFace(
                Find, seen => seen.DegreesLeft, () => kind == null ? "a person, cat or dog" : $"a {kind.ToString()!.ToLowerInvariant()}");
            return new VisitorSearchResult(found, found == null ? problem : $"Found {found}");
        }

        /// <param name="find">Returns what he looks for if it is in the photo, or null.</param>
        /// <param name="getDegreesLeft">How far he has to turn to face it.</param>
        /// <param name="getName">What he looks for, or what he has found.</param>
        /// <returns>What he faces now, or null and the reason.</returns>
        private (T? Found, string Problem) FindAndFace<T>(
            Func<Photo, T?> find, Func<T, float> getDegreesLeft, Func<string> getName) where T : class
        {
            int cancelCount = _cancelCount;
            T? seen = null;
            bool IsInPhoto(Photo photo)
            {
                seen = find(photo);
                return seen != null;
            }

            // From the right side he goes on turning right, until he has looked everywhere.
            float[] angles = { 0, 45, -45, -90, -135, -180, -225, -270 };
            ScanResult look = Scan(angles, -360, IsInPhoto);
            if (seen == null)
            {
                return (null, look.IsComplete
                    ? $"Looked all around, but did not see {getName()}. He faces the way he did before"
                    : $"Did not see {getName()} before he had to stop. {look.Message}");
            }

            for (int i = 0; i < MaxFacingTurns && Math.Abs(getDegreesLeft(seen)) > FacingDegrees; i++)
            {
                if (_cancelCount != cancelCount)
                {
                    return (null, $"Saw {getName()}, but he was told to stop");
                }
                MoveResult turn = _mover.Turn(getDegreesLeft(seen), Speed.Normal);
                if (!turn.IsComplete)
                {
                    return (null, $"Saw {getName()}, but could not turn to it. {turn.Message}");
                }
                if (!IsInPhoto(_takePhoto()))
                {
                    return (null, $"Saw {getName()}, but lost sight of it when he turned to it");
                }
            }
            return (seen, "");
        }

        private static string DescribePosition(SeenCube seen)
        {
            string direction = Math.Abs(seen.DegreesLeft) <= FacingDegrees
                ? "straight ahead"
                : $"{Math.Abs(seen.DegreesLeft):F0} degrees to his {(seen.DegreesLeft > 0 ? "left" : "right")}";
            string grip = seen.CanBePickedUp
                ? "The bar on it is at the bottom or top, so his arm can hold it"
                : "It lies on its side, so his arm cannot hold it from anywhere until somebody sets it upright";
            return $"Found {seen.Cube}. It is {direction}, about {seen.DistanceMm:F0} mm from his camera. {grip}";
        }

        /// <summary>Ends the scan. The current turn has to be ended with Mover.Cancel.</summary>
        public void Cancel()
        {
            Interlocked.Increment(ref _cancelCount);
        }

        /// <param name="angles">Where to take photos, measured from where he faces now.</param>
        /// <param name="lastAngle">Where to end up.</param>
        /// <param name="isEnough">Looks at each photo, and returns true to stop right there.</param>
        private ScanResult Scan(float[] angles, float lastAngle, Func<Photo, bool>? isEnough = null)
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
                    MoveResult turn = _mover.Turn(remaining, Speed.Normal);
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
                    if (isEnough != null && isEnough(photos[^1]))
                    {
                        return new ScanResult(true, "Found it", photos, GetHeading());
                    }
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
