namespace Cozmos.Library.Vision
{
    /// <summary>
    /// Picks up a cube. Cozmo finds it, drives to a spot straight in front of one side, and then
    /// drives in slowly, steering by every picture on the way. Then he lifts it, backs up, and looks
    /// at his arm to see if he has it.
    /// </summary>
    public class CubeLifter
    {
        private const int MaxAttempts = 2;

        // ---- Lining up

        /// <summary>How far in front of the cube he lines up, measured from his camera.</summary>
        private const float StartMm = 120;

        /// <summary>From the point he turns around to his camera.</summary>
        private const float CameraOffsetMm = 18;

        /// <summary>His arm still slides in if he comes from this far to the side.</summary>
        private const float MaxSideAngle = 8;

        /// <summary>Closer than this, there is no room left to steer.</summary>
        private const float MinStartMm = 80;
        private const int MaxLineUps = 4;

        /// <summary>The angle of a cube is hard to see in one photo, so it is the average of a few.</summary>
        private const int PhotosToMeasure = 6;

        // ---- Driving in

        /// <summary>Millimeters per second.</summary>
        private const float DriveInSpeed = 25;

        /// <summary>How much faster one track goes for each degree that the cube is to the side.</summary>
        private const float SteerSpeed = 0.7f;
        private const float MaxSteerSpeed = 8;

        /// <summary>He steers until the cube is this far from his camera. His arm is then almost in it.</summary>
        private const float TouchMm = 45;

        /// <summary>
        /// Then he goes straight on, so that his arm is all the way in. That is at about 30 mm, and
        /// from there on he only pushes the cube along.
        /// </summary>
        private const float PushMm = 16;

        /// <summary>He stops if he does not see the cube in this many photos in a row.</summary>
        private const int MaxMissedPhotos = 5;

        /// <summary>About 15 seconds.</summary>
        private const int MaxDriveInPhotos = 220;

        // ---- Lifting

        private const float MarkerHeightMm = 22;
        private const float BackUpMm = 60;
        private const int ArmTimeMs = 2000;
        private const int HeadTimeMs = 600;

        private readonly Scanner _scanner;
        private readonly Mover _mover;
        private readonly Reflexes _reflexes;
        private readonly Func<List<SeenCube>> _look;
        private readonly Func<CubeMatch?> _lookAtArm;
        private readonly Action<float> _setHead;
        private readonly Action<float> _setArm;
        private readonly Action<int> _wait;
        private volatile bool _isStopped;

        /// <param name="scanner">Finds the cube.</param>
        /// <param name="mover">Drives and turns by a set amount.</param>
        /// <param name="reflexes">Steers him while he drives in.</param>
        /// <param name="look">Waits for the next camera picture, and returns the cubes in it.</param>
        /// <param name="lookAtArm">Waits for the next picture, and returns the cube that he holds in it.</param>
        /// <param name="setHead">Tilts his head to an angle in degrees.</param>
        /// <param name="setArm">Moves his arm to a height in millimeters.</param>
        /// <param name="wait">Waits for some milliseconds.</param>
        public CubeLifter(
            Scanner scanner, Mover mover, Reflexes reflexes, Func<List<SeenCube>> look, Func<CubeMatch?> lookAtArm,
            Action<float> setHead, Action<float> setArm, Action<int> wait)
        {
            _scanner = scanner;
            _mover = mover;
            _reflexes = reflexes;
            _look = look;
            _lookAtArm = lookAtArm;
            _setHead = setHead;
            _setArm = setArm;
            _wait = wait;
        }

        /// <summary>Ends it. The current move has to be ended with Mover.Cancel and Scanner.Cancel.</summary>
        public void Cancel()
        {
            _isStopped = true;
        }

