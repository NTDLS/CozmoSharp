namespace Cozmos.Library.Speech
{
    /// <summary>
    /// Makes the sound for each chirp. To change one, or add your own, edit the notes in GetNotes.
    /// Rising notes sound happy or curious, falling ones sad, and short,
    /// steeply falling ones angry. His small speaker can hardly play anything below about 400 Hz.
    /// </summary>
    public static class ChirpMaker
    {
        private const float Loudness = 0.6f;

        /// <summary>Fading each note in and out avoids clicks.</summary>
        private const float FadeSeconds = 0.012f;

        public static Note[] GetNotes(Chirp chirp)
        {
            switch (chirp)
            {
                case Chirp.Greeting:
                    return new[] { new Note(700, 1100, 120), Pause(40), new Note(900, 1500, 180) };
                case Chirp.Yes:
                    return new[] { new Note(900, 950, 80), Pause(30), new Note(1300, 1400, 130) };
                case Chirp.No:
                    return new[] { new Note(700, 650, 130), Pause(40), new Note(480, 400, 200) };
                case Chirp.Happy:
                    return new[] { new Note(900, 1200, 90), new Note(1200, 1000, 70), new Note(1000, 1700, 160) };
                case Chirp.Excited:
                    return new[]
                    {
                        new Note(1000, 1500, 70), Pause(20), new Note(1100, 1700, 70), Pause(20),
                        new Note(1200, 1900, 70), Pause(20), new Note(1400, 2200, 160)
                    };
                case Chirp.Sad:
                    return new[] { new Note(800, 600, 300), Pause(60), new Note(600, 350, 500) };
                case Chirp.Angry:
                    return new[] { new Note(900, 500, 90), Pause(25), new Note(900, 500, 90), Pause(25), new Note(1000, 450, 260) };
                case Chirp.Surprised:
                    return new[] { new Note(600, 2000, 160), new Note(2000, 1700, 120) };
                case Chirp.Curious:
                    return new[] { new Note(700, 750, 140), new Note(750, 1500, 220) };
                case Chirp.Thinking:
                    return new[]
                    {
                        new Note(800, 800, 70), Pause(90), new Note(1000, 1000, 70), Pause(90),
                        new Note(700, 700, 70), Pause(90), new Note(900, 900, 70)
                    };
                case Chirp.Sleepy:
                    return new[] { new Note(500, 650, 350), new Note(650, 280, 700) };
                case Chirp.Alert:
                    return new[] { new Note(1600, 1600, 110), Pause(60), new Note(1600, 1600, 110), Pause(60), new Note(1600, 1600, 110) };
                case Chirp.Sneeze:
                    return new[] { new Note(1900, 900, 90), Pause(15), new Note(1500, 250, 260) };
                default:
                    throw new ArgumentOutOfRangeException(nameof(chirp));
            }
        }

        /// <summary>Returns the sound as values from -1 to 1, at Cozmo's sample rate.</summary>
        public static float[] Make(Chirp chirp)
        {
            List<float> samples = new List<float>();
            foreach (Note note in GetNotes(chirp))
            {
                AddNote(samples, note);
            }
            return samples.ToArray();
        }

        private static Note Pause(int milliseconds)
        {
            return new Note(0, 0, milliseconds);
        }

        private static void AddNote(List<float> samples, Note note)
        {
            int count = CozmoSound.SampleRate * note.Milliseconds / 1000;
            float fadeSamples = CozmoSound.SampleRate * FadeSeconds;
            float wavePosition = 0;  // 1 is one full wave

            for (int i = 0; i < count; i++)
            {
                float pitch = note.StartHz + (note.EndHz - note.StartHz) * i / count;
                wavePosition += pitch / CozmoSound.SampleRate;

                // A pure tone plus quieter ones above it, which gives it a robot sound.
                float angle = 2 * MathF.PI * wavePosition;
                float wave = MathF.Sin(angle) + 0.35f * MathF.Sin(2 * angle) + 0.2f * MathF.Sin(3 * angle);

                float fade = Math.Min(1, Math.Min(i, count - i) / fadeSamples);
                samples.Add(wave / 1.55f * fade * Loudness);
            }
        }
    }
}
