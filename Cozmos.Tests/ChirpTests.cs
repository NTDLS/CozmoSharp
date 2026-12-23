using Cozmos.Library.Speech;

namespace Cozmos.Tests
{
    [TestClass]
    public class ChirpTests
    {
        [TestMethod]
        public void EveryChirpMakesAShortCleanSound()
        {
            foreach (Chirp chirp in Enum.GetValues<Chirp>())
            {
                float[] samples = ChirpMaker.Make(chirp);
                double seconds = (double)samples.Length / CozmoSound.SampleRate;
                Assert.IsTrue(seconds > 0.2 && seconds < 1.5, $"{chirp} lasts {seconds:F2} s");
                Assert.IsTrue(samples.Max(Math.Abs) is > 0.3f and <= 1, $"{chirp} loudness");
                Assert.IsLessThan(0.05f, Math.Abs(samples[^1]), $"{chirp} ends with a click");
            }
        }

        [TestMethod]
        public void NoChirpIsTooLowForHisSpeaker()
        {
            foreach (Chirp chirp in Enum.GetValues<Chirp>())
            {
                foreach (Note note in ChirpMaker.GetNotes(chirp))
                {
                    // A pause has no pitch. A note may end lower, as long as part of it is higher.
                    float highest = Math.Max(note.StartHz, note.EndHz);
                    Assert.IsTrue(highest == 0 || highest >= 450, $"{chirp} has a note of only {highest} Hz");
                }
            }
        }
    }
}
