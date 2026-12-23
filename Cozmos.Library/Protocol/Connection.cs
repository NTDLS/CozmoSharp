using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace Cozmos.Library.Protocol
{
    /// <summary>
    /// The UDP connection to Cozmo.
    ///
    /// UDP can lose or reorder datagrams, so both sides number their packets. The receiver
    /// acknowledges the last number it has, and the sender resends whatever is not acknowledged.
    /// </summary>
    public class Connection : IDisposable
    {
        /// <summary>The most packets that may be waiting for an acknowledgement at once.</summary>
        private const int WindowSize = 62;

        private static readonly TimeSpan ConnectTimeout = TimeSpan.FromSeconds(5);
        private static readonly TimeSpan CloseTimeout = TimeSpan.FromSeconds(1);
        private static readonly TimeSpan ResendDelay = TimeSpan.FromMilliseconds(100);
        private static readonly TimeSpan PingInterval = TimeSpan.FromMilliseconds(500);

        private readonly UdpClient _udp = new UdpClient();
        private readonly Thread _receiveThread;
        private readonly Thread _sendThread;
        private readonly ManualResetEventSlim _connected = new ManualResetEventSlim();
        private readonly AutoResetEvent _somethingToSend = new AutoResetEvent(false);
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private volatile bool _stopping;

        // Both threads use everything below, so only touch it inside lock (_lock).
        private readonly object _lock = new object();
        private readonly Queue<Packet> _waitingToSend = new Queue<Packet>();
        private readonly List<NumberedPacket> _notAcknowledged = new List<NumberedPacket>();
        private readonly Dictionary<int, Packet> _receivedEarly = new Dictionary<int, Packet>();
        private int _nextSendSequence;
        private int _nextReceiveSequence;
        private int _lastReceived = SequenceNumber.None;
        private bool _acknowledgementDue;
        private bool _closing;
        private TimeSpan _resendTimer;
        private TimeSpan _lastContact;

        // Only the send thread uses these.
        private TimeSpan _lastPing;
        private uint _pingCount;

        public Connection(IPEndPoint robotAddress)
        {
            _udp.Connect(robotAddress);
            _receiveThread = new Thread(ReceiveLoop) { IsBackground = true, Name = "Cozmo receive" };
            _sendThread = new Thread(SendLoop) { IsBackground = true, Name = "Cozmo send" };
        }

        /// <summary>
        /// Raised for every packet from Cozmo. It runs on the receive thread, so handlers must
        /// be quick and must not call Close.
        /// </summary>
        public event Action<Packet>? PacketReceived;

        /// <summary>The address Windows chose for this PC, which shows which network is in use.</summary>
        public IPAddress LocalAddress
        {
            get { return ((IPEndPoint)_udp.Client.LocalEndPoint!).Address; }
        }

        public TimeSpan TimeSinceLastContact
        {
            get
            {
                lock (_lock)
                {
                    return _clock.Elapsed - _lastContact;
                }
            }
        }

        /// <summary>Starts the connection and waits for Cozmo to accept it.</summary>
        public void Open()
        {
            _receiveThread.Start();
            SendFrame(new Frame { Type = FrameType.Reset, FirstSequence = 0, LastSequence = 0 });

            if (!_connected.Wait(ConnectTimeout))
            {
                throw new CozmoException("Cozmo did not answer. Is another program or the phone app using him?");
            }
            _sendThread.Start();
        }

        /// <summary>Queues a packet. It is sent, and resent if needed, in the background.</summary>
        public void Send(Packet packet)
        {
            lock (_lock)
            {
                if (!_closing)
                {
                    _waitingToSend.Enqueue(packet);
                }
            }
            _somethingToSend.Set();
        }

        public void Close()
        {
            lock (_lock)
            {
                if (_closing)
                {
                    return;
                }
                _closing = true;
            }

            if (_sendThread.IsAlive)
            {
                WaitUntilEverythingIsAcknowledged();
            }
            _stopping = true;
            if (_sendThread.IsAlive)
            {
                _sendThread.Join();
                SendDisconnect();
            }
            if (_receiveThread.IsAlive)
            {
                _receiveThread.Join();
            }
            _udp.Dispose();
        }

        public void Dispose()
        {
            Close();
            GC.SuppressFinalize(this);
        }

        // ---------------------------------------------------------------- Sending

        private void SendLoop()
        {
            while (!_stopping)
            {
                SendWaitingPackets();
                ResendLostPackets();
                SendPingIfDue();
                _somethingToSend.WaitOne(10);
            }
        }

        private void SendWaitingPackets()
        {
            List<NumberedPacket> packets = new List<NumberedPacket>();
            lock (_lock)
            {
                while (_waitingToSend.Count > 0 && _notAcknowledged.Count < WindowSize)
                {
                    if (_notAcknowledged.Count == 0)
                    {
                        _resendTimer = _clock.Elapsed;
                    }
                    NumberedPacket numbered = new NumberedPacket(_nextSendSequence, _waitingToSend.Dequeue());
                    _nextSendSequence = SequenceNumber.Next(_nextSendSequence);
                    _notAcknowledged.Add(numbered);
                    packets.Add(numbered);
                }
            }
            SendInFrames(packets);
        }

        private void ResendLostPackets()
        {
            List<NumberedPacket> packets;
            lock (_lock)
            {
                if (_notAcknowledged.Count == 0 || _clock.Elapsed - _resendTimer < ResendDelay)
                {
                    return;
                }
                _resendTimer = _clock.Elapsed;
                packets = new List<NumberedPacket>(_notAcknowledged);
            }
            SendInFrames(packets);
        }

        /// <summary>Puts as many packets as will fit into each frame.</summary>
        private void SendInFrames(List<NumberedPacket> packets)
        {
            Frame frame = new Frame { Type = FrameType.FromPc };
            int size = Frame.HeaderSize;

            foreach (NumberedPacket numbered in packets)
            {
                if (frame.Packets.Count > 0 && size + numbered.Packet.SizeInFrame > Frame.MaxSize)
                {
                    SendFrame(frame);
                    frame = new Frame { Type = FrameType.FromPc };
                    size = Frame.HeaderSize;
                }
                if (frame.Packets.Count == 0)
                {
                    frame.FirstSequence = numbered.Sequence;
                }
                frame.LastSequence = numbered.Sequence;
                frame.Packets.Add(numbered.Packet);
                size += numbered.Packet.SizeInFrame;
            }

            if (frame.Packets.Count > 0)
            {
                SendFrame(frame);
            }
        }

        /// <summary>Pings keep the connection alive and also carry our acknowledgements.</summary>
        private void SendPingIfDue()
        {
            lock (_lock)
            {
                if (!_acknowledgementDue && _clock.Elapsed - _lastPing < PingInterval)
                {
                    return;
                }
                _acknowledgementDue = false;
            }
            _lastPing = _clock.Elapsed;

            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);
            writer.Write(_clock.Elapsed.TotalSeconds);
            writer.Write(_pingCount++);
            writer.Write(0u);

            Frame frame = new Frame { Type = FrameType.Ping };
            frame.Packets.Add(new Packet(PacketType.Ping, 0, stream.ToArray()));
            SendFrame(frame);
        }

        private void SendFrame(Frame frame)
        {
            lock (_lock)
            {
                frame.Acknowledged = _lastReceived;
            }
            try
            {
                _udp.Send(frame.ToBytes());
            }
            catch (SocketException)
            {
                // The Wi-Fi is down for now. Numbered packets are resent, so nothing is lost.
            }
        }

        private void WaitUntilEverythingIsAcknowledged()
        {
            TimeSpan giveUpAt = _clock.Elapsed + CloseTimeout;
            while (_clock.Elapsed < giveUpAt)
            {
                lock (_lock)
                {
                    if (_waitingToSend.Count == 0 && _notAcknowledged.Count == 0)
                    {
                        return;
                    }
                }
                Thread.Sleep(10);
            }
        }

        /// <summary>
        /// Must be the very last thing we send. PyCozmo's authors found that packets after a
        /// disconnect can make Cozmo reboot or go back to his factory firmware.
        /// </summary>
        private void SendDisconnect()
        {
            Packet packet = new Packet(PacketType.Disconnect, 0, Array.Empty<byte>());
            SendInFrames(new List<NumberedPacket> { new NumberedPacket(_nextSendSequence, packet) });
        }

        // ---------------------------------------------------------------- Receiving

        private void ReceiveLoop()
        {
            while (!_stopping)
            {
                byte[]? bytes = ReceiveBytes();
                Frame? frame = bytes == null ? null : Frame.FromBytes(bytes);
                if (frame != null)
                {
                    HandleFrame(frame);
                }
            }
        }

        private byte[]? ReceiveBytes()
        {
            try
            {
                // Poll first, so this thread regularly gets a chance to notice _stopping.
                if (!_udp.Client.Poll(TimeSpan.FromMilliseconds(100), SelectMode.SelectRead))
                {
                    return null;
                }
                IPEndPoint? sender = null;
                return _udp.Receive(ref sender);
            }
            catch (SocketException)
            {
                // Windows reports some lost datagrams this way. The connection may still recover.
                Thread.Sleep(10);
                return null;
            }
        }

        private void HandleFrame(Frame frame)
        {
            List<Packet> readyPackets = new List<Packet>();
            lock (_lock)
            {
                _lastContact = _clock.Elapsed;
                RemoveAcknowledged(frame.Acknowledged);

                int sequence = frame.FirstSequence;
                foreach (Packet packet in frame.Packets)
                {
                    if (packet.IsNumbered)
                    {
                        KeepIfNew(sequence, packet);
                        sequence = SequenceNumber.Next(sequence);
                    }
                    else
                    {
                        readyPackets.Add(packet);
                    }
                }
                TakePacketsInOrder(readyPackets);
            }

            // Outside the lock, so handlers are free to call Send.
            foreach (Packet packet in readyPackets)
            {
                if (packet.Type == PacketType.Connect)
                {
                    _connected.Set();
                }
                PacketReceived?.Invoke(packet);
            }
        }

        /// <summary>Cozmo acknowledges the last packet he has, which covers all earlier ones too.</summary>
        private void RemoveAcknowledged(int sequence)
        {
            int index = _notAcknowledged.FindIndex(numbered => numbered.Sequence == sequence);
            if (index >= 0)
            {
                _notAcknowledged.RemoveRange(0, index + 1);
                _resendTimer = _clock.Elapsed;
            }
        }

        private void KeepIfNew(int sequence, Packet packet)
        {
            // Acknowledge duplicates again as well: Cozmo resends when our acknowledgement was lost.
            _acknowledgementDue = true;

            if (SequenceNumber.Distance(_nextReceiveSequence, sequence) < WindowSize)
            {
                _receivedEarly[sequence] = packet;
            }
        }

        private void TakePacketsInOrder(List<Packet> readyPackets)
        {
            while (_receivedEarly.Remove(_nextReceiveSequence, out Packet? packet))
            {
                readyPackets.Add(packet);
                _lastReceived = _nextReceiveSequence;
                _nextReceiveSequence = SequenceNumber.Next(_nextReceiveSequence);
            }
        }

        private class NumberedPacket
        {
            public NumberedPacket(int sequence, Packet packet)
            {
                Sequence = sequence;
                Packet = packet;
            }

            public int Sequence { get; }
            public Packet Packet { get; }
        }
    }
}
