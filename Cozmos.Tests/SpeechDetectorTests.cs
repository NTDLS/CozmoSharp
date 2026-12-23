using Cozmos.Library.Listening;

namespace Cozmos.Tests
{
    [TestClass]
    public class SpeechDetectorTests
    {
        private readonly SpeechDetector _detector = new SpeechDetector();
        private readonly Random _random = new Random(1);

        [TestMethod]
        [DataRow(0.0002f, 0.03f)]  // a quiet room
        [DataRow(0.02f, 0.3f)]     // a noisy room
        public void NoticesTheStartAndEndOfSpeech(float room, float speech)
        {
            Hear(room, 1);
            Assert.IsFalse(_detector.HasStarted);
            Hear(speech, 0.5);
            Assert.IsTrue(_detector.HasStarted);

            Hear(room, 0.8);  // a pause between words
            Hear(speech, 0.5);
            Hear(room, 1);
            Assert.IsFalse(_detector.HasFinished);
            Hear(room, 0.4);
            Assert.IsTrue(_detector.HasFinished);
        }

        [TestMethod]
        public void IgnoresAClick()
        {
            Hear(0.001f, 1);
            Hear(0.5f, 0.04);
            Hear(0.001f, 2);
            Assert.IsFalse(_detector.HasStarted);
        }

        [TestMethod]
        public void WorksWhenSomebodyIsAlreadyTalking()
        {
            Hear(0.1f, 1.1);
            Hear(0.001f, 0.2);
            Hear(0.1f, 0.5);
            Assert.IsTrue(_detector.HasStarted);
        }

        [TestMethod]
        public void NoticesTheEndWhenTheMicrophoneFadesInAndTheRoomClicks()
        {
            Hear(0.0004f, 0.2);  // the microphone is still fading in
            Hear(0.009f, 1);
            Hear(0.08f, 1);
            Assert.IsTrue(_detector.HasStarted);
            for (int i = 0; i < 3; i++)
            {
                Hear(0.009f, 0.45);
                Hear(0.05f, 0.05);
            }
            Assert.IsTrue(_detector.HasFinished);
        }

        [TestMethod]
        public void NoticesTheEndWhenTheRoomGetsLouder()
        {
            Hear(0.002f, 1);
            Hear(0.1f, 1);
            Hear(0.02f, 7);
            Assert.IsTrue(_detector.HasFinished);
        }

        private void Hear(float loudness, double seconds)
        {
            // Pieces of an odd size, like a real microphone might send.
            int left = (int)(seconds * Microphone.SampleRate);
            while (left > 0)
            {
                float[] piece = new float[Math.Min(left, 333)];
                for (int i = 0; i < piece.Length; i++)
                {
                    piece[i] = (_random.NextSingle() * 2 - 1) * loudness * 1.7f;
                }
                _detector.AddSamples(piece);
                left -= piece.Length;
            }
        }
    }
}
