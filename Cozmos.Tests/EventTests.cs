using Cozmos.Api.Events;
using Cozmos.Library;
using Microsoft.Extensions.Logging.Abstractions;

namespace Cozmos.Tests
{
    [TestClass]
    public class EventTests
    {
        private readonly EventLog _events = new EventLog(NullLogger<EventLog>.Instance);

        [TestMethod]
        public void ReturnsOnlyNewEvents()
        {
            _events.Add(EventKind.Heard, "one");
            _events.Add(EventKind.Heard, "two");
            Assert.AreEqual("two", _events.GetAfter(1).Single().Text);
            Assert.IsEmpty(_events.GetAfter(2));
        }

        [TestMethod]
        public void ReturnsEverythingAfterARestart()
        {
            _events.Add(EventKind.Heard, "one");
            Assert.HasCount(1, _events.GetAfter(99));
        }

        [TestMethod]
        public void ForgetsTheOldestEvents()
        {
            for (int i = 0; i < EventLog.MaxEvents + 5; i++)
            {
                _events.Add(EventKind.Heard, i.ToString());
            }
            Assert.HasCount(EventLog.MaxEvents, _events.GetAfter(0));
            Assert.AreEqual(6, _events.GetAfter(0)[0].Id);
        }

        [TestMethod]
        public void NoticesChangesOnce()
        {
            using CozmoRobot robot = new CozmoRobot();
            using RobotWatcher watcher = new RobotWatcher(robot, _events);
            watcher.Update(new HashSet<string> { "picked up" });
            watcher.Update(new HashSet<string> { "picked up" });
            watcher.Update(new HashSet<string> { RobotWatcher.NotConnected });
            watcher.Update(new HashSet<string>());

            string[] texts = _events.GetAfter(0).Select(e => $"{e.Kind} {e.Text}").ToArray();
            CollectionAssert.AreEquivalent(
                new[] { "Started picked up", "Started not connected", "Ended picked up", "Ended not connected" }, texts);
        }
    }
}
