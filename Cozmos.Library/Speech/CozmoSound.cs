namespace Cozmos.Library.Speech
{
    /// <summary>Turns ordinary sound into the format that Cozmo plays.</summary>
    public static class CozmoSound
    {
        /// <summary>Samples per second.</summary>
        public const int SampleRate = 22320;

        /// <summary>He plays 30 frames a second, and 22320 / 30 = 744.</summary>
        public const int SamplesPerFrame = SampleRate / FramePlayer.FramesPerSecond;

        /// <summary>
        /// Changes the sample rate to Cozmo's, and the pitch by the given amount. 1 keeps the
        /// pitch. Higher makes the sound higher and faster, like speeding up a tape.
        /// </summary>
        public static float[] ChangePitch(float[] input, int inputRate, float pitch)
        {
            const int Reach = 32;  // how many samples to look at on each side

            double step = inputRate * pitch / SampleRate;  // input samples per output sample
            double cutoff = Math.Min(1, 1 / step);         // removes tones too high for the new rate
            float[] output = new float[(int)Math.Ceiling(input.Length / step)];

            // Each output sample is an average of the input samples around it. The weights are a
            // "windowed sinc", the standard way to change a sample rate cleanly.
            for (int i = 0; i < output.Length; i++)
            {
                double position = i * step;
                int center = (int)position;
                double total = 0;
                double totalWeight = 0;

                for (int j = center - Reach + 1; j <= center + Reach; j++)
                {
                    double distance = position - j;
                    double window = 0.5 + 0.5 * Math.Cos(Math.PI * distance / Reach);
                    double weight = Sinc(cutoff * distance) * window;
                    total += input[Math.Clamp(j, 0, input.Length - 1)] * weight;
                    totalWeight += weight;
                }
                output[i] = (float)(total / totalWeight);
            }
            return output;
        }

        /// <summary>
        /// Makes the quiet parts louder, because his tiny speaker would lose them.
        /// The result goes from -1 to 1.
        /// </summary>
        public static float[] EvenOutLoudness(float[] samples)
        {
            float loudest = samples.Length == 0 ? 0 : samples.Max(Math.Abs);
            if (loudest == 0)
            {
                return samples;
            }
            return samples.Select(sample => MathF.Tanh(2 * sample / loudest) / MathF.Tanh(2)).ToArray();
        }

        /// <summary>Splits sound into frames, and fills up the last one with silence.</summary>
        /// <param name="samples">Values from -1 to 1.</param>
        public static List<byte[]> ToFrames(float[] samples)
        {
            const int Loudness = 30000;  // just under the 16-bit limit

            List<byte[]> frames = new List<byte[]>();
            for (int start = 0; start < samples.Length; start += SamplesPerFrame)
            {
                byte[] frame = new byte[SamplesPerFrame];
                int count = Math.Min(SamplesPerFrame, samples.Length - start);
                for (int i = 0; i < count; i++)
                {
                    frame[i] = EncodeSample((int)(samples[start + i] * Loudness));
                }
                frames.Add(frame);
            }
            return frames;
        }

        /// <summary>
        /// Squeezes a 16-bit sample into one byte: 1 bit for the sign, 3 for the exponent and
        /// 4 for the detail. Quiet sounds keep more detail than loud ones.
        /// </summary>
        public static byte EncodeSample(int sample)
        {
            int magnitude = Math.Min(Math.Abs(sample), 32767) >> 4;

            // The exponent is how many bits the magnitude has beyond the four detail bits.
            int exponent = 0;
            while (magnitude >> exponent >= 16)
            {
                exponent++;
            }

            // The top bit of a larger number is always 1, so it is left out to save space.
            int detail = exponent == 0 ? magnitude : (magnitude >> (exponent - 1)) & 0x0F;
            int sign = sample < 0 && magnitude > 0 ? 0x80 : 0;
            return (byte)(sign | (exponent << 4) | detail);
        }

        private static double Sinc(double x)
        {
            return x == 0 ? 1 : Math.Sin(Math.PI * x) / (Math.PI * x);
        }
    }
}
