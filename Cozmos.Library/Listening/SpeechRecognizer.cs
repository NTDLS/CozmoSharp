using System.Text;
using System.Text.RegularExpressions;
using Whisper.net;

namespace Cozmos.Library.Listening
{
    /// <summary>Turns recorded speech into text. It runs on this PC, so no sound is sent anywhere.</summary>
    public class SpeechRecognizer : IDisposable
    {
        /// <summary>Whisper invents words when it is given silence, so anything quieter is skipped.</summary>
        private const float QuietestSpeech = 0.01f;

        private readonly object _lock = new object();
        private WhisperFactory? _whisper;

        /// <param name="samples">Values from -1 to 1, at Microphone.SampleRate.</param>
        /// <returns>The words, or an empty string if nobody spoke.</returns>
        public string Recognize(float[] samples)
        {
            if (samples.Length == 0 || samples.Max(Math.Abs) < QuietestSpeech)
            {
                return "";
            }

            lock (_lock)
            {
                if (_whisper == null)
                {
                    SpeechModel.DownloadIfMissing();
                    _whisper = WhisperFactory.FromPath(SpeechModel.FilePath);
                }

                StringBuilder text = new StringBuilder();
                using WhisperProcessor processor = _whisper.CreateBuilder()
                    .WithLanguage("en")
                    .WithSegmentEventHandler(segment => text.Append(segment.Text))
                    .Build();
                processor.Process(AtLeastOneSecond(samples));
                return RemoveSoundDescriptions(text.ToString());
            }
        }

        public void Dispose()
        {
            _whisper?.Dispose();
            GC.SuppressFinalize(this);
        }

        /// <summary>Whisper ignores very short recordings, so this adds silence to the end.</summary>
        private static float[] AtLeastOneSecond(float[] samples)
        {
            float[] longer = new float[Math.Max(samples.Length, Microphone.SampleRate * 11 / 10)];
            samples.CopyTo(longer, 0);
            return longer;
        }

        /// <summary>Whisper describes other sounds like this: [BLANK_AUDIO] or (keyboard clicking).</summary>
        public static string RemoveSoundDescriptions(string text)
        {
            text = Regex.Replace(text, @"\[[^\]]*\]|\([^)]*\)", " ");
            return Regex.Replace(text, @"\s+", " ").Trim();
        }
    }
}
