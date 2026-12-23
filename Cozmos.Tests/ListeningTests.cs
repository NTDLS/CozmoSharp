using System.Speech.AudioFormat;
using System.Speech.Synthesis;
using Cozmos.Library.Listening;

namespace Cozmos.Tests
{
    /// <summary>Windows says a sentence, and Whisper has to understand it. No microphone is used.</summary>
    [TestClass]
    public class ListeningTests
    {
        [TestMethod]
        public void UnderstandsSpeech()
        {
            if (!SpeechModel.IsDownloaded)
            {
                Assert.Inconclusive("Use listening once in the app first, to download the speech model.");
            }

            using SpeechRecognizer recognizer = new SpeechRecognizer();
            string sentence = recognizer.Recognize(Say("Please drive forward and look at the red ball."));
            Assert.AreEqual("please drive forward and look at the red ball.", sentence.ToLowerInvariant());

            string word = recognizer.Recognize(Say("Stop."));
            Assert.Contains("stop", word.ToLowerInvariant());
        }

        [TestMethod]
        public void HearsNothingInSilence()
        {
            using SpeechRecognizer recognizer = new SpeechRecognizer();
            Assert.AreEqual("", recognizer.Recognize(Array.Empty<float>()));
            Assert.AreEqual("", recognizer.Recognize(new float[Microphone.SampleRate * 2]));
        }

        [TestMethod]
        public void LeavesOutDescriptionsOfSounds()
        {
            Assert.AreEqual("", SpeechRecognizer.RemoveSoundDescriptions(" [BLANK_AUDIO]"));
            Assert.AreEqual("Hello Cozmo.",
                SpeechRecognizer.RemoveSoundDescriptions(" Hello (keyboard clicking) Cozmo. [MUSIC]"));
        }

        private static float[] Say(string text)
        {
            using MemoryStream stream = new MemoryStream();
            using SpeechSynthesizer synthesizer = new SpeechSynthesizer();
            synthesizer.SetOutputToAudioStream(stream, new SpeechAudioFormatInfo(
                Microphone.SampleRate, AudioBitsPerSample.Sixteen, AudioChannel.Mono));
            synthesizer.Speak(text);

            byte[] bytes = stream.ToArray();
            float[] samples = new float[bytes.Length / 2];
            for (int i = 0; i < samples.Length; i++)
            {
                samples[i] = BitConverter.ToInt16(bytes, i * 2) / 32768f;
            }
            return samples;
        }
    }
}
