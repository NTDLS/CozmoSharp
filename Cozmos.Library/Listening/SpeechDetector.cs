namespace Cozmos.Library.Listening
{
    /// <summary>
    /// Notices when somebody starts and stops talking, by how loud the sound is compared to
    /// the quietest moment of the last few seconds. That way it adapts to a noisy room, but you
    /// do have to be clearly louder than the noise.
    /// </summary>
    public class SpeechDetector
    {
        private const int SamplesPerBlock = Microphone.SampleRate / 20;  // 50 milliseconds

        /// <summary>Speech is at least this many times louder than the room.</summary>
        private const float LouderThanRoom = 3;

        /// <summary>Anything below this is never speech, even in a silent room.</summary>
        private const float MinLoudness = 0.005f;

        private const int BlocksToSkip = 12;    // 0.6 seconds, while the microphone fades in
        private const int BlocksToRemember = 100;  // 5 seconds, for the loudness of the room
        private const int BlocksToStart = 3;    // 0.15 seconds, so that a click does not count
        private const int BlocksToFinish = 24;  // 1.2 seconds, so that a short pause is fine

        private readonly List<float> _unused = new List<float>();
        private readonly Queue<float> _recentLoudness = new Queue<float>();
        private int _skippedBlocks;
        private int _loudBlocks;
        private int _quietBlocks;

        public bool HasStarted { get; private set; }

        public bool HasFinished { get; private set; }

        public void AddSamples(float[] samples)
        {
            _unused.AddRange(samples);
            while (_unused.Count >= SamplesPerBlock)
            {
                AddBlock(MeasureLoudness(_unused.GetRange(0, SamplesPerBlock)));
                _unused.RemoveRange(0, SamplesPerBlock);
            }
        }

        private void AddBlock(float loudness)
        {
            if (_skippedBlocks < BlocksToSkip)
            {
                _skippedBlocks++;
                return;
            }

            _recentLoudness.Enqueue(loudness);
            if (_recentLoudness.Count > BlocksToRemember)
            {
                _recentLoudness.Dequeue();
            }
            float roomLoudness = _recentLoudness.Min();
            bool isLoud = loudness > Math.Max(MinLoudness, roomLoudness * LouderThanRoom);

            _loudBlocks = isLoud ? _loudBlocks + 1 : 0;
            _quietBlocks++;

            // A shorter sound, such as a click, does not count as speech.
            if (_loudBlocks >= BlocksToStart)
            {
                HasStarted = true;
                _quietBlocks = 0;
            }
            if (HasStarted && _quietBlocks >= BlocksToFinish)
            {
                HasFinished = true;
            }
        }

        /// <summary>The usual measure of loudness: the square root of the average square.</summary>
        private static float MeasureLoudness(List<float> samples)
        {
            return MathF.Sqrt(samples.Average(sample => sample * sample));
        }
    }
}
