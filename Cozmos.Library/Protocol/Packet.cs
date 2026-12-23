namespace Cozmos.Library.Protocol
{
    /// <summary>One message to or from Cozmo, with its contents still as raw bytes.</summary>
    public class Packet
    {
        public Packet(PacketType type, byte id, byte[] data)
        {
            Type = type;
            Id = id;
            Data = data;
        }

        public PacketType Type { get; }

        /// <summary>Says which command or event this is. Other packet types do not use it.</summary>
        public byte Id { get; }

        public byte[] Data { get; }

        /// <summary>Only commands and events have an ID on the wire.</summary>
        public bool HasId
        {
            get { return Type == PacketType.Command || Type == PacketType.Event; }
        }

        /// <summary>Numbered packets are delivered in order and resent if lost.</summary>
        public bool IsNumbered
        {
            get { return Type == PacketType.Connect || Type == PacketType.Disconnect || Type == PacketType.Command; }
        }

        /// <summary>Size in bytes inside a frame, including the packet's own header.</summary>
        public int SizeInFrame
        {
            get { return 3 + (HasId ? 1 : 0) + Data.Length; }
        }
    }
}
