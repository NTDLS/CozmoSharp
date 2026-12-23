namespace Cozmos.Library.Protocol
{
    /// <summary>The kinds of packet that can be inside a frame.</summary>
    public enum PacketType : byte
    {
        Connect = 2,
        Disconnect = 3,

        /// <summary>Must arrive, and in order. It is resent until acknowledged.</summary>
        Command = 4,

        /// <summary>Sent often and never resent, such as sensor readings.</summary>
        Event = 5,

        Keyframe = 10,
        Ping = 11
    }
}
