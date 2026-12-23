namespace Cozmos.Library
{
    /// <summary>
    /// Watches the connection in the background. When Cozmo has been quiet for too long, it
    /// keeps trying to reconnect until that works.
    /// </summary>
    public class Reconnector
    {
        /// <summary>Shorter gaps than this usually fix themselves.</summary>
        private static readonly TimeSpan LongestSilence = TimeSpan.FromSeconds(5);

        private readonly Func<TimeSpan> _getSilence;
        private readonly Action _reconnect;
        private readonly TimeSpan _checkInterval;
        private readonly Thread _thread;
        private readonly ManualResetEventSlim _stopping = new ManualResetEventSlim();
        private volatile bool _isReconnecting;

        /// <param name="getSilence">Returns how long ago we last heard from Cozmo.</param>
        /// <param name="reconnect">Tries once. Throws a CozmoException if it does not work.</param>
        /// <param name="checkInterval">The time between checks, and between tries.</param>
        public Reconnector(Func<TimeSpan> getSilence, Action reconnect, TimeSpan checkInterval)
        {
            _getSilence = getSilence;
            _reconnect = reconnect;
            _checkInterval = checkInterval;
            _thread = new Thread(Run) { IsBackground = true, Name = "Cozmo reconnect" };
        }

        /// <summary>True from the first try until one works.</summary>
        public bool IsReconnecting
        {
            get { return _isReconnecting; }
        }

        public void Start()
        {
            _thread.Start();
        }

        /// <summary>If it is in the middle of a try, this waits for that try to end.</summary>
        public void Stop()
        {
            _stopping.Set();
            _thread.Join();
        }

        private void Run()
        {
            while (!_stopping.Wait(_checkInterval))
            {
                if (!_isReconnecting && _getSilence() < LongestSilence)
                {
                    continue;
                }

                _isReconnecting = true;
                try
                {
                    _reconnect();
                    _isReconnecting = false;
                }
                catch (CozmoException)
                {
                    // Not yet. Try again after the next wait.
                }
            }
        }
    }
}
