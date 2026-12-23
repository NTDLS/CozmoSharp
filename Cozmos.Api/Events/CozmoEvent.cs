namespace Cozmos.Api.Events
{
    /// <summary>Something that happened, whether or not anyone was asking.</summary>
    public class CozmoEvent
    {
        public CozmoEvent(int id, DateTimeOffset time, EventKind kind, string text)
        {
            Id = id;
            Time = time;
            Kind = kind;
            Text = text;
        }

        /// <summary>Counts up from 1.</summary>
        public int Id { get; }

        public DateTimeOffset Time { get; }

        public EventKind Kind { get; }

        public string Text { get; }
    }
}
