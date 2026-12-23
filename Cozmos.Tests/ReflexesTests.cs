using Cozmos.Library;

namespace Cozmos.Tests
{
    [TestClass]
    public class ReflexesTests
    {
        private readonly PretendDriving _cozmo = new PretendDriving();

        [TestMethod]
        public void CannotDriveBeforeTheFirstReading()
        {
            Assert.IsFalse(_cozmo.Reflexes.Drive(50, 50));
            Assert.AreEqual((0f, 0f), _cozmo.Wheels);
        }

        [TestMethod]
        public void DrivesWhenClear()
        {
            _cozmo.GetReady();
            Assert.IsTrue(_cozmo.Reflexes.Drive(50, 30));
            Assert.AreEqual((50f, 30f), _cozmo.Wheels);
        }

        [TestMethod]
        [DataRow(PretendDriving.Edge, Hazard.Edge)]
        [DataRow(PretendDriving.PickedUp, Hazard.PickedUp)]
        [DataRow(PretendDriving.Falling, Hazard.Falling)]
        public void DangerStopsHimOnTheFirstReading(uint status, Hazard hazard)
        {
            _cozmo.GetReady();
            _cozmo.Reflexes.Drive(50, 50);
            _cozmo.Sense(status);

            Assert.AreEqual((0f, 0f), _cozmo.Wheels);
            CollectionAssert.AreEqual(new List<Hazard> { hazard }, _cozmo.Reflexes.GetHazards());
            Assert.IsFalse(_cozmo.Reflexes.Drive(50, 50));
        }

        [TestMethod]
        public void MustStopBeforeDrivingAgain()
        {
            _cozmo.GetReady();
            _cozmo.Reflexes.Drive(50, 50);
            _cozmo.Sense(PretendDriving.PickedUp);
            _cozmo.Wait(400);
            _cozmo.Sense(0);

            Assert.IsEmpty(_cozmo.Reflexes.GetHazards());
            Assert.IsFalse(_cozmo.Reflexes.Drive(50, 50));
            _cozmo.Reflexes.Stop();
            Assert.IsTrue(_cozmo.Reflexes.Drive(50, 50));
        }

        [TestMethod]
        public void OnlyBacksStraightAwayFromAnEdge()
        {
            _cozmo.GetReady();
            _cozmo.Sense(PretendDriving.Edge);
            _cozmo.Reflexes.Stop();

            Assert.IsFalse(_cozmo.Reflexes.Drive(20, 20));
            Assert.IsFalse(_cozmo.Reflexes.Drive(-20, 20));
            Assert.IsFalse(_cozmo.Reflexes.Drive(-20, 0));
            Assert.IsTrue(_cozmo.Reflexes.Drive(-20, -20));

            _cozmo.Sense(PretendDriving.Edge);  // still at the edge, so keep going
            Assert.AreEqual((-20f, -20f), _cozmo.Wheels);

            _cozmo.Sense(PretendDriving.Edge | PretendDriving.PickedUp);
            _cozmo.Reflexes.Stop();
            Assert.IsFalse(_cozmo.Reflexes.Drive(-20, -20));
        }

        [TestMethod]
        public void FlickeringSensorIsStillADanger()
        {
            _cozmo.GetReady();
            _cozmo.Sense(PretendDriving.Edge);
            _cozmo.Wait(100);
            _cozmo.Sense(0);
            Assert.HasCount(1, _cozmo.Reflexes.GetHazards());
        }

        [TestMethod]
        public void StopsWhenDriveCommandsStop()
        {
            _cozmo.GetReady();
            _cozmo.Reflexes.Drive(50, 50);
            _cozmo.Wait(300);
            _cozmo.Reflexes.CheckTimeouts();
            Assert.AreEqual((50f, 50f), _cozmo.Wheels);

            _cozmo.Sense(0);
            _cozmo.Wait(200);
            _cozmo.Reflexes.CheckTimeouts();
            Assert.AreEqual((0f, 0f), _cozmo.Wheels);
        }

        [TestMethod]
        public void LostContactStopsHimAndKeepsKnownDangers()
        {
            _cozmo.GetReady();
            _cozmo.Sense(PretendDriving.Edge);
            _cozmo.Reflexes.Stop();
            _cozmo.Reflexes.Drive(-20, -20);
            _cozmo.Wait(600);
            _cozmo.Reflexes.CheckTimeouts();

            Assert.AreEqual((0f, 0f), _cozmo.Wheels);
            CollectionAssert.AreEqual(
                new List<Hazard> { Hazard.Edge, Hazard.ContactLost }, _cozmo.Reflexes.GetHazards());
        }

        [TestMethod]
        public void SpeedLimitKeepsTheShapeOfTheTurn()
        {
            _cozmo.GetReady();
            const float Max = Reflexes.MaxForwardSpeed;
            _cozmo.Reflexes.Drive(Max * 2, Max);
            Assert.AreEqual((Max, Max / 2), _cozmo.Wheels);
            _cozmo.Reflexes.Drive(-80, -80);
            Assert.AreEqual((-40f, -40f), _cozmo.Wheels);
            _cozmo.Reflexes.Drive(-80, 40);  // a curve backward
            Assert.AreEqual((-40f, 20f), _cozmo.Wheels);
            _cozmo.Reflexes.Drive(-60, 60);  // he stays where he is
            Assert.AreEqual((-60f, 60f), _cozmo.Wheels);
        }
    }
}
