using Cozmos.Library;
using Cozmos.Library.Messages;
using Cozmos.Library.Protocol;

namespace Cozmos.Tests
{
    /// <summary>The expected bytes were made by PyCozmo.</summary>
    [TestClass]
    public class CommandTests
    {
        [TestMethod]
        public void MotorCommandsMatchPyCozmo()
        {
            AssertCommand(0x32, "000048420000f0c10000000000000000", Commands.DriveWheels(50, -30));
            AssertCommand(0x37, "0000003f00004040000000410000000000", Commands.SetHeadAngle(0.5f, 3, 8));
            AssertCommand(0x36, "000070420000803f0000a0400000000000", Commands.SetArmHeight(60, 1, 5));
            AssertCommand(0x3B, "", Commands.StopAllMotors());
        }

        [TestMethod]
        public void SoundAndCameraCommandsMatchPyCozmo()
        {
            AssertCommand(0x9F, "", Commands.EnableAnimationState());
            AssertCommand(0x8F, "", Commands.PlaySilence());
            AssertCommand(0x8E, "0102", Commands.PlaySound(new byte[] { 1, 2 }));
            AssertCommand(0x64, "409c", Commands.SetVolume(40000));
            AssertCommand(0x4C, "0104", Commands.EnableCamera());
            AssertCommand(0x66, "01", Commands.EnableColorImages());
            AssertCommand(0x0B, "01", Commands.SetHeadlight(true));
            AssertCommand(0x57, "00000040210000", Commands.SetCameraLight(2, 33));
        }

        [TestMethod]
        public void LightCommandsMatchPyCozmo()
        {
            AssertCommand(0x03, "007c007c000000000000e003e0030000000000000000000000000000000000",
                Commands.SetBackLights(Color.Red, Color.Lime, Color.Black, LightEffect.Steady));
            AssertCommand(0x11, "007c007c0000000000000000000000000000000000",
                Commands.SetSideLights(true, false, LightEffect.Steady));
        }

        private static void AssertCommand(byte expectedId, string expectedHex, Packet packet)
        {
            Assert.AreEqual(PacketType.Command, packet.Type);
            Assert.AreEqual(expectedId, packet.Id);
            Assert.AreEqual(expectedHex, Convert.ToHexString(packet.Data).ToLowerInvariant());
        }
    }
}
