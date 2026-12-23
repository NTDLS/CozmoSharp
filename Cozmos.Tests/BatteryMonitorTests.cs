using Cozmos.Library;

namespace Cozmos.Tests
{
    [TestClass]
    public class BatteryMonitorTests
    {
        private readonly BatteryMonitor _battery;
        private TimeSpan _now = TimeSpan.FromSeconds(50);

        public BatteryMonitorTests()
        {
            _battery = new BatteryMonitor(() => _now);
        }

        [TestMethod]
        public void WarnsWhenTheBatteryStaysLow()
        {
            Read(3.9f, 20);
            Assert.IsFalse(_battery.IsLow);
            Read(3.45f, 9);
            Assert.IsFalse(_battery.IsLow);
            Read(3.45f, 2);
            Assert.IsTrue(_battery.IsLow);
        }

        [TestMethod]
        public void IgnoresShortDips()
        {
            for (int i = 0; i < 10; i++)
            {
                Read(3.3f, 5);
                Read(3.6f, 1);
            }
            Assert.IsFalse(_battery.IsLow);
        }

        [TestMethod]
        public void DoesNotFlicker()
        {
            Read(3.4f, 11);
            Read(3.55f, 20);
            Assert.IsTrue(_battery.IsLow);
            Read(3.7f, 1);
            Assert.IsFalse(_battery.IsLow);
        }

        [TestMethod]
        public void ChargingEndsTheWarning()
        {
            Read(3.4f, 11);
            Read(3.4f, 1, isCharging: true);
            Assert.IsFalse(_battery.IsLow);
            Read(3.4f, 30, isCharging: true);
            Assert.IsFalse(_battery.IsLow);
        }

        private void Read(float volts, int seconds, bool isCharging = false)
        {
            for (int i = 0; i < seconds * 10; i++)
            {
                _now += TimeSpan.FromMilliseconds(100);
                _battery.HandleReading(volts, isCharging);
            }
        }
    }
}