        /// <param name="cube">Which cube to pick up, or null for the first one that he sees.</param>
        public CubeLiftResult PickUp(Cube? cube)
        {
            _isStopped = false;
            string problem = "";
            for (int attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                _setArm(CozmoRobot.MinArmHeightMm);
                _wait(ArmTimeMs);

                (SeenCube? target, problem) = LineUp(cube);
                if (target == null)
                {
                    return new CubeLiftResult(false, problem);
                }
                cube = target.Cube;  // from here on, no other one will do

                problem = DriveIn(target.Cube);
                if (problem != "")
                {
                    return new CubeLiftResult(false, $"Did not reach {cube}: {problem}");
                }

                problem = Lift();
                if (problem != "")
                {
                    return new CubeLiftResult(false, $"Could not check if he has {cube}: {problem}");
                }
                bool hasCube = IsInArm(target.Cube);
                _setArm(CozmoRobot.MaxArmHeightMm);
                _setHead(0);
                _wait(ArmTimeMs);
                if (hasCube)
                {
                    return new CubeLiftResult(true, $"He has {cube}. He holds it up high, in front of him");
                }
                if (!CanSee(target.Cube))
                {
                    return new CubeLiftResult(false, $"Tried to lift {cube}, but now he sees it neither in his arm nor in front of him");
                }
            }
            return new CubeLiftResult(false, $"Tried {MaxAttempts} times, but {cube} is still standing there");
        }

        /// <summary>Lowers the cube, and backs away from it.</summary>
        public CubeLiftResult PutDown()
        {
            _isStopped = false;
            _setArm(CozmoRobot.MinArmHeightMm);
            _wait(ArmTimeMs);
            if (_isStopped)
            {
                return new CubeLiftResult(false, "He was told to stop");
            }
            MoveResult back = _mover.DriveDistance(-BackUpMm, Speed.Slow);
            return new CubeLiftResult(back.IsComplete, back.IsComplete
                ? "Lowered his arm and backed away"
                : $"Lowered his arm, but could not back away. {back.Message}");
        }

        /// <summary>
        /// Gets him straight in front of the cube, facing it. Returns null and the problem if he
        /// cannot do it.
        /// </summary>
        private (SeenCube? Cube, string Problem) LineUp(Cube? cube)
        {
            for (int i = 0; i < MaxLineUps; i++)
            {
                _setHead(0);
                _wait(HeadTimeMs);
                CubeSearchResult search = _scanner.FindCube(cube);
                if (search.Cube == null || _isStopped)
                {
                    return (null, _isStopped ? "He was told to stop" : search.Message);
                }
                if (!search.Cube.CanBePickedUp)
                {
                    return (null, search.Message);
                }

                cube = search.Cube.Cube;
                SeenCube? target = Measure(search.Cube.Cube);
                if (target == null)
                {
                    continue;
                }
                if (Math.Abs(target.SideAngleDegrees) <= MaxSideAngle && target.AheadMm >= MinStartMm)
                {
                    return (target, "");
                }

                MoveResult move = DriveInFrontOf(target);
                if (!move.IsComplete)
                {
                    return (null, $"Could not get in front of {cube}. {move.Message}");
                }
            }
            return (null, $"Could not line up with {cube}");
        }

        /// <summary>Averages a few photos. Returns null if he does not see the cube in most of them.</summary>
        private SeenCube? Measure(Cube cube)
        {
            List<SeenCube> seen = Enumerable.Range(0, PhotosToMeasure)
                .Select(i => Look(cube))
                .OfType<SeenCube>()
                .ToList();
            if (seen.Count <= PhotosToMeasure / 2)
            {
                return null;
            }
            return new SeenCube(
                cube, true, seen.Average(one => one.AheadMm), seen.Average(one => one.LeftMm),
                seen.Average(one => one.SideAngleDegrees), seen.Average(one => one.Score));
        }

