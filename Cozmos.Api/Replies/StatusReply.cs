using Cozmos.Api.Events;
using Cozmos.Api.Jobs;
using Cozmos.Library;
using Cozmos.Library.Face;

namespace Cozmos.Api.Replies
{
    /// <summary>How Cozmo is right now. The sensor values are null while he is not connected.</summary>
    public class StatusReply
    {
        public StatusReply(CozmoRobot robot, JobRunner jobs, EventLog events)
        {
            SensorState? sensors = robot.IsConnected ? robot.Sensors : null;
            IsConnected = sensors != null;
            Dangers = robot.GetHazards().Select(HazardText.Describe).ToList();
            HeadingDegrees = Round(sensors?.HeadingDegrees);
            PositionXMm = Round(sensors?.PositionXMm);
            PositionYMm = Round(sensors?.PositionYMm);
            HeadDegrees = Round(sensors?.HeadAngleDegrees);
            ArmHeightMm = Round(sensors?.ArmHeightMm);
            AreWheelsMoving = sensors?.AreWheelsMoving;
            BatteryVolts = sensors == null ? null : MathF.Round(sensors.BatteryVolts, 2);
            IsBatteryLow = robot.IsBatteryLow;
            IsOnCharger = sensors?.IsOnCharger;
            IsCharging = sensors?.IsCharging;
            Emotion = robot.Emotion;
            VolumePercent = robot.VolumePercent;
            RunningJobs = jobs.GetRunning();
            LatestEventId = events.LatestId;
        }

        public bool IsConnected { get; }

        /// <summary>What keeps him from driving, such as "edge detected" or "picked up".</summary>
        public List<string> Dangers { get; }

        /// <summary>Which way he faces, from -180 to 180. Turning left makes it go up.</summary>
        public float? HeadingDegrees { get; }

        /// <summary>An estimate that drifts. It starts again from 0 when he reconnects.</summary>
        public float? PositionXMm { get; }

        /// <summary>An estimate that drifts. It starts again from 0 when he reconnects.</summary>
        public float? PositionYMm { get; }

        /// <summary>0 is level, and positive is up.</summary>
        public float? HeadDegrees { get; }

        /// <summary>From about 32 (down) to 92 (up).</summary>
        public float? ArmHeightMm { get; }

        public bool? AreWheelsMoving { get; }

        /// <summary>About 4 is full, and below 3.5 is low.</summary>
        public float? BatteryVolts { get; }

        /// <summary>True when he needs to go to his charger soon.</summary>
        public bool IsBatteryLow { get; }

        public bool? IsOnCharger { get; }

        public bool? IsCharging { get; }

        public Emotion Emotion { get; }

        public int VolumePercent { get; }

        public List<Job> RunningJobs { get; }

        /// <summary>Compare this with the last event you have seen, to know if there are new ones.</summary>
        public int LatestEventId { get; }

        private static float? Round(float? value)
        {
            return value == null ? null : MathF.Round(value.Value) + 0f;  // adding 0 turns -0 into 0
        }
    }
}
