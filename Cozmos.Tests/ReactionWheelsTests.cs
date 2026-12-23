using Cozmos.Library;
using Cozmos.Library.Reactions;

namespace Cozmos.Tests
{
    /// <summary>
    /// A pretend Cozmo performs the reactions on paper. Like the real one on carpet, he needs time
    /// to speed up, and his readings arrive a little late.
    /// </summary>
    [TestClass]
    public class ReactionWheelsTests
    {
        /// <summary>Wider than his real 46 mm, because his tracks slip when he turns.</summary>
        private const float WheelDistance = 65;

        /// <summary>Millimeters per second, for each interval.</summary>
        private const float SpeedUp = 1.4f;
        private const float SlowDown = 5;
        private const int IntervalMs = 20;

        private readonly Reflexes _reflexes;
        private readonly ReactionWheels _wheels;
        private readonly ReactionPlayer _player;
        private readonly Queue<SensorState> _onTheirWay = new Queue<SensorState>();
        private SensorState _sensors = null!;
        private TimeSpan _now = TimeSpan.FromSeconds(100);
        private (float Left, float Right) _speeds;
        private float _left;
        private float _right;
        private float _x;
        private float _y;
        private float _heading = 3.1f;  // close to where the angle jumps from 180 to -180
        private float _mostLeft;
        private float _mostRight;
        private float _furthestBack;
        private uint _status;

        public ReactionWheelsTests()
        {
            _reflexes = new Reflexes((left, right) => _speeds = (left, right), () => _now);
            _wheels = new ReactionWheels(_reflexes, () => _sensors);
            _player = new ReactionPlayer(step => { }, _wheels.Update, () => _now, milliseconds => Wait());
            for (int i = 0; i < 40; i++)
            {
                Wait();
            }
            _wheels.Start();
        }

        [TestMethod]
        [DataRow(Reaction.ShakeHead, 10)]
        [DataRow(Reaction.HappyWiggle, 6)]
        [DataRow(Reaction.Tantrum, 5)]
        [DataRow(Reaction.LookAround, 40)]
        [DataRow(Reaction.Dizzy, 6)]
        public void TurnsToBothSidesAndEndsWhereItStarted(Reaction reaction, int atLeast)
        {
            Assert.IsTrue(_player.Play(ReactionScripts.Get(reaction)));
            Assert.IsGreaterThan(atLeast, _mostLeft);
            Assert.IsGreaterThan(atLeast, _mostRight);
            Assert.AreEqual(0, GetTurn(), 5);
            Assert.AreEqual((0f, 0f), _speeds);
        }

        [TestMethod]
        public void CelebrateSpinsAroundOnce()
        {
            Assert.IsTrue(_player.Play(ReactionScripts.Get(Reaction.Celebrate)));
            Assert.AreEqual(360, GetTurn(), 6);
        }

        [TestMethod]
        public void StartledGoesBackToWhereItWas()
        {
            Assert.IsTrue(_player.Play(ReactionScripts.Get(Reaction.Startled)));
            Assert.IsLessThan(-10, _furthestBack);
            Assert.IsGreaterThan(-30, _furthestBack);
            Assert.AreEqual(0, GetForward(), 5);
        }

        [TestMethod]
        public void SneakGoesForward()
        {
            Assert.IsTrue(_player.Play(ReactionScripts.Get(Reaction.Sneak)));
            Assert.AreEqual(35, GetForward(), 10);
        }

        [TestMethod]
        public void EveryReactionWithWheelsEndsAtAnEdge()
        {
            foreach (Reaction reaction in Enum.GetValues<Reaction>().Where(ReactionScripts.UsesWheels))
            {
                _status = 0;
                for (int i = 0; i < 40; i++)
                {
                    Wait();
                }
                _wheels.Start();
                _status = PretendDriving.Edge;
                Assert.IsFalse(_player.Play(ReactionScripts.Get(reaction)), reaction.ToString());
                Assert.AreEqual((0f, 0f), _speeds, reaction.ToString());
            }
        }

        [TestMethod]
        public void OnlyTheNewReactionsUseHisWheels()
        {
            foreach (Reaction reaction in Enum.GetValues<Reaction>())
            {
                Assert.AreEqual(reaction >= Reaction.ShakeHead, ReactionScripts.UsesWheels(reaction), reaction.ToString());
            }
        }

        private static float Follow(float speed, float target)
        {
            bool speedsUp = Math.Abs(target) > Math.Abs(speed) && target * speed >= 0;
            float change = speedsUp ? SpeedUp : SlowDown;
            return speed + Math.Clamp(target - speed, -change, change);
        }

        private float GetTurn()
        {
            return float.RadiansToDegrees(_heading - 3.1f);
        }

        private float GetForward()
        {
            return _x * MathF.Cos(3.1f) + _y * MathF.Sin(3.1f);
        }

        private void Wait()
        {
            const float Seconds = IntervalMs / 1000f;
            _now += TimeSpan.FromMilliseconds(IntervalMs);
            _left = Follow(_left, _speeds.Left);
            _right = Follow(_right, _speeds.Right);
            float speed = (_left + _right) / 2;
            _x += speed * MathF.Cos(_heading) * Seconds;
            _y += speed * MathF.Sin(_heading) * Seconds;
            _heading += (_right - _left) / WheelDistance * Seconds;
            _mostLeft = Math.Max(_mostLeft, GetTurn());
            _mostRight = Math.Max(_mostRight, -GetTurn());
            _furthestBack = Math.Min(_furthestBack, GetForward());

            byte[] message = new byte[91];
            BitConverter.GetBytes(MathF.IEEERemainder(_heading, 2 * MathF.PI)).CopyTo(message, 24);
            BitConverter.GetBytes(_status).CopyTo(message, 76);
            _onTheirWay.Enqueue(SensorState.FromBytes(message));
            _sensors = _onTheirWay.Count > 3 ? _onTheirWay.Dequeue() : _onTheirWay.Peek();
            _reflexes.HandleSensors(_sensors);
            _reflexes.CheckTimeouts();
        }

        [TestMethod]
        public void EveryReactionShowsWithoutWheels()
        {
            foreach (Reaction reaction in Enum.GetValues<Reaction>())
            {
                bool shows = ReactionScripts.Get(reaction).Any(step =>
                    step.Emotion != null || step.CloseEyes != null || step.Look != null || step.Arm != null || step.Lights != null);
                Assert.IsTrue(shows, $"{reaction} does nothing you can see on his charger");
            }
        }
    }
}
