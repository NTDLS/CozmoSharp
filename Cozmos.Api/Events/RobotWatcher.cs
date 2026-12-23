using Cozmos.Library;

namespace Cozmos.Api.Events
{
    /// <summary>Notices when something about Cozmo changes, and adds it to the events.</summary>
    public class RobotWatcher : BackgroundService
    {
        public const string NotConnected = "not connected";

        private const int CheckIntervalMs = 100;

        private readonly CozmoRobot _robot;
        private readonly EventLog _events;
        private HashSet<string> _conditions = new HashSet<string>();

        public RobotWatcher(CozmoRobot robot, EventLog events)
        {
            _robot = robot;
            _events = events;
        }

        protected override async Task ExecuteAsync(CancellationToken stopping)
        {
            while (!stopping.IsCancellationRequested)
            {
                Update(GetConditions());
                await Task.Delay(CheckIntervalMs, stopping);
            }
        }

        /// <summary>Compares what is true now with what was true before.</summary>
        public void Update(HashSet<string> conditions)
        {
            if (conditions.Contains(NotConnected))
            {
                // We cannot know whether the rest has changed, so keep it.
                conditions.UnionWith(_conditions);
            }

            foreach (string condition in conditions.Except(_conditions))
            {
                _events.Add(EventKind.Started, condition);
            }
            foreach (string condition in _conditions.Except(conditions))
            {
                _events.Add(EventKind.Ended, condition);
            }
            _conditions = conditions;
        }

        private HashSet<string> GetConditions()
        {
            HashSet<string> conditions = new HashSet<string>();
            SensorState? sensors = _robot.Sensors;
            if (!_robot.IsConnected || sensors == null)
            {
                conditions.Add(NotConnected);
                return conditions;
            }

            foreach (Hazard hazard in _robot.GetHazards().Where(hazard => hazard != Hazard.ContactLost))
            {
                conditions.Add(HazardText.Describe(hazard));
            }
            if (sensors.IsOnCharger)
            {
                conditions.Add("on his charger");
            }
            if (_robot.IsBatteryLow)
            {
                conditions.Add("battery low");
            }
            return conditions;
        }
    }
}
