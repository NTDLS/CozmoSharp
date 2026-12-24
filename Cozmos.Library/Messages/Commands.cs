using Cozmos.Library.Face;
using Cozmos.Library.Protocol;
using System.Drawing;

namespace Cozmos.Library.Messages
{
    /// <summary>Builds the commands we send to Cozmo.</summary>
    public static class Commands
    {
        /// <summary>Wakes up his body: motors, sensors and lights.</summary>
        public static Packet Enable()
        {
            return Create(MessageId.Enable, writer => { });
        }

        /// <summary>Makes where he is now the starting point for his position.</summary>
        public static Packet SetOrigin()
        {
            return Create(MessageId.SetOrigin, writer =>
            {
                writer.Write(0u);           // unknown
                writer.Write(0u);           // pose frame ID
                writer.Write(1u);           // pose origin ID
                writer.Write(0f);           // X
                writer.Write(0f);           // Y
                writer.Write(0x80000000u);  // unknown, but PyCozmo always sends this
            });
        }

        /// <summary>Resets his clock, which also starts the stream of sensor readings.</summary>
        public static Packet SyncTime()
        {
            return Create(MessageId.SyncTime, writer =>
            {
                writer.Write(0u);  // time
                writer.Write(0u);  // unknown
            });
        }

        /// <summary>Lets him stop himself at an edge, without waiting for the PC.</summary>
        public static Packet EnableStopOnCliff(bool enable)
        {
            return Create(MessageId.EnableStopOnCliff, writer => writer.Write(enable));
        }

        /// <summary>Wheel speeds in millimeters per second. Negative is backward.</summary>
        public static Packet DriveWheels(float left, float right)
        {
            return Create(MessageId.DriveWheels, writer =>
            {
                writer.Write(left);
                writer.Write(right);
                writer.Write(0f);  // left acceleration: 0 lets him choose
                writer.Write(0f);  // right acceleration
            });
        }

        /// <param name="angle">Radians. 0 is level.</param>
        /// <param name="speed">Radians per second.</param>
        /// <param name="acceleration">Radians per second squared.</param>
        public static Packet SetHeadAngle(float angle, float speed, float acceleration)
        {
            return CreateMoveTo(MessageId.SetHeadAngle, angle, speed, acceleration);
        }

        /// <param name="heightMm">Millimeters.</param>
        /// <param name="speed">Radians per second, because the arm swings on a pivot.</param>
        /// <param name="acceleration">Radians per second squared.</param>
        public static Packet SetArmHeight(float heightMm, float speed, float acceleration)
        {
            return CreateMoveTo(MessageId.SetArmHeight, heightMm, speed, acceleration);
        }

        /// <summary>Stops the wheels, head and arm.</summary>
        public static Packet StopAllMotors()
        {
            return Create(MessageId.StopAllMotors, writer => { });
        }

        /// <summary>Turns on his face and sound.</summary>
        public static Packet EnableAnimationState()
        {
            return Create(MessageId.EnableAnimationState, writer => { });
        }

        /// <summary>Shows a picture on his face.</summary>
        public static Packet ShowImage(ScreenImage image)
        {
            byte[] encoded = ScreenEncoder.Encode(image);
            return Create(MessageId.ShowImage, writer =>
            {
                writer.Write((ushort)encoded.Length);
                writer.Write(encoded);
            });
        }

        /// <summary>Plays 1/30 of a second of sound. See CozmoSound for the format.</summary>
        public static Packet PlaySound(byte[] samples)
        {
            return Create(MessageId.PlaySound, writer => writer.Write(samples));
        }

        public static Packet PlaySilence()
        {
            return Create(MessageId.PlaySilence, writer => { });
        }

        /// <param name="volume">From 0 to 65535.</param>
        public static Packet SetVolume(ushort volume)
        {
            return Create(MessageId.SetVolume, writer => writer.Write(volume));
        }

        /// <summary>Sets the three lights along the middle of his back.</summary>
        public static Packet SetBackLights(Color front, Color middle, Color back, LightEffect effect)
        {
            return Create(MessageId.SetBackLights, writer =>
            {
                WriteLight(writer, front, effect);
                WriteLight(writer, middle, effect);
                WriteLight(writer, back, effect);
                writer.Write((byte)0);  // unknown
            });
        }

        /// <summary>Sets the small lights on the left and right. They can only be red.</summary>
        public static Packet SetSideLights(bool left, bool right, LightEffect effect)
        {
            return Create(MessageId.SetSideLights, writer =>
            {
                WriteLight(writer, left ? Color.Red : Color.Black, effect);
                WriteLight(writer, right ? Color.Red : Color.Black, effect);
                writer.Write((byte)0);  // unknown
            });
        }

        private static void WriteLight(BinaryWriter writer, Color color, LightEffect effect)
        {
            // Times are in frames, 30 to a second.
            byte holdFrames = 0;
            byte fadeFrames = 0;
            Color otherColor = Color.Black;
            switch (effect)
            {
                case LightEffect.Steady:
                    otherColor = color;
                    break;
                case LightEffect.Blink:
                    holdFrames = 12;
                    break;
                case LightEffect.Pulse:
                    holdFrames = 3;
                    fadeFrames = 25;
                    break;
            }

            writer.Write(EncodeColor(color));
            writer.Write(EncodeColor(otherColor));
            writer.Write(holdFrames);  // time in the first color
            writer.Write(holdFrames);  // time in the other color
            writer.Write(fadeFrames);  // fade to the first color
            writer.Write(fadeFrames);  // fade to the other color
            writer.Write((short)0);    // offset
        }

        /// <summary>His lights have 5 bits each for red, green and blue.</summary>
        private static ushort EncodeColor(Color color)
        {
            int red = color.R * 31 / 255;
            int green = color.G * 31 / 255;
            int blue = color.B * 31 / 255;
            return (ushort)((red << 10) | (green << 5) | blue);
        }

        /// <summary>Starts a stream of 320 x 240 pictures.</summary>
        public static Packet EnableCamera()
        {
            return Create(MessageId.EnableCamera, writer =>
            {
                writer.Write((byte)1);  // 1 = keep sending pictures
                writer.Write((byte)4);  // 4 = 320 x 240
            });
        }

        public static Packet EnableColorImages()
        {
            return Create(MessageId.EnableColorImages, writer => writer.Write(true));
        }

        /// <summary>See AutoBrightness for what these do.</summary>
        public static Packet SetCameraLight(float gain, int exposureMs)
        {
            return Create(MessageId.SetCameraLight, writer =>
            {
                writer.Write(gain);
                writer.Write((ushort)exposureMs);
                writer.Write(false);  // his own automatic exposure, which did nothing when we tried it
            });
        }

        /// <summary>The infrared light next to his camera.</summary>
        public static Packet SetHeadlight(bool isOn)
        {
            return Create(MessageId.SetHeadlight, writer => writer.Write(isOn));
        }

        /// <summary>The head and arm commands have the same layout.</summary>
        private static Packet CreateMoveTo(byte id, float target, float speed, float acceleration)
        {
            return Create(id, writer =>
            {
                writer.Write(target);
                writer.Write(speed);
                writer.Write(acceleration);
                writer.Write(0f);       // duration: 0 means use the speed instead
                writer.Write((byte)0);  // action ID, which we do not use
            });
        }

        private static Packet Create(byte id, Action<BinaryWriter> writeContents)
        {
            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);
            writeContents(writer);
            return new Packet(PacketType.Command, id, stream.ToArray());
        }
    }
}
