namespace Cozmos.Library.Reactions
{
    /// <summary>
    /// Short performances with his eyes, head, arm, lights and sounds. ReactionScripts has the
    /// steps of each one.
    /// </summary>
    public enum Reaction
    {
        /// <summary>For "yes".</summary>
        Nod,

        Greet,
        Laugh,
        Think,
        Sigh,
        Sneeze,

        /// <summary>He stays asleep until he wakes up, or until he shows an emotion or another reaction.</summary>
        FallAsleep,

        WakeUp,

        // These also use his wheels, so he needs some room.

        /// <summary>For "no". His head cannot turn, so all of him does.</summary>
        ShakeHead,

        HappyWiggle,
        Celebrate,
        Startled,
        Tantrum,
        LookAround,
        Sneak,
        Dizzy
    }
}
