using System.Speech.AudioFormat;
using System.Speech.Synthesis;

namespace Cozmos.Library.Speech
{
    /// <summary>Cozmo's voice: Windows speech, pitched up so that he sounds small.</summary>
    public class Voice : IDisposable
    {
        private const string WindowsVoice = "Microsoft David Desktop";
        private const int WindowsSampleRate = 22050;

        /// <summary>From -10 to 10. The pitch also speeds him up, so this slows him down a little.</summary>
        private const int SpeechRate = -1;

        /// <summary>1 is the plain Windows voice. Higher sounds smaller.</summary>
        private const float Pitch = 1.5f;

        private readonly SpeechSynthesizer _synthesizer = new SpeechSynthesizer();

        public Voice()
        {
            _synthesizer.Rate = SpeechRate;

            // Without this voice, Windows uses its default one.
            if (_synthesizer.GetInstalledVoices().Any(voice => voice.VoiceInfo.Name == WindowsVoice))
            {
                _synthesizer.SelectVoice(WindowsVoice);
            }
        }

        /// <summary>Returns the spoken text as frames that are ready to send to Cozmo.</summary>
        public List<byte[]> Speak(string text)
        {
            float[] samples = SpeakWithWindows(text);
            samples = CozmoSound.ChangePitch(samples, WindowsSampleRate, Pitch);
            samples = CozmoSound.EvenOutLoudness(samples);
            return CozmoSound.ToFrames(samples);
        }

        public void Dispose()
        {
            _synthesizer.Dispose();
            GC.SuppressFinalize(this);
        }

        private float[] SpeakWithWindows(string text)
        {
            using MemoryStream stream = new MemoryStream();
            SpeechAudioFormatInfo format = new SpeechAudioFormatInfo(
                WindowsSampleRate, AudioBitsPerSample.Sixteen, AudioChannel.Mono);
            _synthesizer.SetOutputToAudioStream(stream, format);
            _synthesizer.Speak(text);
            _synthesizer.SetOutputToNull();

            byte[] bytes = stream.ToArray();
            float[] samples = new float[bytes.Length / 2];
            for (int i = 0; i < samples.Length; i++)
            {
                samples[i] = BitConverter.ToInt16(bytes, i * 2);
            }
            return samples;
        }
    }
}
