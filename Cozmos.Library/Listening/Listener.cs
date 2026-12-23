using System.Diagnostics;

namespace Cozmos.Library.Listening
{
    /// <summary>
    /// Listens through the PC's microphone and returns the words as text.
    /// This works without Cozmo, so it is separate from CozmoRobot.
    /// </summary>
    public class Listener : IDisposable
    {
        private static readonly TimeSpan LongestSpeech = TimeSpan.FromSeconds(15);

        private readonly object _oneAtATime = new object();
        private readonly Microphone _microphone = new Microphone();
        private readonly SpeechRecognizer _recognizer = new SpeechRecognizer();

        public void Start()
        {
            _microphone.Start();
        }

        /// <summary>Stops recording and returns what was said. This can take a second or two.</summary>
        public string Stop()
        {
            return _recognizer.Recognize(_microphone.Stop());
        }

        /// <summary>
        /// Waits for somebody to speak, listens until they go quiet, and returns the words.
        /// Returns an empty string if nobody speaks within the given time.
        /// </summary>
        public string ListenOnce(TimeSpan timeToStart)
        {
            lock (_oneAtATime)
            {
                SpeechDetector detector = new SpeechDetector();
                Stopwatch clock = Stopwatch.StartNew();
                int samplesUsed = 0;

                Start();
                while (!detector.HasFinished)
                {
                    TimeSpan limit = detector.HasStarted ? timeToStart + LongestSpeech : timeToStart;
                    if (clock.Elapsed > limit)
                    {
                        break;
                    }
                    Thread.Sleep(50);
                    float[] samples = _microphone.GetSamplesAfter(samplesUsed);
                    samplesUsed += samples.Length;
                    detector.AddSamples(samples);
                }

                float[] recording = _microphone.Stop();
                return detector.HasStarted ? _recognizer.Recognize(recording) : "";
            }
        }

        public void Dispose()
        {
            _microphone.Dispose();
            _recognizer.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
