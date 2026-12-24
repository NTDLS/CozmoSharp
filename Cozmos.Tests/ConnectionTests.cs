using Cozmos.Library;
using Cozmos.Library.Protocol;
using System.Net;

namespace Cozmos.Tests
{
    [TestClass]
    public class ConnectionTests
    {
        [TestMethod]
        public void EveryCommandArrivesInOrderOnBadWifi()
        {
            using FakeRobot robot = new FakeRobot();
            using Connection connection = new Connection(robot.Address);
            connection.Open();
            robot.LossRate = 0.3;

            // More than fits in one window, and too big for one frame.
            for (int i = 0; i < 200; i++)
            {
                connection.Send(new Packet(PacketType.Command, (byte)i, new byte[100]));
            }

            WaitFor(() => robot.Received.Count >= 200);
            List<byte> expected = Enumerable.Range(0, 200).Select(i => (byte)i).ToList();
            CollectionAssert.AreEqual(expected, robot.Received.Select(packet => packet.Id).ToList());
        }

        [TestMethod]
        public void SortsAndAcknowledgesWhatCozmoSends()
        {
            using FakeRobot robot = new FakeRobot();
            using Connection connection = new Connection(robot.Address);
            List<byte> received = new List<byte>();
            connection.PacketReceived += packet =>
            {
                lock (received)
                {
                    received.Add(packet.Id);
                }
            };
            connection.Open();  // Cozmo's reply is his packet 0

            robot.SendCommand(2, 102);
            robot.SendCommand(2, 102);
            robot.SendCommand(3, 103);
            Thread.Sleep(100);
            Assert.AreEqual(0, robot.AcknowledgedByPc, "Packet 1 is missing, so 2 and 3 must wait.");

            robot.SendCommand(1, 101);
            robot.SendCommand(1, 101);
            WaitFor(() => robot.AcknowledgedByPc == 3);
            lock (received)
            {
                CollectionAssert.AreEqual(new List<byte> { 0, 101, 102, 103 }, received);
            }
        }

        [TestMethod]
        public void DisconnectIsTheLastThingSent()
        {
            using FakeRobot robot = new FakeRobot();
            Connection connection = new Connection(robot.Address);
            connection.Open();
            connection.Send(new Packet(PacketType.Command, 1, Array.Empty<byte>()));
            connection.Close();
            connection.Send(new Packet(PacketType.Command, 2, Array.Empty<byte>()));

            WaitFor(() => robot.Received.Count == 2);
            Thread.Sleep(200);
            Assert.AreEqual(PacketType.Disconnect, robot.Received[1].Type);
            Assert.IsFalse(robot.GotAnythingAfterDisconnect);
        }

        [TestMethod]
        public void SaysSoWhenNobodyAnswers()
        {
            using Connection connection = new Connection(new IPEndPoint(IPAddress.Loopback, 5999));
            Assert.ThrowsExactly<CozmoException>(connection.Open);
        }

        [TestMethod]
        public void SequenceNumbersStartAgainAtZero()
        {
            Assert.AreEqual(0, SequenceNumber.Next(65533));
            Assert.AreEqual(3, SequenceNumber.Distance(65532, 1));
        }

        private static void WaitFor(Func<bool> condition)
        {
            Assert.IsTrue(SpinWait.SpinUntil(condition, TimeSpan.FromSeconds(10)), "Timed out.");
        }
    }
}
