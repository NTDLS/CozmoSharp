using Cozmos.Library.Protocol;
using System.Net;
using System.Net.Sockets;

namespace Cozmos.Tests
{
    /// <summary>
    /// Pretends to be Cozmo on this PC. It can lose datagrams on purpose, in both directions.
    /// </summary>
    public class FakeRobot : IDisposable
    {
        private readonly UdpClient _udp = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
        private readonly Random _random = new Random(1);
        private readonly Thread _thread;
        private readonly object _lock = new object();
        private readonly List<Packet> _received = new List<Packet>();
        private IPEndPoint? _pc;
        private int _expected;

        public FakeRobot()
        {
            _thread = new Thread(Run) { IsBackground = true };
            _thread.Start();
        }

        public IPEndPoint Address
        {
            get { return (IPEndPoint)_udp.Client.LocalEndPoint!; }
        }

        /// <summary>From 0 (perfect) to 1 (nothing gets through).</summary>
        public double LossRate { get; set; }

        /// <summary>The last packet number the PC says it has received.</summary>
        public int AcknowledgedByPc { get; private set; } = SequenceNumber.None;

        public bool GotAnythingAfterDisconnect { get; private set; }

        /// <summary>Numbered packets, in the order Cozmo would act on them.</summary>
        public List<Packet> Received
        {
            get
            {
                lock (_lock)
                {
                    return new List<Packet>(_received);
                }
            }
        }

        public void SendCommand(int sequence, byte id)
        {
            Send(sequence, new Packet(PacketType.Command, id, Array.Empty<byte>()));
        }

        public void Dispose()
        {
            _udp.Dispose();
            _thread.Join();
        }

        private void Run()
        {
            try
            {
                while (true)
                {
                    IPEndPoint? sender = null;
                    byte[] bytes = _udp.Receive(ref sender);
                    _pc = sender;
                    Handle(Frame.FromBytes(bytes)!);
                }
            }
            catch (Exception exception) when (exception is SocketException || exception is ObjectDisposedException)
            {
                // The test is over.
            }
        }

        private void Handle(Frame frame)
        {
            if (frame.Type == FrameType.Reset)
            {
                Send(0, new Packet(PacketType.Connect, 0, Array.Empty<byte>()));
                return;
            }

            lock (_lock)
            {
                if (_received.Count > 0 && _received[^1].Type == PacketType.Disconnect)
                {
                    GotAnythingAfterDisconnect = true;
                }
                if (IsLost())
                {
                    return;
                }

                AcknowledgedByPc = frame.Acknowledged;
                int sequence = frame.FirstSequence;
                foreach (Packet packet in frame.Packets)
                {
                    if (sequence == _expected)
                    {
                        _received.Add(packet);
                        _expected = SequenceNumber.Next(_expected);
                    }
                    sequence = SequenceNumber.Next(sequence);
                }
            }

            if (frame.Type == FrameType.FromPc && !IsLost())
            {
                Send(SequenceNumber.None, null);
            }
        }

        private void Send(int sequence, Packet? packet)
        {
            Frame frame = new Frame { Type = FrameType.FromRobot, FirstSequence = sequence, LastSequence = sequence };
            lock (_lock)
            {
                frame.Acknowledged = _expected == 0 ? SequenceNumber.None : _expected - 1;
            }
            if (packet != null)
            {
                frame.Packets.Add(packet);
            }
            _udp.Send(frame.ToBytes(), _pc!);
        }

        private bool IsLost()
        {
            return _random.NextDouble() < LossRate;
        }
    }
}
