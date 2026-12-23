using System.Drawing;
using Cozmos.Library.Face;
using Cozmos.Library.Speech;

namespace Cozmos.Library.Reactions
{
    /// <summary>
    /// One step of a reaction. Everything in it starts at the same time, and the next step
    /// starts after Seconds. Anything that a step does not mention stays as it is.
    /// </summary>
    public class ReactionStep
    {
        /// <summary>Time until the next step. Moves that take longer are cut short by the next one.</summary>
        public required float Seconds { get; init; }

        public Emotion? Emotion { get; init; }

        public bool? CloseEyes { get; init; }

        /// <summary>
        /// Where his eyes look, in pixels to the right and down as you see them. Without it,
        /// they glance around by themselves.
        /// </summary>
        public (int Right, int Down)? Look { get; init; }

        /// <summary>Degrees, from -25 (down) to 44.5 (up).</summary>
        public float? Head { get; init; }

        /// <summary>Radians per second. 0.3 is very slow, and 10 is as fast as he can.</summary>
        public float HeadSpeed { get; init; } = 5;

        /// <summary>Millimeters, from 32 (down) to 92 (up).</summary>
        public float? Arm { get; init; }

        /// <summary>Radians per second.</summary>
        public float ArmSpeed { get; init; } = 4;

        /// <summary>
        /// Turns on the spot. This is measured in degrees from the way he faced when the reaction
        /// started, so 0 is back to the start. Positive is left.
        /// </summary>
        public float? TurnTo { get; init; }

        /// <summary>
        /// Drives straight for the whole step: 1 is forward and -1 is backward. He cannot sense
        /// an edge behind him, so keep it short, and drive back again afterward.
        /// </summary>
        public int DriveDirection { get; init; }

        /// <summary>Millimeters per second. 40 is the fastest for turning and going backward.</summary>
        public float WheelSpeed { get; init; } = 40;

        public Chirp? Chirp { get; init; }

        /// <summary>The lights on his back. Color.Black is off.</summary>
        public Color? Lights { get; init; }
    }
}
