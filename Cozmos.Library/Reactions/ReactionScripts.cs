using System.Drawing;
using Cozmos.Library.Face;
using Cozmos.Library.Speech;

namespace Cozmos.Library.Reactions
{
    /// <summary>
    /// The steps of every reaction. To change one, edit its steps. To add one, add its name to
    /// Reaction and its steps here.
    /// </summary>
    public static class ReactionScripts
    {
        public static ReactionStep[] Get(Reaction reaction)
        {
            switch (reaction)
            {
                case Reaction.Nod:
                    return new[]
                    {
                        new ReactionStep { Emotion = Emotion.Happy, Chirp = Chirp.Yes, Head = 20, Seconds = 0.5f },
                        new ReactionStep { Head = -10, Seconds = 0.5f },
                        new ReactionStep { Head = 20, Seconds = 0.5f },
                        new ReactionStep { Head = -10, Seconds = 0.5f }
                    };

                case Reaction.Greet:
                    return new[]
                    {
                        new ReactionStep { Emotion = Emotion.Happy, Chirp = Chirp.Greeting, Head = 35, Seconds = 0.5f },
                        new ReactionStep { Arm = 85, Seconds = 0.5f },
                        new ReactionStep { Arm = 55, Seconds = 0.3f },
                        new ReactionStep { Arm = 85, Seconds = 0.3f },
                        new ReactionStep { Arm = 55, Seconds = 0.3f },
                        new ReactionStep { Arm = 85, Seconds = 0.4f },
                        new ReactionStep { Arm = 32, ArmSpeed = 2, Seconds = 0.8f }
                    };

                case Reaction.Laugh:
                    return new[]
                    {
                        new ReactionStep { Emotion = Emotion.Happy, Chirp = Chirp.Happy, Head = 25, Seconds = 0.3f },
                        new ReactionStep { Head = 10, HeadSpeed = 10, Seconds = 0.23f },
                        new ReactionStep { Head = 25, HeadSpeed = 10, Seconds = 0.23f },
                        new ReactionStep { Head = 10, HeadSpeed = 10, Chirp = Chirp.Happy, Seconds = 0.23f },
                        new ReactionStep { Head = 25, HeadSpeed = 10, Seconds = 0.23f },
                        new ReactionStep { Head = 10, HeadSpeed = 10, Seconds = 0.23f },
                        new ReactionStep { Head = 25, HeadSpeed = 10, Chirp = Chirp.Happy, Seconds = 0.23f },
                        new ReactionStep { Head = 10, HeadSpeed = 10, Seconds = 0.23f },
                        new ReactionStep { Head = 25, HeadSpeed = 10, Seconds = 0.6f }
                    };

                case Reaction.Think:
                    // His head cannot turn, so only his eyes go to the side.
                    return new[]
                    {
                        new ReactionStep { Emotion = Emotion.Curious, Look = (12, -4), Head = 30, HeadSpeed = 1.5f, Seconds = 0.7f },
                        new ReactionStep { Look = (12, -4), Chirp = Chirp.Thinking, Seconds = 1.8f },
                        new ReactionStep { Look = (0, 0), Head = 5, HeadSpeed = 1.5f, Seconds = 0.6f }
                    };

                case Reaction.Sigh:
                    return new[]
                    {
                        // Breathe in, and slowly out.
                        new ReactionStep { Emotion = Emotion.Sad, Head = 15, HeadSpeed = 1, Arm = 50, ArmSpeed = 1, Seconds = 0.9f },
                        new ReactionStep { Head = -20, HeadSpeed = 0.4f, Arm = 32, ArmSpeed = 0.4f, Chirp = Chirp.Sad, Seconds = 1.8f },
                        new ReactionStep { Look = (0, 3), Seconds = 1 }
                    };

                case Reaction.Sneeze:
                    return new[]
                    {
                        // Ah... ah... choo!
                        new ReactionStep { Emotion = Emotion.Bored, Head = 20, HeadSpeed = 1, Seconds = 0.6f },
                        new ReactionStep { Emotion = Emotion.Sleepy, Head = 44, HeadSpeed = 0.8f, Seconds = 0.8f },
                        new ReactionStep { CloseEyes = true, Seconds = 0.25f },
                        new ReactionStep { Head = -20, HeadSpeed = 10, Chirp = Chirp.Sneeze, Seconds = 0.6f },
                        new ReactionStep { CloseEyes = false, Emotion = Emotion.Surprised, Head = 5, Seconds = 0.9f }
                    };

                case Reaction.FallAsleep:
                    return new[]
                    {
                        new ReactionStep { Emotion = Emotion.Sleepy, Chirp = Chirp.Sleepy, Head = 10, HeadSpeed = 1, Lights = Color.FromArgb(0, 0, 255), Seconds = 1.5f },
                        new ReactionStep { Head = -5, HeadSpeed = 0.3f, Lights = Color.FromArgb(0, 0, 120), Seconds = 1.3f },
                        new ReactionStep { Head = 2, HeadSpeed = 2, Seconds = 0.6f },  // he catches himself
                        new ReactionStep { Head = -15, HeadSpeed = 0.3f, Lights = Color.FromArgb(0, 0, 50), Seconds = 1.4f },
                        new ReactionStep { CloseEyes = true, Arm = 32, ArmSpeed = 1, Seconds = 0.8f },
                        new ReactionStep { Head = -25, HeadSpeed = 0.3f, Lights = Color.FromArgb(0, 0, 20), Seconds = 1.2f },
                        new ReactionStep { Lights = Color.Black, Seconds = 0.1f }
                    };

                case Reaction.WakeUp:
                    return new[]
                    {
                        new ReactionStep { Emotion = Emotion.Sleepy, CloseEyes = true, Seconds = 0.5f },
                        new ReactionStep { CloseEyes = false, Seconds = 0.9f },
                        new ReactionStep { Emotion = Emotion.Bored, Head = 0, HeadSpeed = 0.5f, Seconds = 1 },

                        // A big stretch.
                        new ReactionStep { CloseEyes = true, Head = 44, HeadSpeed = 1, Arm = 92, ArmSpeed = 1.2f, Seconds = 1.6f },
                        new ReactionStep { Head = 5, HeadSpeed = 1.5f, Arm = 32, ArmSpeed = 1.5f, Seconds = 0.9f },

                        // A few blinks.
                        new ReactionStep { CloseEyes = false, Emotion = Emotion.Neutral, Seconds = 0.4f },
                        new ReactionStep { CloseEyes = true, Seconds = 0.25f },
                        new ReactionStep { CloseEyes = false, Seconds = 0.35f },
                        new ReactionStep { CloseEyes = true, Seconds = 0.25f },
                        new ReactionStep { CloseEyes = false, Chirp = Chirp.Greeting, Seconds = 0.5f }
                    };

                default:
                    throw new ArgumentOutOfRangeException(nameof(reaction));
            }
        }

        /// <summary>
        /// Most reactions end with his face, head and arm as they were before. These two end
        /// the way their last step leaves him.
        /// </summary>
        public static bool ChangesHim(Reaction reaction)
        {
            return reaction == Reaction.FallAsleep || reaction == Reaction.WakeUp;
        }
    }
}
