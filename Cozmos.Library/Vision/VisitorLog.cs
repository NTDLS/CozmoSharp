namespace Cozmos.Library.Vision
{
    /// <summary>
    /// Remembers who is already there, so that he greets everybody only once. He can't tell two people
    /// apart, so a second person only counts as new when nobody was there for a while.
    /// </summary>
    public class VisitorLog
    {
        /// <summary>Who was gone for this long counts as new again.</summary>
        public static readonly TimeSpan TimeToForget = TimeSpan.FromSeconds(60);

        private readonly object _lock = new object();
        private readonly Dictionary<Visitor, TimeSpan> _lastSeen = new Dictionary<Visitor, TimeSpan>();
        private HashSet<Visitor> _lastLook = new HashSet<Visitor>();

        /// <summary>Returns who is new. One look can be wrong, so the next one has to agree.</summary>
        public List<SeenVisitor> Add(List<SeenVisitor> seen, TimeSpan now)
        {
            lock (_lock)
            {
                List<SeenVisitor> newOnes = new List<SeenVisitor>();
                foreach (SeenVisitor visitor in seen.DistinctBy(visitor => visitor.Kind))
                {
                    bool isKnown = _lastSeen.TryGetValue(visitor.Kind, out TimeSpan last) && now - last < TimeToForget;
                    if (!isKnown && !_lastLook.Contains(visitor.Kind))
                    {
                        continue;
                    }

                    _lastSeen[visitor.Kind] = now;
                    if (!isKnown)
                    {
                        newOnes.Add(visitor);
                    }
                }
                _lastLook = seen.Select(visitor => visitor.Kind).ToHashSet();
                return newOnes;
            }
        }

        /// <summary>For visitors that somebody already knows about, so they are not new anymore.</summary>
        public void Remember(List<SeenVisitor> seen, TimeSpan now)
        {
            lock (_lock)
            {
                foreach (SeenVisitor visitor in seen)
                {
                    _lastSeen[visitor.Kind] = now;
                }
            }
        }
    }
}
