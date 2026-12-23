namespace Cozmos.Api.Events
{
    /// <summary>
    /// Remembers what happened, so that the LLM can catch up later. Several threads use it.
    /// </summary>
    public class EventLog
    {
        /// <summary>The oldest ones are forgotten.</summary>
        public const int MaxEvents = 500;

        private readonly object _lock = new object();
        private readonly List<CozmoEvent> _events = new List<CozmoEvent>();
        private readonly ILogger<EventLog> _logger;
        private int _latestId;

        public EventLog(ILogger<EventLog> logger)
        {
            _logger = logger;
        }

        public int LatestId
        {
            get
            {
                lock (_lock)
                {
                    return _latestId;
                }
            }
        }

        public void Add(EventKind kind, string text)
        {
            lock (_lock)
            {
                _latestId++;
                _events.Add(new CozmoEvent(_latestId, DateTimeOffset.Now, kind, text));
                if (_events.Count > MaxEvents)
                {
                    _events.RemoveAt(0);
                }
            }
            _logger.LogInformation("{Time:HH:mm:ss} {Kind}: {Text}", DateTime.Now, kind, text);
        }

        /// <summary>
        /// Returns the events with a higher id, oldest first. An id that does not exist yet comes
        /// from before a restart, so then it returns everything.
        /// </summary>
        public List<CozmoEvent> GetAfter(int id)
        {
            lock (_lock)
            {
                return _events.Where(e => id > _latestId || e.Id > id).ToList();
            }
        }
    }
}
