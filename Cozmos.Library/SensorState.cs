namespace Cozmos.Library
{
    /// <summary>One set of sensor readings. Cozmo sends about 30 of these every second.</summary>
    public class SensorState
    {
        // Each of these is one bit in the status number Cozmo sends.
        private const uint PickedUpFlag = 0x8;
        private const uint FallingFlag = 0x20;
        private const uint OnChargerFlag = 0x1000;
        private const uint ChargingFlag = 0x2000;
        private const uint EdgeFlag = 0x4000;
        private const uint WheelsMovingFlag = 0x8000;

        public float BatteryVolts { get; private set; }
        public bool IsOnCharger { get; private set; }
        public bool IsCharging { get; private set; }

        public bool IsEdgeDetected { get; private set; }

        /// <summary>Raw reading: about 860 on a table, and below about 400 at an edge.</summary>
        public int EdgeSensor { get; private set; }

        /// <summary>He senses being lifted, so this can turn off while he is held still.</summary>
        public bool IsPickedUp { get; private set; }
        public bool IsFalling { get; private set; }

        public bool AreWheelsMoving { get; private set; }

        /// <summary>Millimeters per second.</summary>
        public float LeftWheelSpeed { get; private set; }

        /// <summary>Millimeters per second.</summary>
        public float RightWheelSpeed { get; private set; }

        /// <summary>From about -25 (down) to 44.5 (up).</summary>
        public float HeadAngleDegrees { get; private set; }

        /// <summary>From about 32 (down) to 92 (up).</summary>
        public float ArmHeightMm { get; private set; }

        /// <summary>His own estimate of where he is, measured from where he connected.</summary>
        public float PositionXMm { get; private set; }
        public float PositionYMm { get; private set; }

        /// <summary>Which way he faces. Positive is to the left of where he started.</summary>
        public float HeadingDegrees { get; private set; }

        /// <summary>How far his body is tipped forward or back.</summary>
        public float PitchDegrees { get; private set; }

        /// <summary>
        /// Millimeters per second squared. The sensor is in his head, so these change when he
        /// looks up or down.
        /// </summary>
        public float AccelerationX { get; private set; }
        public float AccelerationY { get; private set; }
        public float AccelerationZ { get; private set; }

        /// <summary>About 9807 (gravity) when he is still, whichever way he is tilted.</summary>
        public float TotalAcceleration
        {
            get
            {
                return MathF.Sqrt(AccelerationX * AccelerationX
                    + AccelerationY * AccelerationY
                    + AccelerationZ * AccelerationZ);
            }
        }

        /// <summary>Radians per second.</summary>
        public float GyroX { get; private set; }
        public float GyroY { get; private set; }
        public float GyroZ { get; private set; }

        /// <summary>Reads the contents of a RobotState message. The order here is the order on the wire.</summary>
        public static SensorState FromBytes(byte[] data)
        {
            using BinaryReader reader = new BinaryReader(new MemoryStream(data));
            SensorState state = new SensorState();

            reader.ReadUInt32();  // time
            reader.ReadUInt32();  // pose frame ID
            reader.ReadUInt32();  // pose origin ID
            state.PositionXMm = reader.ReadSingle();
            state.PositionYMm = reader.ReadSingle();
            reader.ReadSingle();  // position Z
            state.HeadingDegrees = float.RadiansToDegrees(reader.ReadSingle());
            state.PitchDegrees = float.RadiansToDegrees(reader.ReadSingle());
            state.LeftWheelSpeed = reader.ReadSingle();
            state.RightWheelSpeed = reader.ReadSingle();
            state.HeadAngleDegrees = float.RadiansToDegrees(reader.ReadSingle());
            state.ArmHeightMm = GetArmHeight(reader.ReadSingle());
            state.AccelerationX = reader.ReadSingle();
            state.AccelerationY = reader.ReadSingle();
            state.AccelerationZ = reader.ReadSingle();
            state.GyroX = reader.ReadSingle();
            state.GyroY = reader.ReadSingle();
            state.GyroZ = reader.ReadSingle();
            state.BatteryVolts = reader.ReadSingle();

            uint status = reader.ReadUInt32();
            state.IsPickedUp = (status & PickedUpFlag) != 0;
            state.IsFalling = (status & FallingFlag) != 0;
            state.IsOnCharger = (status & OnChargerFlag) != 0;
            state.IsCharging = (status & ChargingFlag) != 0;
            state.IsEdgeDetected = (status & EdgeFlag) != 0;
            state.AreWheelsMoving = (status & WheelsMovingFlag) != 0;

            // There is room for four edge sensors, but Cozmo only has the first one.
            state.EdgeSensor = reader.ReadUInt16();
            return state;
        }

        /// <summary>He reports the angle of his arm in radians, where 0 is level.</summary>
        private static float GetArmHeight(float angle)
        {
            const float ArmLength = 66;
            const float JointHeight = 45;
            return JointHeight + ArmLength * MathF.Sin(angle);
        }
    }
}
