using Cozmos.Library.Messages;
using Cozmos.Library.Protocol;

namespace Cozmos.Tests
{
    /// <summary>The expected bytes were made by PyCozmo, which is known to work with Cozmo.</summary>
    [TestClass]
    public class FrameTests
    {
        [TestMethod]
        public void ResetMatchesPyCozmo()
        {
            Frame frame = new Frame { Type = FrameType.Reset, FirstSequence = 0, LastSequence = 0 };
            AssertBytes("434f5a0352450101010001000000", frame);
        }

        [TestMethod]
        public void PingMatchesPyCozmo()
        {
            byte[] data = Convert.FromHexString("000000000000f83f0700000000000000");
            Frame frame = new Frame { Type = FrameType.Ping, Acknowledged = 5 };
            frame.Packets.Add(new Packet(PacketType.Ping, 0, data));
            AssertBytes("434f5a035245010b000000000600000000000000f83f0700000000000000", frame);
        }

        [TestMethod]
        public void DisconnectMatchesPyCozmo()
        {
            Packet packet = new Packet(PacketType.Disconnect, 0, Array.Empty<byte>());
            AssertBytes("434f5a0352450107040004000a00030000", FromPc(3, 3, 9, packet));
        }

        [TestMethod]
        public void StartupCommandsMatchPyCozmo()
        {
            AssertBytes("434f5a03524501070100020005000401002504010025",
                FromPc(0, 1, 4, Commands.Enable(), Commands.Enable()));
            AssertBytes("434f5a0352450107030004000500041900450000000000000000010000000000000000000000000000800409004b0000000000000000",
                FromPc(2, 3, 4, Commands.SetOrigin(), Commands.SyncTime()));
            AssertBytes("434f5a035245010705000500feff0402006001",
                FromPc(4, 4, 0xFFFD, Commands.EnableStopOnCliff(true)));
        }

        [TestMethod]
        public void ReadsPacketsFromCozmo()
        {
            byte[] bytes = Convert.FromHexString(
                "434f5a0352450109010002000100020000040d00ed0258a1450500000002000000");
            Frame frame = Frame.FromBytes(bytes)!;

            Assert.AreEqual(FrameType.FromRobot, frame.Type);
            Assert.AreEqual(0, frame.FirstSequence);
            Assert.AreEqual(1, frame.LastSequence);
            Assert.AreEqual(0, frame.Acknowledged);
            Assert.HasCount(2, frame.Packets);
            Assert.AreEqual(PacketType.Connect, frame.Packets[0].Type);
            Assert.AreEqual(MessageId.BodyInfo, frame.Packets[1].Id);
            Assert.AreEqual(0x45A15802u, BitConverter.ToUInt32(frame.Packets[1].Data));
            CollectionAssert.AreEqual(bytes, frame.ToBytes());
        }

        [TestMethod]
        public void RejectsDamagedFrames()
        {
            byte[] good = Convert.FromHexString("434f5a035245010705000500feff0402006001");
            Assert.IsNull(Frame.FromBytes(Array.Empty<byte>()));
            Assert.IsNull(Frame.FromBytes(new byte[40]));
            Assert.IsNull(Frame.FromBytes(good[..^1]));
            Assert.IsNull(Frame.FromBytes(good[..16]));
        }

        private static Frame FromPc(int first, int last, int acknowledged, params Packet[] packets)
        {
            Frame frame = new Frame
            {
                Type = FrameType.FromPc,
                FirstSequence = first,
                LastSequence = last,
                Acknowledged = acknowledged
            };
            frame.Packets.AddRange(packets);
            return frame;
        }

        private static void AssertBytes(string expectedHex, Frame frame)
        {
            Assert.AreEqual(expectedHex, Convert.ToHexString(frame.ToBytes()).ToLowerInvariant());
        }
    }
}
