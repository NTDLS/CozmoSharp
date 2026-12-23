using Cozmos.Library;
using Cozmos.Library.Protocol;

namespace Cozmos.Tests
{
    [TestClass]
    public class SensorStateTests
    {
        [TestMethod]
        public void ReadsEveryValueFromPyCozmosBytes()
        {
            byte[] bytes = Convert.FromHexString(
                "434f5a0352450109010000000700055c00f0d204000002000000010000000000c03f000020c00000803e" +
                "0000003f000000be000020410000a0c10000403fcdcc4c3f0000803f00000040002019460000003f0000803e" +
                "000000bf000090400870000061030000000000000b00ff");
            SensorState state = SensorState.FromBytes(Frame.FromBytes(bytes)!.Packets[0].Data);

            Assert.AreEqual(1.5f, state.PositionXMm);
            Assert.AreEqual(-2.5f, state.PositionYMm);
            Assert.AreEqual(28.65f, state.HeadingDegrees, 0.01f);
            Assert.AreEqual(-7.16f, state.PitchDegrees, 0.01f);
            Assert.AreEqual(10f, state.LeftWheelSpeed);
            Assert.AreEqual(-20f, state.RightWheelSpeed);
            Assert.AreEqual(42.97f, state.HeadAngleDegrees, 0.01f);
            Assert.AreEqual(92.35f, state.ArmHeightMm, 0.01f);  // 0.8 radians
            Assert.AreEqual(1f, state.AccelerationX);
            Assert.AreEqual(2f, state.AccelerationY);
            Assert.AreEqual(9800f, state.AccelerationZ);
            Assert.AreEqual(0.5f, state.GyroX);
            Assert.AreEqual(0.25f, state.GyroY);
            Assert.AreEqual(-0.5f, state.GyroZ);
            Assert.AreEqual(4.5f, state.BatteryVolts);
            Assert.AreEqual(865, state.EdgeSensor);

            Assert.IsTrue(state.IsPickedUp);
            Assert.IsTrue(state.IsOnCharger);
            Assert.IsTrue(state.IsCharging);
            Assert.IsTrue(state.IsEdgeDetected);
            Assert.IsFalse(state.IsFalling);
            Assert.IsFalse(state.AreWheelsMoving);
        }
    }
}
