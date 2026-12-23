using Cozmos.Api.Events;
using Cozmos.Api.Jobs;
using Cozmos.Library;
using Microsoft.Extensions.Logging.Abstractions;

namespace Cozmos.Tests
{
    [TestClass]
    public class JobRunnerTests
    {
        private readonly EventLog _events = new EventLog(NullLogger<EventLog>.Instance);
        private readonly ManualResetEventSlim _stopped = new ManualResetEventSlim();
        private readonly JobRunner _jobs;

        public JobRunnerTests()
        {
            _jobs = new JobRunner(_stopped.Set, _events);
        }

        [TestMethod]
        public async Task WaitsAndReturnsWhatHappened()
        {
            Job job = await _jobs.Run("Drive", true, false, () => (false, "Moved 32 mm"), CancellationToken.None);
            Assert.IsFalse(job.IsRunning);
            Assert.IsFalse(job.IsComplete);
            Assert.AreEqual("Moved 32 mm", job.Message);
            Assert.IsEmpty(_events.GetAfter(0));
        }

        [TestMethod]
        public async Task RunsInTheBackgroundUntilStop()
        {
            Job job = await _jobs.Run("Drive", true, true, MoveUntilStopped, CancellationToken.None);
            Assert.IsTrue(job.IsRunning);
            Assert.AreSame(job, _jobs.Find(job.Id));
            Assert.HasCount(1, _jobs.GetRunning());

            await _jobs.Stop();
            Assert.IsFalse(job.IsRunning);
            Assert.IsEmpty(_jobs.GetRunning());
            await job.Work;
            Assert.AreEqual("Job 1, Drive: Told to stop", _events.GetAfter(0).Single().Text);
        }

        [TestMethod]
        public async Task StopsWhenTheCallerLeaves()
        {
            using CancellationTokenSource caller = new CancellationTokenSource(100);
            await Assert.ThrowsAsync<OperationCanceledException>(
                () => _jobs.Run("Drive", true, false, MoveUntilStopped, caller.Token));
            Assert.IsTrue(_stopped.IsSet);
            Assert.IsEmpty(_jobs.GetRunning());
        }

        [TestMethod]
        public async Task DoesNotStopHimWhenSomeoneLeavesDuringSpeech()
        {
            using CancellationTokenSource caller = new CancellationTokenSource();
            using ManualResetEventSlim isSaid = new ManualResetEventSlim();
            Task<Job> speech = _jobs.Run("Say", false, false, () =>
            {
                isSaid.Wait();
                return (true, "Said it");
            }, caller.Token);

            caller.Cancel();
            await Assert.ThrowsAsync<OperationCanceledException>(() => speech);
            Assert.IsFalse(_stopped.IsSet);
            Assert.HasCount(1, _jobs.GetRunning());

            isSaid.Set();
            await _jobs.Find(1)!.Work;
            Assert.AreEqual("Said it", _jobs.Find(1)!.Message);
        }

        [TestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public async Task ReportsARefusal(bool inBackground)
        {
            await Assert.ThrowsAsync<CozmoException>(() => _jobs.Run(
                "Drive", true, inBackground, () => throw new CozmoException("Busy"), CancellationToken.None));
            Assert.AreEqual("Busy", _jobs.Find(1)!.Message);
            Assert.IsFalse(_jobs.Find(1)!.IsRunning);
        }

        [TestMethod]
        public async Task ForgetsOldJobs()
        {
            for (int i = 0; i < 60; i++)
            {
                await _jobs.Run("Head", true, false, () => (true, ""), CancellationToken.None);
            }
            Assert.IsNull(_jobs.Find(1));
            Assert.IsNotNull(_jobs.Find(60));
        }

        private (bool, string) MoveUntilStopped()
        {
            return _stopped.Wait(5000) ? (false, "Told to stop") : (true, "Never stopped");
        }
    }
}
