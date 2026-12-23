namespace Cozmos.Library.Reactions
{
    /// <summary>
    /// Short performances with his eyes, head, arm, lights and sounds. None of them use his
    /// wheels, so they are fine on a desk. ReactionScripts has the steps of each one.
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

        WakeUp
    }
}
