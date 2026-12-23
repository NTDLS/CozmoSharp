using NAudio;
using NAudio.Wave;

namespace Cozmos.Library.Listening
{
    /// <summary>
    /// Records from the PC's default microphone. Cozmo does not have one of his own.
    /// </summary>
    public class Microphone : IDisposable
    {
        /// <summary>Samples per second. Whisper only understands this rate.</summary>
        public const int SampleRate = 16000;

        // Sound arrives on NAudio's thread.
        private readonly object _lock = new object();
        private readonly List<float> _samples = new List<float>();
        private readonly ManualResetEventSlim _stopped = new ManualResetEventSlim();
        private WaveIn? _recorder;

        public void Start()
        {
            Dispose();
            _samples.Clear();
            _stopped.Reset();

            _recorder = new WaveIn
            {
                WaveFormat = new WaveFormat(SampleRate, 16, 1),
                BufferMilliseconds = 50
            };
            _recorder.DataAvailable += Recorder_DataAvailable;
            _recorder.RecordingStopped += (sender, e) => _stopped.Set();
            try
            {
                _recorder.StartRecording();
            }
            catch (MmException exception)
            {
                Dispose();
                throw new CozmoException("The microphone could not be used: " + exception.Message);
            }
        }

        /// <summary>Returns what was recorded after the first few samples, while still recording.</summary>
        public float[] GetSamplesAfter(int count)
        {
            lock (_lock)
            {
                return _samples.Skip(count).ToArray();
            }
        }

        /// <summary>Stops, and returns everything since Start as values from -1 to 1.</summary>
        public float[] Stop()
        {
            if (_recorder == null)
            {
                return Array.Empty<float>();
            }

            _recorder.StopRecording();
            _stopped.Wait(TimeSpan.FromSeconds(1));  // lets the last piece of sound arrive
            Dispose();
            lock (_lock)
            {
                return _samples.ToArray();
            }
        }

        public void Dispose()
        {
            _recorder?.Dispose();
            _recorder = null;
            GC.SuppressFinalize(this);
        }

        private void Recorder_DataAvailable(object? sender, WaveInEventArgs e)
        {
            lock (_lock)
            {
                for (int i = 0; i + 1 < e.BytesRecorded; i += 2)
                {
                    _samples.Add(BitConverter.ToInt16(e.Buffer, i) / 32768f);
                }
            }
        }
    }
}
