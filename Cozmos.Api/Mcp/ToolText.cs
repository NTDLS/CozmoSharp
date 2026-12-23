using Cozmos.Api.Events;
using Cozmos.Api.Jobs;
using Cozmos.Api.Replies;

namespace Cozmos.Api.Mcp
{
    /// <summary>
    /// Writes the short text that every tool returns: what happened, how he is now, and what
    /// else happened since the last call. This is all that the LLM knows about him.
    /// </summary>
    public class ToolText
    {
        /// <summary>After a long break there can be many, and most would no longer matter.</summary>
        private const int MaxNewEvents = 10;

        private readonly CozmoActions _actions;
        private readonly EventLog _events;
        private readonly object _lock = new object();
        private int _lastSeenId;

        public ToolText(CozmoActions actions, EventLog events)
        {
            _actions = actions;
            _events = events;
        }

        public async Task<string> Describe(Task<Job> action)
        {
            return Describe(DescribeJob(await action));
        }

        public string Describe(string whatHappened)
        {
            return string.Join("\n", new[] { whatHappened, DescribeStatus(), DescribeNewEvents() }
                .Where(line => line != ""));
        }

        public static string DescribeEvent(CozmoEvent e)
        {
            return $"{e.Time:HH:mm:ss} {e.Kind}: {e.Text}";
        }

        public static string DescribeJob(Job job)
        {
            return job.IsRunning
                ? $"{job.Name}: started as job {job.Id}. An event says when it is finished."
                : $"{job.Name}: {job.Message}.";
        }

        private string DescribeStatus()
        {
            StatusReply status = _actions.GetStatus();
            if (!status.IsConnected)
            {
                return "Now: not connected.";
            }

            List<string> facts = new List<string>
            {
                $"heading {status.HeadingDegrees} degrees",
                $"position x {status.PositionXMm} y {status.PositionYMm} mm",
                $"head {status.HeadDegrees} degrees",
                $"arm {status.ArmHeightMm} mm",
                $"looks {status.Emotion}",
                $"battery {status.BatteryVolts} V" + (status.IsBatteryLow ? " (LOW, he needs his charger soon)" : "")
            };
            if (status.IsOnCharger == true)
            {
                facts.Add(status.IsCharging == true ? "charging" : "on his charger");
            }
            facts.AddRange(status.Dangers.Select(danger => $"cannot drive: {danger}"));
            facts.AddRange(status.RunningJobs.Select(job => $"still busy with job {job.Id}, {job.Name}"));
            return $"Now: {string.Join(", ", facts)}.";
        }

        private string DescribeNewEvents()
        {
            List<CozmoEvent> events;
            lock (_lock)
            {
                events = _events.GetAfter(_lastSeenId);
                _lastSeenId = events.Count == 0 ? _lastSeenId : events[^1].Id;
            }
            if (events.Count == 0)
            {
                return "";
            }

            string older = events.Count > MaxNewEvents
                ? $"\n({events.Count - MaxNewEvents} older ones: use get_events)"
                : "";
            return "Since the last call:" + older + "\n" +
                string.Join("\n", events.TakeLast(MaxNewEvents).Select(DescribeEvent));
        }
    }
}
