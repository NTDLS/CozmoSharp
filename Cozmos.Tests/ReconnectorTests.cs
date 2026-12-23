using Cozmos.Library;

namespace Cozmos.Tests
{
    [TestClass]
    public class ReconnectorTests
    {
        private static readonly TimeSpan Fast = TimeSpan.FromMilliseconds(5);

        private TimeSpan _silence = TimeSpan.Zero;
        private volatile int _tries;
        private volatile bool _cozmoIsBack;

        [TestMethod]
        public void KeepsTryingUntilItWorksAndThenStops()
        {
            Reconnector reconnector = new Reconnector(() => _silence, Reconnect, Fast);
            reconnector.Start();
            Thread.Sleep(100);
            _silence = TimeSpan.FromSeconds(4);
            Thread.Sleep(100);
            Assert.AreEqual(0, _tries, "A short gap is not a reason to reconnect.");

            _silence = TimeSpan.FromSeconds(6);
            Assert.IsTrue(SpinWait.SpinUntil(() => _tries >= 3, 5000));
            Assert.IsTrue(reconnector.IsReconnecting);

            _cozmoIsBack = true;
            Assert.IsTrue(SpinWait.SpinUntil(() => !reconnector.IsReconnecting, 5000));
            int tries = _tries;
            Thread.Sleep(100);
            Assert.AreEqual(tries, _tries);
            reconnector.Stop();
        }

        [TestMethod]
        public void StopEndsTheTrying()
        {
            _silence = TimeSpan.MaxValue;
            Reconnector reconnector = new Reconnector(() => _silence, Reconnect, Fast);
            reconnector.Start();
            Assert.IsTrue(SpinWait.SpinUntil(() => _tries >= 1, 5000));
            reconnector.Stop();
            int tries = _tries;
            Thread.Sleep(100);
            Assert.AreEqual(tries, _tries);
        }

        [TestMethod]
        public void FindsTheNetworkOfTheRightAdapter()
        {
            string text = """
                There are 3 interfaces on the system:

                    Name                   : Wi-Fi 3
                    State                  : disconnected

                    Name                   : Wi-Fi
                    SSID                   : Home
                    Connection mode        : Auto Connect
                    Profile                : Home

                    Name                   : Wi-Fi 2
                    Physical address       : 00:11:22:33:44:55
                    Connection mode        : Profile
                    Profile                : Cozmo_123456 
                """;
            Assert.AreEqual("Cozmo_123456", CozmoWifi.FindNetworkName(text, "Wi-Fi 2"));
            Assert.AreEqual("Home", CozmoWifi.FindNetworkName(text, "Wi-Fi"));
            Assert.IsNull(CozmoWifi.FindNetworkName(text, "Wi-Fi 3"));
            Assert.IsNull(CozmoWifi.FindNetworkName(text, "Wi-Fi 4"));
        }

        private void Reconnect()
        {
            _tries++;
            if (!_cozmoIsBack)
            {
                throw new CozmoException("Not yet.");
            }
            _silence = TimeSpan.Zero;
        }
    }
}
