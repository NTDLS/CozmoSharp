namespace Cozmos.Library.Face
{
    /// <summary>
    /// The shape of Cozmo's eyes and how they move, for one emotion. Anything that an emotion
    /// does not mention in Get stays as it is here, which is the neutral look.
    /// To change an emotion, change its numbers in Get.
    /// </summary>
    public class EyeStyle
    {
        // Shape. Sizes are in pixels, and the screen is 128 x 32.

        public float Width { get; init; } = 28;
        public float Height { get; init; } = 20;
        public float CornerRadius { get; init; } = 6;

        /// <summary>Makes one eye bigger or smaller, as you see them when he faces you.</summary>
        public float LeftEyeSize { get; init; } = 1;
        public float RightEyeSize { get; init; } = 1;

        /// <summary>How much of the eye the top lid covers, from 0 to 1.</summary>
        public float TopLid { get; init; }

        /// <summary>
        /// Tilts the top lid, in pixels. Positive lowers the inner corners (angry), and negative
        /// lowers the outer corners (sad).
        /// </summary>
        public float TopLidSlant { get; init; }

        /// <summary>How far the bottom lid pushes up in the middle, from 0 to 1.</summary>
        public float BottomLid { get; init; }

        /// <summary>Moves both eyes down. Negative is up.</summary>
        public float LookDown { get; init; }

        // Movement.

        /// <summary>How far the eyes bounce up and down, in pixels.</summary>
        public float Bounce { get; init; }

        public float MinSecondsBetweenBlinks { get; init; } = 2;
        public float MaxSecondsBetweenBlinks { get; init; } = 6;
        public float BlinkSeconds { get; init; } = 0.2f;

        public float MinSecondsBetweenGlances { get; init; } = 1;
        public float MaxSecondsBetweenGlances { get; init; } = 4;

        /// <summary>The furthest he looks to each side, in pixels.</summary>
        public int GlanceDistance { get; init; } = 12;

        /// <summary>Pixels per frame.</summary>
        public int GlanceSpeed { get; init; } = 3;

        public static EyeStyle Get(Emotion emotion)
        {
            switch (emotion)
            {
                case Emotion.Neutral:
                    return new EyeStyle();

                case Emotion.Happy:
                    return new EyeStyle { Height = 22, CornerRadius = 11, BottomLid = 0.6f };

                case Emotion.Excited:
                    return new EyeStyle
                    {
                        Width = 34,
                        Height = 26,
                        CornerRadius = 13,
                        BottomLid = 0.45f,
                        Bounce = 3,
                        MinSecondsBetweenGlances = 0.5f,
                        MaxSecondsBetweenGlances = 1.5f
                    };

                case Emotion.Sad:
                    return new EyeStyle
                    {
                        TopLid = 0.25f,
                        TopLidSlant = -6,
                        LookDown = 3,
                        BlinkSeconds = 0.4f,
                        GlanceDistance = 5,
                        GlanceSpeed = 1
                    };

                case Emotion.Angry:
                    return new EyeStyle
                    {
                        Width = 30,
                        Height = 18,
                        TopLid = 0.3f,
                        TopLidSlant = 6,
                        MinSecondsBetweenBlinks = 4,
                        MaxSecondsBetweenBlinks = 8,
                        GlanceDistance = 5
                    };

                case Emotion.Surprised:
                    return new EyeStyle
                    {
                        Width = 32,
                        Height = 30,
                        CornerRadius = 13,
                        MinSecondsBetweenBlinks = 4,
                        MaxSecondsBetweenBlinks = 7,
                        GlanceDistance = 3
                    };

                case Emotion.Scared:
                    return new EyeStyle
                    {
                        Width = 16,
                        Height = 16,
                        CornerRadius = 6,
                        MinSecondsBetweenBlinks = 1,
                        MaxSecondsBetweenBlinks = 3,
                        BlinkSeconds = 0.14f,
                        MinSecondsBetweenGlances = 0.2f,
                        MaxSecondsBetweenGlances = 0.8f,
                        GlanceDistance = 16,
                        GlanceSpeed = 8
                    };

                case Emotion.Curious:
                    return new EyeStyle { LeftEyeSize = 0.75f, RightEyeSize = 1.25f };

                case Emotion.Bored:
                    return new EyeStyle
                    {
                        TopLid = 0.5f,
                        BlinkSeconds = 0.7f,
                        MinSecondsBetweenGlances = 3,
                        MaxSecondsBetweenGlances = 7,
                        GlanceSpeed = 1
                    };

                case Emotion.Sleepy:
                    return new EyeStyle
                    {
                        TopLid = 0.75f,
                        MinSecondsBetweenBlinks = 1.5f,
                        MaxSecondsBetweenBlinks = 4,
                        BlinkSeconds = 1.8f,
                        GlanceDistance = 3,
                        GlanceSpeed = 1
                    };

                default:
                    throw new ArgumentOutOfRangeException(nameof(emotion));
            }
        }

        /// <summary>
        /// Returns a shape in between two styles. The movement is that of the second one.
        /// </summary>
        /// <param name="amount">From 0 (all "from") to 1 (all "to").</param>
        public static EyeStyle Blend(EyeStyle from, EyeStyle to, float amount)
        {
            return new EyeStyle
            {
                Width = float.Lerp(from.Width, to.Width, amount),
                Height = float.Lerp(from.Height, to.Height, amount),
                CornerRadius = float.Lerp(from.CornerRadius, to.CornerRadius, amount),
                LeftEyeSize = float.Lerp(from.LeftEyeSize, to.LeftEyeSize, amount),
                RightEyeSize = float.Lerp(from.RightEyeSize, to.RightEyeSize, amount),
                TopLid = float.Lerp(from.TopLid, to.TopLid, amount),
                TopLidSlant = float.Lerp(from.TopLidSlant, to.TopLidSlant, amount),
                BottomLid = float.Lerp(from.BottomLid, to.BottomLid, amount),
                LookDown = float.Lerp(from.LookDown, to.LookDown, amount),
                Bounce = float.Lerp(from.Bounce, to.Bounce, amount),
                MinSecondsBetweenBlinks = to.MinSecondsBetweenBlinks,
                MaxSecondsBetweenBlinks = to.MaxSecondsBetweenBlinks,
                BlinkSeconds = to.BlinkSeconds,
                MinSecondsBetweenGlances = to.MinSecondsBetweenGlances,
                MaxSecondsBetweenGlances = to.MaxSecondsBetweenGlances,
                GlanceDistance = to.GlanceDistance,
                GlanceSpeed = to.GlanceSpeed
            };
        }
    }
}
