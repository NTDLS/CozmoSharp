using Cozmos.Api.Events;
using Cozmos.Api.Jobs;
using Cozmos.Api.Replies;

namespace Cozmos.Api.Mcp
{
    /// <summary>
    /// Writes the short text that every tool returns: what happened, what belongs to it (such as where he is
    /// after a move), and the news since the last call. An LLM talks about whatever it reads, so with the
    /// battery in every answer, it would talk about the battery all the time.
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
            return Join(whatHappened, DescribeNewEvents());
        }

        /// <summary>For a move: also tells where he is now. While he still moves, that would be old at once.</summary>
        public async Task<string> DescribeMove(Task<Job> action)
        {
            Job job = await action;
            return job.IsRunning ? Describe(DescribeJob(job)) : DescribeMove(DescribeJob(job));
        }

        public string DescribeMove(string whatHappened)
        {
            return Join(whatHappened, DescribePlace(), DescribeNewEvents());
        }

        /// <summary>For a photo: also tells from where he took it.</summary>
        public string DescribePhoto(string whatHappened)
        {
            return Join(whatHappened, DescribeView(), DescribeNewEvents());
        }

        /// <summary>Everything about him.</summary>
        public string DescribeAll()
        {
            return Join(DescribeStatus(), DescribeNewEvents());
        }

        private static string Join(params string[] lines)
        {
            return string.Join("\n", lines.Where(line => line != ""));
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

        /// <summary>Where he is, and what matters for the next move.</summary>
        private string DescribePlace()
        {
            StatusReply status = _actions.GetStatus();
            if (!status.IsConnected)
            {
                return "Now: not connected.";
            }

            string text = $"Now: {DescribePosition(status)}.";
            if (status.IsOnCharger == true)
            {
                text += " He is on his charger.";
            }
            if (status.IsBatteryLow)
            {
                text += " His battery is low.";
            }
            return text;
        }

        private string DescribeView()
        {
            StatusReply status = _actions.GetStatus();
            return status.IsConnected ? $"Taken from: {DescribePosition(status)}, head {status.HeadDegrees} degrees." : "";
        }

        private static string DescribePosition(StatusReply status)
        {
            return $"heading {status.HeadingDegrees} degrees, position x {status.PositionXMm} y {status.PositionYMm} mm";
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
                DescribePosition(status),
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
