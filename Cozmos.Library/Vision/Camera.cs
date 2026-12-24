using Cozmos.Library.Messages;
using Cozmos.Library.Protocol;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace Cozmos.Library.Vision
{
    /// <summary>Cozmo's camera. It sends about 15 color pictures a second.</summary>
    public class Camera
    {
        public const int Width = 320;
        public const int Height = 240;

        /// <summary>
        /// His first pictures are damaged or have the wrong brightness, so nobody gets to see them.
        /// We measured up to 1.7 seconds.
        /// </summary>
        public static readonly TimeSpan StartupTime = TimeSpan.FromSeconds(3);

        private readonly Action<Packet> _send;
        private readonly ImageAssembler _assembler = new ImageAssembler();
        private readonly AutoBrightness _brightness = new AutoBrightness();
        private readonly Headlight _headlight = new Headlight();
        private readonly Stopwatch _clock = Stopwatch.StartNew();

        // Pictures arrive on one thread and are used on others.
        private readonly object _lock = new object();
        private byte[]? _latestJpeg;

        public Camera(Action<Packet> send)
        {
            _send = send;
        }

        /// <summary>The newest picture as a JPEG file, or null if there is none yet.</summary>
        public byte[]? LatestJpeg
        {
            get
            {
                lock (_lock)
                {
                    return _latestJpeg;
                }
            }
        }

        /// <summary>True while it is too dark for the camera alone.</summary>
        public bool IsHeadlightOn
        {
            get { return _headlight.IsOn; }
        }

        public void Start()
        {
            _clock.Restart();
            _send(Commands.EnableCamera());
            _send(Commands.EnableColorImages());
            _send(Commands.SetCameraLight(_brightness.Gain, _brightness.ExposureMs));
        }

        public void Stop()
        {
            _send(Commands.SetHeadlight(false));
        }

        /// <summary>Waits for the next picture, or returns null if none arrives in time.</summary>
        public byte[]? WaitForNewJpeg(TimeSpan timeout)
        {
            lock (_lock)
            {
                byte[]? previous = _latestJpeg;
                Monitor.Wait(_lock, timeout);
                return _latestJpeg == previous ? null : _latestJpeg;
            }
        }

        /// <summary>Call this with every ImageChunk message.</summary>
        public void HandleChunk(byte[] message)
        {
            byte[]? data = _assembler.AddChunk(message);
            if (data == null || data.Length < 2)
            {
                return;
            }

            bool isColor = data[0] != 0;
            if (!isColor)
            {
                return;  // the first few pictures can arrive before he has switched to color
            }

            using Bitmap? picture = Decode(data);
            if (picture != null)
            {
                AdjustBrightness(picture);
                if (_clock.Elapsed >= StartupTime)
                {
                    SaveLatest(picture);
                }
            }
        }

        private static Bitmap? Decode(byte[] data)
        {
            // Color pictures arrive at half their width, so they are stretched back here.
            byte[] jpeg = CameraJpeg.Build(data.AsSpan(1), Width / 2, Height);
            try
            {
                using Bitmap narrow = new Bitmap(new MemoryStream(jpeg));
                Bitmap picture = new Bitmap(Width, Height, PixelFormat.Format24bppRgb);
                using Graphics graphics = Graphics.FromImage(picture);
                graphics.InterpolationMode = InterpolationMode.HighQualityBilinear;
                graphics.PixelOffsetMode = PixelOffsetMode.Half;  // avoids a dark edge
                graphics.DrawImage(narrow, 0, 0, Width, Height);
                return picture;
            }
            catch (ArgumentException)
            {
                return null;  // a damaged picture; the next one arrives in a moment
            }
        }

        private void AdjustBrightness(Bitmap picture)
        {
            float brightness = MeasureBrightness(picture);
            if (_headlight.Update(brightness, _brightness.LightLevel, _clock.Elapsed))
            {
                _send(Commands.SetHeadlight(_headlight.IsOn));
            }
            if (_brightness.Update(brightness, _clock.Elapsed))
            {
                _send(Commands.SetCameraLight(_brightness.Gain, _brightness.ExposureMs));
            }
        }

        /// <summary>The average brightness from 0 to 255. Every 8th pixel is enough to tell.</summary>
        private static float MeasureBrightness(Bitmap picture)
        {
            float total = 0;
            int count = 0;
            for (int x = 0; x < picture.Width; x += 8)
            {
                for (int y = 0; y < picture.Height; y += 8)
                {
                    Color color = picture.GetPixel(x, y);
                    total += 0.299f * color.R + 0.587f * color.G + 0.114f * color.B;
                    count++;
                }
            }
            return total / count;
        }

        private void SaveLatest(Bitmap picture)
        {
            using MemoryStream stream = new MemoryStream();
            picture.Save(stream, ImageFormat.Jpeg);
            lock (_lock)
            {
                _latestJpeg = stream.ToArray();
                Monitor.PulseAll(_lock);
            }
        }
    }
}
