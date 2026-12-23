namespace Cozmos.Library.Reactions
{
    /// <summary>Goes through the steps of a reaction, one at a time.</summary>
    public class ReactionPlayer
    {
        private const int CheckIntervalMs = 20;

        private readonly Action<ReactionStep> _perform;
        private readonly Func<ReactionStep, bool> _update;
        private readonly Func<TimeSpan> _getTime;
        private readonly Action<int> _wait;
        private volatile int _cancelCount;

        /// <param name="perform">Starts everything in a step, without waiting for it.</param>
        /// <param name="update">
        /// Called again and again during a step. Returns false if the reaction has to end, such as
        /// when there is a danger.
        /// </param>
        /// <param name="getTime">A clock that only goes forward. Tests use a pretend one.</param>
        /// <param name="wait">Waits for some milliseconds. Tests use a pretend wait.</param>
        public ReactionPlayer(
            Action<ReactionStep> perform, Func<ReactionStep, bool> update, Func<TimeSpan> getTime, Action<int> wait)
        {
            _perform = perform;
            _update = update;
            _getTime = getTime;
            _wait = wait;
        }

        /// <summary>Returns true at the end, or false as soon as something ends it early.</summary>
        public bool Play(ReactionStep[] steps)
        {
            int cancelCount = _cancelCount;
            TimeSpan nextStep = _getTime();
            foreach (ReactionStep step in steps)
            {
                if (_cancelCount != cancelCount)
                {
                    return false;
                }

                _perform(step);
                nextStep += TimeSpan.FromSeconds(step.Seconds);
                while (_getTime() < nextStep)
                {
                    if (_cancelCount != cancelCount || !_update(step))
                    {
                        return false;
                    }
                    _wait(CheckIntervalMs);
                }
            }
            return _cancelCount == cancelCount;
        }

        public void Cancel()
        {
            Interlocked.Increment(ref _cancelCount);
        }
    }
}
