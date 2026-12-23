using Cozmos.Library;
using Cozmos.Library.Face;
using Cozmos.Library.Messages;
using Cozmos.Library.Protocol;
using Cozmos.Library.Speech;

namespace Cozmos.Tests
{
    [TestClass]
    public class SpeechTests
    {
        [TestMethod]
        public void EncodesSamplesLikePyCozmo()
        {
            int[] samples = { 0, 15, 16, -16, 255, 256, 1000, -1000, 5000, -20000, 32767, -32768 };
            int[] expected = { 0, 0, 1, 129, 15, 16, 47, 175, 83, 243, 127, 255 };
            int[] encoded = samples.Select(sample => (int)CozmoSound.EncodeSample(sample)).ToArray();
            CollectionAssert.AreEqual(expected, encoded);
        }

        [TestMethod]
        public void ChangePitchMakesAToneHigherAndShorter()
        {
            // One second of a 200 Hz tone.
            float[] tone = new float[22050];
            for (int i = 0; i < tone.Length; i++)
            {
                tone[i] = MathF.Sin(2 * MathF.PI * 200 * i / 22050);
            }
            float[] higher = CozmoSound.ChangePitch(tone, 22050, 1.5f);

            // 200 waves in two thirds of a second is 300 Hz.
            double seconds = (double)higher.Length / CozmoSound.SampleRate;
            Assert.AreEqual(1 / 1.5, seconds, 0.001);
            int waves = 0;
            for (int i = 1; i < higher.Length; i++)
            {
                if (higher[i - 1] < 0 && higher[i] >= 0)
                {
                    waves++;
                }
            }
            Assert.AreEqual(200, waves, 1);
            Assert.AreEqual(1, higher.Max(), 0.02);
        }

        [TestMethod]
        public void SilenceAndEmptySoundAreSafe()
        {
            Assert.IsEmpty(CozmoSound.ToFrames(CozmoSound.EvenOutLoudness(Array.Empty<float>())));
            List<byte[]> frames = CozmoSound.ToFrames(CozmoSound.EvenOutLoudness(new float[800]));
            Assert.HasCount(2, frames);
            Assert.IsTrue(frames.All(frame => frame.Length == 744 && frame.All(value => value == 0)));
        }

        [TestMethod]
        public void LongerTextTakesLongerToSay()
        {
            using Voice voice = new Voice();
            List<byte[]> shortLine = voice.Speak("Hi.");
            List<byte[]> longLine = voice.Speak("This is a longer line, with <symbols> & \"quotes\".");
            Assert.IsNotEmpty(shortLine);
            Assert.IsGreaterThan(shortLine.Count, longLine.Count);
        }

        [TestMethod]
        public void SoundIsSentInOrderAlongWithTheFace()
        {
            List<Packet> sent = new List<Packet>();
            FramePlayer? player = null;
            int frames = 0;
            int bytes = 0;
            player = new FramePlayer(packet =>
            {
                // This Cozmo plays everything the moment he gets it.
                sent.Add(packet);
                frames += packet.Id == MessageId.ShowImage ? 0 : 1;
                bytes += packet.Data.Length + 3;
                player!.HandleProgress(frames, bytes);
            }, new Eyes(new Random(1)));
            player.Start();
            player.Play(Enumerable.Range(1, 10).Select(i => new[] { (byte)i }).ToList());
            player.Stop();

            List<int> sounds = sent.Where(packet => packet.Id == MessageId.PlaySound)
                .Select(packet => (int)packet.Data[0]).ToList();
            CollectionAssert.AreEqual(Enumerable.Range(1, 10).ToList(), sounds);
            Assert.AreEqual(MessageId.ShowImage, sent[1].Id, "His face comes with the first sound.");
        }
    }
}
