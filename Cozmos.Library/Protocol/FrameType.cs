namespace Cozmos.Library.Protocol
{
    /// <summary>The kinds of frame that travel between the PC and Cozmo.</summary>
    public enum FrameType : byte
    {
        /// <summary>PC to Cozmo: start a new connection.</summary>
        Reset = 1,

        /// <summary>PC to Cozmo: a group of packets.</summary>
        FromPc = 7,

        /// <summary>Cozmo to PC: a group of packets.</summary>
        FromRobot = 9,

        /// <summary>Keeps the connection alive.</summary>
        Ping = 11
    }
}
