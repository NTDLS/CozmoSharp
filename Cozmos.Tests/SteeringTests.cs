using Cozmos.Library;
using Cozmos.Cockpit;

namespace Cozmos.Tests
{
    [TestClass]
    public class SteeringTests
    {
        private readonly PretendDriving _cozmo = new PretendDriving();
        private readonly Steering _steering;

        public SteeringTests()
        {
            _steering = new Steering(_cozmo.Reflexes.Drive, _cozmo.Reflexes.Stop) { DriveSpeed = 50 };
            _cozmo.GetReady();
        }

        [TestMethod]
        public void EachDirectionTurnsTheRightWheels()
        {
            AssertWheels(50, 50, Direction.Forward);
            AssertWheels(-40, -40, Direction.Backward);
            AssertWheels(-30, 30, Direction.Left);
            AssertWheels(30, -30, Direction.Right);
            AssertWheels(20, 80, Direction.Forward, Direction.Left);
            AssertWheels(0, 0, Direction.Forward, Direction.Backward);
        }

        [TestMethod]
        public void LettingGoStopsHim()
        {
            _steering.Press(Direction.Forward);
            _steering.Release(Direction.Forward);
            Assert.AreEqual((0f, 0f), _cozmo.Wheels);
        }

        [TestMethod]
        public void HeldKeyDoesNotRestartHimAfterADanger()
        {
            _steering.Press(Direction.Forward);
            _cozmo.Sense(PretendDriving.PickedUp);
            _cozmo.Wait(400);
            _cozmo.Sense(0);
            _steering.Press(Direction.Forward);  // the key repeating
            _steering.Update();
            Assert.IsTrue(_steering.IsRefused);

            _steering.Press(Direction.Backward);  // cancels out, but is not letting go
            _steering.Release(Direction.Backward);
            Assert.AreEqual((0f, 0f), _cozmo.Wheels);

            _steering.Release(Direction.Forward);
            _steering.Press(Direction.Forward);
            Assert.AreEqual((50f, 50f), _cozmo.Wheels);
        }

        private void AssertWheels(float left, float right, params Direction[] directions)
        {
            _steering.Stop();
            foreach (Direction direction in directions)
            {
                _steering.Press(direction);
            }
            Assert.AreEqual(left, _cozmo.Wheels.Left, 0.01f);
            Assert.AreEqual(right, _cozmo.Wheels.Right, 0.01f);
        }
    }
}
