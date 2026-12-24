namespace Cozmos.Library.Messages
{
    /// <summary>The ID of each message we use. For all of them, see protocol_declaration.py in
    /// https://github.com/zayfod/pycozmo.</summary>
    public static class MessageId
    {
        // PC to Cozmo
        public const byte SetBackLights = 0x03;
        public const byte SetHeadlight = 0x0B;
        public const byte SetSideLights = 0x11;
        public const byte Enable = 0x25;
        public const byte DriveWheels = 0x32;
        public const byte SetArmHeight = 0x36;
        public const byte SetHeadAngle = 0x37;
        public const byte StopAllMotors = 0x3B;
        public const byte SetOrigin = 0x45;
        public const byte SyncTime = 0x4B;
        public const byte EnableCamera = 0x4C;
        public const byte SetCameraLight = 0x57;
        public const byte EnableStopOnCliff = 0x60;
        public const byte SetVolume = 0x64;
        public const byte EnableColorImages = 0x66;
        public const byte PlaySound = 0x8E;
        public const byte PlaySilence = 0x8F;
        public const byte ShowImage = 0x97;
        public const byte EnableAnimationState = 0x9F;

        // Cozmo to PC
        public const byte BodyInfo = 0xED;
        public const byte FirmwareSignature = 0xEE;
        public const byte RobotState = 0xF0;
        public const byte AnimationState = 0xF1;
        public const byte ImageChunk = 0xF2;
    }
}
