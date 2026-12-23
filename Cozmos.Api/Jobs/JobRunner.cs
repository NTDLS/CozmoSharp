using Cozmos.Api.Events;
using Cozmos.Library;

namespace Cozmos.Api.Jobs
{
    /// <summary>
    /// Runs what Cozmo is asked to do, either while the caller waits or in the background.
    /// If a waiting caller goes away, his move is stopped.
    /// </summary>
    public class JobRunner
    {
        /// <summary>The oldest finished ones are forgotten.</summary>
        private const int MaxJobs = 50;

        /// <summary>When he refuses, he does so at once, and then the caller should hear it.</summary>
        private static readonly TimeSpan TimeToRefuse = TimeSpan.FromMilliseconds(200);

        private static readonly TimeSpan StopInterval = TimeSpan.FromMilliseconds(50);
        private static readonly TimeSpan StopTimeout = TimeSpan.FromSeconds(3);

        private readonly object _lock = new object();
        private readonly List<Job> _jobs = new List<Job>();
        private readonly EventLog _events;
        private readonly Action _stopRobot;
        private int _latestId;

        public JobRunner(CozmoRobot robot, EventLog events)
            : this(robot.Stop, events)
        {
        }

        /// <summary>Tests use a pretend stop.</summary>
        internal JobRunner(Action stopRobot, EventLog events)
        {
            _stopRobot = stopRobot;
            _events = events;
        }

        public Job? Find(int id)
        {
            lock (_lock)
            {
                return _jobs.FirstOrDefault(job => job.Id == id);
            }
        }

        public List<Job> GetRunning()
        {
            lock (_lock)
            {
                return _jobs.Where(job => job.IsRunning).ToList();
            }
        }

        /// <param name="name">For people and the LLM to read.</param>
        /// <param name="moves">True if Stop has to end it.</param>
        /// <param name="inBackground">Returns while it is still running.</param>
        /// <param name="work">Does it, and returns whether he did all of it, and what happened.</param>
        /// <param name="callerLeft">Cancelled when the caller no longer waits.</param>
        public async Task<Job> Run(
            string name, bool moves, bool inBackground, Func<(bool IsComplete, string Message)> work,
            CancellationToken callerLeft)
        {
            Job job = Add(name, moves);
            job.Work = Task.Run(() => Perform(job, inBackground, work), CancellationToken.None);

            if (inBackground)
            {
                await Task.WhenAny(job.Work, Task.Delay(TimeToRefuse, CancellationToken.None));
                if (job.Work.IsFaulted)
                {
                    await job.Work;  // throws what went wrong
                }
                return job;
            }

            try
            {
                await job.Work.WaitAsync(callerLeft);
            }
            catch (OperationCanceledException) when (moves)
            {
                await StopUntilDone(new List<Job> { job });
                throw;
            }
            return job;
        }

        /// <summary>Stops his wheels, head and arm, and waits until every move has ended.</summary>
        public Task Stop()
        {
            return StopUntilDone(GetRunning().Where(job => job.Moves).ToList());
        }

        private async Task StopUntilDone(List<Job> jobs)
        {
            // Stop more than once, in case a move was only just about to begin.
            DateTime end = DateTime.UtcNow + StopTimeout;
            _stopRobot();
            while (jobs.Any(job => job.IsRunning) && DateTime.UtcNow < end)
            {
                await Task.Delay(StopInterval);
                _stopRobot();
            }
        }

        private Job Add(string name, bool moves)
        {
            lock (_lock)
            {
                _latestId++;
                Job job = new Job(_latestId, name, moves);
                _jobs.Add(job);
                Job? oldest = _jobs.Count > MaxJobs ? _jobs.FirstOrDefault(old => !old.IsRunning) : null;
                if (oldest != null)
                {
                    _jobs.Remove(oldest);
                }
                return job;
            }
        }

        private void Perform(Job job, bool inBackground, Func<(bool IsComplete, string Message)> work)
        {
            try
            {
                (bool isComplete, string message) = work();
                job.Finish(isComplete, message);
            }
            catch (Exception exception)
            {
                job.Finish(false, exception.Message);
                throw;
            }
            finally
            {
                if (inBackground)
                {
                    _events.Add(EventKind.Finished, $"Job {job.Id}, {job.Name}: {job.Message}");
                }
            }
        }
    }
}
