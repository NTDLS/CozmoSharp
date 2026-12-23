namespace Cozmos.Api.Events
{
    public enum EventKind
    {
        /// <summary>Something about Cozmo began, such as "picked up".</summary>
        Started,

        /// <summary>It is over.</summary>
        Ended,

        /// <summary>Somebody talked to him. The text has the words.</summary>
        Heard,

        /// <summary>A background job is done. The text says what happened.</summary>
        Finished
    }
}
