using System.Diagnostics;
using Cozmos.Library.Face;
using Cozmos.Library.Messages;
using Cozmos.Library.Protocol;

namespace Cozmos.Library
{
    /// <summary>
    /// Sends Cozmo a steady 30 frames a second. Each frame is one piece of sound, or silence,
    /// and a picture for his face if it has changed.
    ///
    /// Cozmo's clock sets the pace: he reports what he has played, and we stay a few frames
    /// ahead of that. If we sent too much, his memory would fill up and he would lose sound.
    /// </summary>
    public class FramePlayer
    {
        public const int FramesPerSecond = 30;

        /// <summary>
        /// How far we stay ahead, so that a short delay on the PC or the Wi-Fi does not make a
        /// gap in his voice.
        /// </summary>
        private const int FramesInReserve = 4;

        /// <summary>The most bytes that may wait in his memory. It holds a little more.</summary>
        private const int BufferSize = 8000;

        /// <summary>
        /// He keeps showing the last picture, but only for 30 seconds. Repeating it every second
        /// also covers for one that got lost.
        /// </summary>
        private const int FramesBetweenRepeats = 30;

        /// <summary>He normally makes progress every 33 milliseconds.</summary>
        private static readonly TimeSpan StuckTime = TimeSpan.FromSeconds(1);

        private readonly Action<Packet> _send;
        private readonly Eyes _eyes = new Eyes(new Random());
        private readonly Thread _thread;
        private readonly Stopwatch _clock = Stopwatch.StartNew();
        private volatile bool _stopping;

        // The app adds sound and pictures from other threads, and progress reports come from
        // the receive thread, so only use everything below inside lock (_lock).
        private readonly object _lock = new object();
        private readonly Queue<byte[]> _sound = new Queue<byte[]>();
        private Queue<ScreenImage> _pictures = new Queue<ScreenImage>();
        private int _framesSent;
        private int _framesPlayed;
        private int _bytesSent;
        private int _bytesPlayed;
        private TimeSpan _lastProgress;

        public FramePlayer(Action<Packet> send)
        {
            _send = send;
            _thread = new Thread(Run) { IsBackground = true, Name = "Cozmo frames" };
        }

        /// <summary>What his eyes show.</summary>
        public Emotion Emotion
        {
            get { return _eyes.Emotion; }
            set { _eyes.Emotion = value; }
        }

        public void Start()
        {
            _thread.Start();
        }

        public void Stop()
        {
            _stopping = true;
            if (_thread.IsAlive)
            {
                _thread.Join();
            }
        }

        /// <summary>
        /// Shows one picture per frame instead of his eyes, and does not wait. These replace any
        /// pictures that are still being shown. His eyes come back at the end.
        /// </summary>
        public void Show(List<ScreenImage> pictures)
        {
            lock (_lock)
            {
                _pictures = new Queue<ScreenImage>(pictures);
            }
        }

        /// <summary>Plays sound, and waits until the last of it has been sent.</summary>
        public void Play(List<byte[]> soundFrames)
        {
            lock (_lock)
            {
                foreach (byte[] frame in soundFrames)
                {
                    _sound.Enqueue(frame);
                }
                while (_sound.Count > 0 && !_stopping)
                {
                    Monitor.Wait(_lock, 100);
                }
            }
        }

        /// <summary>
        /// Call this with every progress report from Cozmo. He counts what he has played since
        /// he was turned on for this connection.
        /// </summary>
        public void HandleProgress(int framesPlayed, int bytesPlayed)
        {
            lock (_lock)
            {
                if (bytesPlayed != _bytesPlayed)
                {
                    _lastProgress = _clock.Elapsed;
                }
                _framesPlayed = framesPlayed;
                _bytesPlayed = bytesPlayed;
                Monitor.PulseAll(_lock);
            }
        }

        private void Run()
        {
            byte[] shownPicture = Array.Empty<byte>();
            int framesUntilRepeat = 0;
            while (!_stopping)
            {
                WaitUntilFrameIsDue();
                List<Packet> frame = new List<Packet> { GetNextSound() };

                Packet picture = Commands.ShowImage(GetNextPicture());
                framesUntilRepeat--;
                if (framesUntilRepeat <= 0 || !picture.Data.SequenceEqual(shownPicture))
                {
                    frame.Add(picture);
                    shownPicture = picture.Data;
                    framesUntilRepeat = FramesBetweenRepeats;
                }

                WaitForRoom(frame.Sum(GetSizeInMemory));
                frame.ForEach(_send);
            }
        }

        private void WaitUntilFrameIsDue()
        {
            lock (_lock)
            {
                while (!_stopping && _framesSent - _framesPlayed >= FramesInReserve)
                {
                    WaitForProgress();
                }
            }
        }

        /// <summary>Waits until he has room for this many bytes, and then counts them as sent.</summary>
        private void WaitForRoom(int bytes)
        {
            lock (_lock)
            {
                while (!_stopping && _bytesSent - _bytesPlayed + bytes > BufferSize)
                {
                    WaitForProgress();
                }
                _framesSent++;
                _bytesSent += bytes;
            }
        }

        private void WaitForProgress()
        {
            Monitor.Wait(_lock, 50);

            // If he has played everything he got, but the counts do not match, then something
            // was lost. Count from here on, instead of waiting forever.
            if (_clock.Elapsed - _lastProgress > StuckTime)
            {
                _framesSent = _framesPlayed;
                _bytesSent = _bytesPlayed;
                _lastProgress = _clock.Elapsed;
            }
        }

        /// <summary>Cozmo keeps the message number and a 2-byte length with the data.</summary>
        private static int GetSizeInMemory(Packet packet)
        {
            return packet.Data.Length + 3;
        }

        private Packet GetNextSound()
        {
            lock (_lock)
            {
                bool hasSound = _sound.TryDequeue(out byte[]? sound);
                Monitor.PulseAll(_lock);  // Play may be waiting for the last piece
                return hasSound ? Commands.PlaySound(sound!) : Commands.PlaySilence();
            }
        }

        private ScreenImage GetNextPicture()
        {
            lock (_lock)
            {
                if (_pictures.TryDequeue(out ScreenImage? picture))
                {
                    return picture;
                }
            }
            return _eyes.DrawNextFrame();
        }
    }
}
