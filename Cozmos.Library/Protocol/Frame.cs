using System.Text;

namespace Cozmos.Library.Protocol
{
    /// <summary>
    /// One UDP datagram: a header followed by any number of packets.
    ///
    /// Header: "COZ", 3, "RE", 1, then the frame type (1 byte), the first and last packet
    /// numbers in this frame, and the last packet number received from the other side.
    /// </summary>
    public class Frame
    {
        public const int HeaderSize = 14;

        /// <summary>Cozmo ignores frames that are larger than this.</summary>
        public const int MaxSize = 1051;

        private static readonly byte[] Signature = Encoding.ASCII.GetBytes("COZ\x0003RE\x0001");

        public FrameType Type { get; set; }
        public int FirstSequence { get; set; } = SequenceNumber.None;
        public int LastSequence { get; set; } = SequenceNumber.None;
        public int Acknowledged { get; set; } = SequenceNumber.None;
        public List<Packet> Packets { get; } = new List<Packet>();

        public byte[] ToBytes()
        {
            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);

            writer.Write(Signature);
            writer.Write((byte)Type);
            WriteSequence(writer, FirstSequence);
            WriteSequence(writer, LastSequence);
            WriteSequence(writer, Acknowledged);

            foreach (Packet packet in Packets)
            {
                if (Type != FrameType.Ping)
                {
                    WritePacketHeader(writer, packet);
                }
                writer.Write(packet.Data);
            }

            return stream.ToArray();
        }

        /// <summary>Reads a frame, or returns null if the bytes are not a valid one.</summary>
        public static Frame? FromBytes(byte[] bytes)
        {
            if (bytes.Length < HeaderSize || !bytes.AsSpan(0, Signature.Length).SequenceEqual(Signature))
            {
                return null;
            }

            using BinaryReader reader = new BinaryReader(new MemoryStream(bytes));
            reader.ReadBytes(Signature.Length);

            Frame frame = new Frame();
            frame.Type = (FrameType)reader.ReadByte();
            frame.FirstSequence = ReadSequence(reader);
            frame.LastSequence = ReadSequence(reader);
            frame.Acknowledged = ReadSequence(reader);

            if (frame.Type == FrameType.FromRobot || frame.Type == FrameType.FromPc)
            {
                try
                {
                    while (reader.BaseStream.Position < bytes.Length)
                    {
                        frame.Packets.Add(ReadPacket(reader));
                    }
                }
                catch (EndOfStreamException)
                {
                    return null;
                }
            }

            return frame;
        }

        private static void WritePacketHeader(BinaryWriter writer, Packet packet)
        {
            writer.Write((byte)packet.Type);
            if (packet.HasId)
            {
                // The length on the wire includes the ID.
                writer.Write((ushort)(packet.Data.Length + 1));
                writer.Write(packet.Id);
            }
            else
            {
                writer.Write((ushort)packet.Data.Length);
            }
        }

        private static Packet ReadPacket(BinaryReader reader)
        {
            PacketType type = (PacketType)reader.ReadByte();
            int length = reader.ReadUInt16();
            byte id = 0;

            if (type == PacketType.Command || type == PacketType.Event)
            {
                id = reader.ReadByte();
                length--;
            }

            byte[] data = reader.ReadBytes(Math.Max(length, 0));
            if (data.Length != length)
            {
                throw new EndOfStreamException();
            }
            return new Packet(type, id, data);
        }

        // Sequence numbers are one higher on the wire, so that "none" is sent as 0.
        private static void WriteSequence(BinaryWriter writer, int sequence)
        {
            writer.Write((ushort)(sequence + 1));
        }

        private static int ReadSequence(BinaryReader reader)
        {
            return (ushort)(reader.ReadUInt16() - 1);
        }
    }
}
