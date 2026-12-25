using Cozmos.Library;

namespace Cozmos.Tests
{
    /// <summary>A pretend Cozmo drives around on paper, so these take no real time.</summary>
    [TestClass]
    public class MoverTests
    {
        private const float WheelDistance = 46;

        private readonly Reflexes _reflexes;
        private readonly Mover _mover;
        private TimeSpan _now = TimeSpan.FromSeconds(100);
        private (float Left, float Right) _wheels;
        private float _x = 500;
        private float _y = -200;
        private float _heading = 2.9f;  // close to where the angle jumps from 180 to -180
        private uint _status;
        private bool _isStuck;
        private Action _duringMove = () => { };
        private SensorState _sensors = null!;

        public MoverTests()
        {
            _reflexes = new Reflexes((left, right) => _wheels = (left, right), () => _now);
            _mover = new Mover(_reflexes, () => _sensors, Wait);
            for (int i = 0; i < 20; i++)
            {
                Wait(30);
            }
        }

        [TestMethod]
        [DataRow(200f)]
        [DataRow(-100f)]
        [DataRow(10f)]
        public void DrivesTheRightDistance(float distance)
        {
            MoveResult result = _mover.DriveDistance(distance, Speed.Slow);
            Assert.IsTrue(result.IsComplete, result.Message);
            Assert.AreEqual(distance, result.Amount, 3);
            Assert.AreEqual(500 + distance * MathF.Cos(2.9f), _x, 3);
            Assert.AreEqual((0f, 0f), _wheels);
        }

        [TestMethod]
        [DataRow(Speed.Slow, 50, 30)]
        [DataRow(Speed.Normal, 100, 60)]
        [DataRow(Speed.Fast, 150, 90)]
        public void EachSpeedArrivesAtTheSamePlace(Speed speed, float driveSpeed, float turnSpeed)
        {
            float fastest = 0;
            _duringMove = () => fastest = Math.Max(fastest, _wheels.Right);
            Assert.AreEqual(300, _mover.DriveDistance(300, speed).Amount, 5);
            Assert.AreEqual(Math.Min(driveSpeed, Reflexes.MaxForwardSpeed), fastest, 0.01f);

            fastest = 0;
            Assert.AreEqual(180, _mover.Turn(180, speed).Amount, 6);
            Assert.AreEqual(Math.Min(turnSpeed, Reflexes.MaxForwardSpeed), fastest, 0.01f);
        }

        [TestMethod]
        public void TheSpeedCanAlsoBeANumber()
        {
            float fastest = 0;
            _duringMove = () => fastest = Math.Max(fastest, _wheels.Right);
            Assert.AreEqual(300, _mover.DriveDistance(300, 75f).Amount, 5);
            Assert.AreEqual(75, fastest, 0.01f);

            fastest = 0;
            Assert.AreEqual(180, _mover.Turn(180, 45f).Amount, 6);
            Assert.AreEqual(45, fastest, 0.01f);
        }

        [TestMethod]
        [DataRow(90f)]
        [DataRow(-90f)]
        [DataRow(360f)]
        [DataRow(-720f)]
        public void TurnsTheRightAngle(float angle)
        {
            MoveResult result = _mover.Turn(angle, Speed.Slow);
            Assert.IsTrue(result.IsComplete, result.Message);
            Assert.AreEqual(angle, result.Amount, 4);
            Assert.AreEqual(2.9f + float.DegreesToRadians(angle), _heading, 0.07f);
            Assert.AreEqual((0f, 0f), _wheels);
        }

        [TestMethod]
        public void StopsAtAnEdgeAndSaysWhy()
        {
            _duringMove = () => _status = Distance() > 80 ? PretendDriving.Edge : 0;
            MoveResult result = _mover.DriveDistance(300, Speed.Slow);
            Assert.IsFalse(result.IsComplete);
            Assert.AreEqual(82, result.Amount, 4);
            Assert.Contains("edge detected", result.Message);

            // He may back away, but not turn or go on.
            _duringMove = () => { };
            Assert.IsFalse(_mover.Turn(90, Speed.Slow).IsComplete);
            Assert.IsFalse(_mover.DriveDistance(50, Speed.Slow).IsComplete);
            Assert.IsTrue(_mover.DriveDistance(-50, Speed.Slow).IsComplete);
        }

        [TestMethod]
        public void CancelEndsTheMove()
        {
            _duringMove = () =>
            {
                if (Distance() > 50)
                {
                    _mover.Cancel();
                }
            };
            MoveResult result = _mover.DriveDistance(300, Speed.Slow);
            Assert.IsFalse(result.IsComplete);
            Assert.Contains("told to stop", result.Message);
            Assert.AreEqual((0f, 0f), _wheels);
        }

        [TestMethod]
        public void GivesUpWhenHeIsStuck()
        {
            _isStuck = true;
            MoveResult result = _mover.DriveDistance(100, Speed.Slow);
            Assert.IsFalse(result.IsComplete);
            Assert.Contains("too long", result.Message);
            Assert.AreEqual((0f, 0f), _wheels);
        }

        private float Distance()
        {
            return MathF.Sqrt((_x - 500) * (_x - 500) + (_y + 200) * (_y + 200));
        }

        private void Wait(int milliseconds)
        {
            _now += TimeSpan.FromMilliseconds(milliseconds);
            if (!_isStuck)
            {
                float seconds = milliseconds / 1000f;
                float speed = (_wheels.Left + _wheels.Right) / 2;
                _x += speed * MathF.Cos(_heading) * seconds;
                _y += speed * MathF.Sin(_heading) * seconds;
                _heading += (_wheels.Right - _wheels.Left) / WheelDistance * seconds;
            }
            _duringMove();

            byte[] message = new byte[91];
            BitConverter.GetBytes(_x).CopyTo(message, 12);
            BitConverter.GetBytes(_y).CopyTo(message, 16);
            BitConverter.GetBytes(MathF.IEEERemainder(_heading, 2 * MathF.PI)).CopyTo(message, 24);
            BitConverter.GetBytes(_status).CopyTo(message, 76);
            _sensors = SensorState.FromBytes(message);
            _reflexes.HandleSensors(_sensors);
            _reflexes.CheckTimeouts();
        }
    }
}