        /// <summary>
        /// Drives to the spot in front of the cube and turns to face it. He only drives forward,
        /// because he cannot sense an edge behind him.
        /// </summary>
        private MoveResult DriveInFrontOf(SeenCube cube)
        {
            // Go to the cube, and from there straight out from the side that he sees.
            (float sin, float cos) = MathF.SinCos(float.DegreesToRadians(cube.SideAngleDegrees));
            const float Distance = StartMm + CameraOffsetMm;
            float ahead = CameraOffsetMm + cube.AheadMm - Distance * cos;
            float left = cube.LeftMm + Distance * sin;

            float direction = float.RadiansToDegrees(MathF.Atan2(left, ahead));
            MoveResult move = _mover.Turn(direction, Speed.Normal);
            if (move.IsComplete)
            {
                move = _mover.DriveDistance(MathF.Sqrt(ahead * ahead + left * left), Speed.Normal);
            }
            if (move.IsComplete)
            {
                move = _mover.Turn(MathF.IEEERemainder(-cube.SideAngleDegrees - direction, 360), Speed.Normal);
            }
            return move;
        }

        /// <summary>
        /// Drives up to the cube until his arm is in it. Returns the problem, or nothing if it worked.
        /// </summary>
        private string DriveIn(Cube cube)
        {
            string? problem = "he took too long";
            int missed = 0;
            float steer = 0;
            float head = float.NaN;
            _reflexes.Stop();

            for (int i = 0; i < MaxDriveInPhotos; i++)
            {
                SeenCube? seen = Look(cube);
                missed = seen == null ? missed + 1 : 0;
                if (_isStopped)
                {
                    problem = "he was told to stop";
                    break;
                }
                if (missed == MaxMissedPhotos)
                {
                    problem = "he lost sight of it";
                    break;
                }
                if (seen != null)
                {
                    if (seen.AheadMm <= TouchMm)
                    {
                        problem = null;
                        break;
                    }
                    steer = Math.Clamp(seen.DegreesLeft * SteerSpeed, -MaxSteerSpeed, MaxSteerSpeed);

                    // The closer he gets, the further down he has to look. Small changes would only shake the picture.
                    float wantedHead = CameraView.GetHeadAngle(seen.AheadMm, MarkerHeightMm);
                    if (!(Math.Abs(wantedHead - head) < 2))
                    {
                        head = wantedHead;
                        _setHead(head);
                    }
                }
                if (!_reflexes.Drive(DriveInSpeed - steer, DriveInSpeed + steer))
                {
                    problem = string.Join(", ", _reflexes.GetHazards().Select(HazardText.Describe));
                    break;
                }
            }
            _reflexes.Stop();
            if (problem != null)
            {
                return problem;
            }

            MoveResult push = _mover.DriveDistance(PushMm, Speed.Slow);
            return push.IsComplete ? "" : push.Message;
        }

        /// <summary>
        /// Lifts, and backs up over the ground that he has just covered. From there he could see the cube
        /// if he had missed it.
        /// </summary>
        private string Lift()
        {
            _setArm(CozmoRobot.MaxArmHeightMm);
            _wait(ArmTimeMs);
            if (_isStopped)
            {
                return "he was told to stop";
            }
            MoveResult back = _mover.DriveDistance(-BackUpMm, Speed.Slow);
            return back.IsComplete ? "" : back.Message;
        }

        /// <summary>Lowers his arm to where his camera can see what is in it. The cube stays off the floor.</summary>
        private bool IsInArm(Cube cube)
        {
            _setArm(CubeFinder.HeldArmMm);
            _setHead(CubeFinder.HeldHeadDegrees);
            _wait(ArmTimeMs);
            return Enumerable.Range(0, PhotosToMeasure).Any(i => _lookAtArm()?.Cube == cube);
        }

        /// <summary>One photo is not enough, since any one of them can be blurred.</summary>
        private bool CanSee(Cube cube)
        {
            return Enumerable.Range(0, PhotosToMeasure).Any(i => Look(cube) != null);
        }

        private SeenCube? Look(Cube cube)
        {
            return _look().FirstOrDefault(seen => seen.Cube == cube);
        }
    }
}
