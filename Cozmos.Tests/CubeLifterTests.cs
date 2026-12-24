using Cozmos.Library;
using Cozmos.Library.Vision;
using System.Numerics;

namespace Cozmos.Tests
{
    /// <summary>A pretend Cozmo with slippery tracks, and a cube that he can see, push and lift.</summary>
    [TestClass]
    public class CubeLifterTests
    {
        private const float WheelDistance = 46;
        private const float CameraOffset = 18;
        private const float TouchDistance = 42;

        private readonly Reflexes _reflexes;
        private readonly CubeLifter _lifter;
        private readonly Mover _mover;
        private readonly Random _random = new Random(1);
        private TimeSpan _now = TimeSpan.FromSeconds(100);
        private (float Left, float Right) _wheels;
        private Vector2 _position;
        private float _heading;
        private uint _status;
        private SensorState _sensors = null!;
        private Vector2 _cube = new Vector2(180, 40);

        /// <summary>Which way the side with the marker points, as a heading.</summary>
        private float _cubeSide = 180;
        private bool _canBePickedUp = true;
        private bool _isTooSlippery;
        private bool _isCubeGone;
        private bool _hasCube;
        private bool _isArmDown = true;
        private int _lifts;
        private Action _whileLooking = () => { };

        public CubeLifterTests()
        {
            _reflexes = new Reflexes((left, right) => _wheels = (left, right), () => _now);
            _mover = new Mover(_reflexes, () => _sensors, Wait);
            Scanner scanner = new Scanner(_mover, TakePhoto, () => _sensors, photo => Look(), photo => new List<SeenVisitor>());
            _lifter = new CubeLifter(scanner, _mover, _reflexes, Look, LookAtArm, degrees => { }, MoveArm, Wait);
            for (int i = 0; i < 20; i++)
            {
                Wait(30);
            }
        }

        [TestMethod]
        [DataRow(180, 0, 180)]
        [DataRow(180, 40, 160)]
        [DataRow(200, -60, 210)]
        [DataRow(-150, 80, 0)]
        [DataRow(70, 0, 180)]   // too close to steer, so he has to go around
        [DataRow(230, 0, 140)]
        public void PicksUpACubeFromAnywhere(float x, float y, float side)
        {
            _cube = new Vector2(x, y);
            _cubeSide = side;
            CubeLiftResult result = _lifter.PickUp(null);
            Console.WriteLine(result.Message);
            Assert.IsTrue(result.IsComplete, result.Message);
            Assert.IsTrue(_hasCube);
            Assert.AreEqual((0f, 0f), _wheels);
        }

        [TestMethod]
        public void NoticesWhenHeMissed()
        {
            _isTooSlippery = true;
            CubeLiftResult result = _lifter.PickUp(Cube.Lamp);
            Assert.IsFalse(result.IsComplete);
            Assert.AreEqual(2, _lifts);
            Assert.Contains("still standing there", result.Message);
        }

        [TestMethod]
        public void DoesNotClaimACubeThatIsNowhere()
        {
            _isTooSlippery = true;
            _whileLooking = () => _isCubeGone = _lifts > 0;
            CubeLiftResult result = _lifter.PickUp(null);
            Assert.IsFalse(result.IsComplete);
            Assert.AreEqual(1, _lifts);
            Assert.Contains("neither in his arm", result.Message);
        }

        [TestMethod]
        public void DoesNotTryACubeOnItsSide()
        {
            _canBePickedUp = false;
            CubeLiftResult result = _lifter.PickUp(null);
            Assert.IsFalse(result.IsComplete);
            Assert.AreEqual(0, _lifts);
            Assert.Contains("on its side", result.Message);
        }

        [TestMethod]
        public void StopsAtAnEdge()
        {
            _whileLooking = () => _status = IsDrivingIn() ? PretendDriving.Edge : _status;
            CubeLiftResult result = _lifter.PickUp(null);
            Assert.IsFalse(result.IsComplete);
            Assert.Contains("edge detected", result.Message);
            Assert.AreEqual((0f, 0f), _wheels);
        }

        [TestMethod]
        public void StopsWhenTheCubeIsTakenAway()
        {
            _whileLooking = () => _isCubeGone |= IsDrivingIn();
            CubeLiftResult result = _lifter.PickUp(null);
            Assert.IsFalse(result.IsComplete);
            Assert.AreEqual(0, _lifts);
            Assert.Contains("lost sight", result.Message);
            Assert.AreEqual((0f, 0f), _wheels);
        }

        [TestMethod]
        public void CancelEndsIt()
        {
            _whileLooking = () =>
            {
                if (IsDrivingIn())
                {
                    _lifter.Cancel();
                    _mover.Cancel();
                }
            };
            CubeLiftResult result = _lifter.PickUp(null);
            Assert.IsFalse(result.IsComplete);
            Assert.AreEqual(0, _lifts);
            Assert.Contains("told to stop", result.Message);
            Assert.AreEqual((0f, 0f), _wheels);
        }

        [TestMethod]
        public void PutsTheCubeDownAndBacksAway()
        {
            Assert.IsTrue(_lifter.PutDown().IsComplete);
            Assert.AreEqual(-60, _position.X, 5);
        }

        /// <summary>He only looks while his wheels turn when he drives up to the cube.</summary>
        private bool IsDrivingIn()
        {
            return _wheels.Left > 0 && _wheels.Right > 0;
        }

        /// <summary>Where the cube is from his camera: X is ahead, and Y is to his left.</summary>
        private Vector2 GetCubePosition()
        {
            Vector2 way = _cube - _position;
            (float sin, float cos) = MathF.SinCos(_heading);
            return new Vector2(way.X * cos + way.Y * sin - CameraOffset, way.Y * cos - way.X * sin);
        }

        private float GetSideAngle()
        {
            return MathF.IEEERemainder(_cubeSide - 180 - float.RadiansToDegrees(_heading), 360) * -1;
        }

        private List<SeenCube> Look()
        {
            _whileLooking();
            Wait(66);
            List<SeenCube> cubes = new List<SeenCube>();
            Vector2 cube = GetCubePosition();
            float side = GetSideAngle();

            // Another side comes into view when this one is turned away too far.
            side = MathF.IEEERemainder(side, 90);
            bool isInView = cube.X > 30 && Math.Abs(cube.Y / cube.X) < 0.5f;
            if (isInView && !_isCubeGone && !_hasCube)
            {
                cubes.Add(new SeenCube(
                    Cube.Lamp, _canBePickedUp, cube.X * (1 + Noise(0.02f)), cube.Y + Noise(0.5f), side + Noise(8), 1));
            }
            return cubes;
        }

        private CubeMatch? LookAtArm()
        {
            Wait(66);
            return _hasCube ? new CubeMatch(Cube.Lamp, true, 0.7f) : null;
        }

        private float Noise(float size)
        {
            return (_random.NextSingle() * 2 - 1) * size;
        }

        private Photo TakePhoto()
        {
            Wait(100);
            return new Photo(Array.Empty<byte>(), _sensors.HeadingDegrees, 0);
        }

        private void MoveArm(float height)
        {
            bool wasDown = _isArmDown;
            _isArmDown = height == CozmoRobot.MinArmHeightMm;
            if (_isArmDown || !wasDown)
            {
                return;
            }
            _lifts++;
            Vector2 cube = GetCubePosition();
            bool isInPlace = cube.X < TouchDistance + 2 && Math.Abs(cube.Y) < 6;
            bool isStraight = Math.Abs(MathF.IEEERemainder(GetSideAngle(), 90)) < 15;
            Console.WriteLine($"lifts at {cube}, turned {MathF.IEEERemainder(GetSideAngle(), 90):F1}");
            _hasCube = isInPlace && isStraight && !_isTooSlippery;
        }

        private void Wait(int milliseconds)
        {
            for (int time = 0; time < milliseconds; time += 10)
            {
                Step(0.01f);
            }
        }

        private void Step(float seconds)
        {
            _now += TimeSpan.FromSeconds(seconds);

            // His tracks slip, and more to one side than to the other.
            float grip = _wheels.Right > _wheels.Left ? 0.9f : 0.7f;
            _heading += (_wheels.Right - _wheels.Left) / WheelDistance * grip * seconds;
            Vector2 forward = new Vector2(MathF.Cos(_heading), MathF.Sin(_heading));
            _position += forward * (_wheels.Left + _wheels.Right) / 2 * seconds;

            Vector2 cube = GetCubePosition();
            if (cube.X > 0 && cube.X < TouchDistance && Math.Abs(cube.Y) < 40)
            {
                _cube += forward * (TouchDistance - cube.X);  // he pushes it
            }

            byte[] message = new byte[91];
            BitConverter.GetBytes(_position.X).CopyTo(message, 12);
            BitConverter.GetBytes(_position.Y).CopyTo(message, 16);
            BitConverter.GetBytes(MathF.IEEERemainder(_heading, MathF.Tau)).CopyTo(message, 24);
            BitConverter.GetBytes(_status).CopyTo(message, 76);
            _sensors = SensorState.FromBytes(message);
            _reflexes.HandleSensors(_sensors);
            _reflexes.CheckTimeouts();
        }
    }
}
