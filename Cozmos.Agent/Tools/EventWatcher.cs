using Cozmos.Library;
using Cozmos.Library.Vision;

namespace Cozmos.Agent.Tools
{
    /// <summary>Waits until something happens, so that the model doesn't have to look all the time.</summary>
    public class EventWatcher
    {
        /// <summary>He may still shake a little from his last move, which looks like something moved.</summary>
        private static readonly TimeSpan TimeToSettle = TimeSpan.FromMilliseconds(700);

        private static readonly TimeSpan CheckInterval = TimeSpan.FromMilliseconds(250);

        private readonly CozmoRobot _robot;
        private readonly Inbox _inbox;

        public EventWatcher(CozmoRobot robot, Inbox inbox)
        {
            _robot = robot;
            _inbox = inbox;
        }

        /// <summary>Returns what happened, with a photo if something moved or somebody came.</summary>
        public async Task<ToolResult> WaitAsync(TimeSpan time, bool watchForMovement, CancellationToken cancel)
        {
            DateTime end = DateTime.UtcNow + time;
            List<string> before = GetConditions();
            await Task.Delay(TimeToSettle, cancel);

            MovementDetector detector = new MovementDetector();
            bool wasHeadlightOn = _robot.IsHeadlightOn;
            DateTime watchFrom = DateTime.UtcNow;
            DateTime nextLook = DateTime.UtcNow;
            string problem = "";
            byte[]? lastJpeg = null;
            while (DateTime.UtcNow < end)
            {
                if (_inbox.HasMessages)
                {
                    return new ToolResult("The user wrote to you.");
                }

                List<string> now = GetConditions();
                if (!now.SequenceEqual(before))
                {
                    return new ToolResult(DescribeChange(before, now));
                }

                if (_robot.IsHeadlightOn != wasHeadlightOn)
                {
                    // His own light changes the whole picture, so start again when it has settled.
                    wasHeadlightOn = !wasHeadlightOn;
                    detector = new MovementDetector();
                    watchFrom = DateTime.UtcNow + TimeToSettle;
                }

                if (_robot.IsConnected && problem == "" && DateTime.UtcNow >= nextLook)
                {
                    try
                    {
                        List<SeenVisitor> visitors = await Task.Run(_robot.LookForNewVisitors, cancel).WaitAsync(cancel);
                        if (visitors.Count > 0)
                        {
                            return await Task.Run(() => TakePhoto($"Somebody came into view: {string.Join(", ", visitors)}."), cancel);
                        }
                    }
                    catch (CozmoException exception)
                    {
                        // He can still notice movement, so go on without it.
                        problem = $" You could not recognize anybody: {exception.Message}";
                    }
                    nextLook = DateTime.UtcNow + CozmoRobot.VisitorInterval;
                }

                byte[]? jpeg = _robot.IsConnected ? _robot.LatestJpeg : null;
                if (watchForMovement && DateTime.UtcNow >= watchFrom && jpeg != null && jpeg != lastJpeg)
                {
                    lastJpeg = jpeg;
                    if (detector.Add(jpeg))
                    {
                        return await Task.Run(() => TakePhoto("Something moved in front of your camera."), cancel);
                    }
                }
                await Task.Delay(CheckInterval, cancel);
            }
            return new ToolResult($"{time.TotalSeconds:F0} seconds passed, and nothing happened.{problem}");
        }

        private ToolResult TakePhoto(string whatHappened)
        {
            Photo photo = _robot.TakePhotoWithDirection();
            byte[] picture = PhotoSheet.Draw(new List<Photo> { photo }, photo.HeadingDegrees);
            return new ToolResult($"{whatHappened} {DescribeVisitors(photo)}", picture);
        }

        private string DescribeVisitors(Photo photo)
        {
            try
            {
                List<SeenVisitor> visitors = _robot.GetVisitors(photo);
                return visitors.Count == 0
                    ? "In this photo you recognize no person, cat or dog, but you can miss one that is dark, blurred or only partly in it."
                    : $"In this photo you recognize {string.Join(", ", visitors)}.";
            }
            catch (CozmoException exception)
            {
                return $"This is what you see now. You could not recognize anybody: {exception.Message}";
            }
        }

        private List<string> GetConditions()
        {
            if (!_robot.IsConnected)
            {
                return new List<string> { "not connected to your body" };
            }

            List<string> conditions = _robot.GetHazards().Select(HazardText.Describe).ToList();
            if (_robot.IsBatteryLow)
            {
                conditions.Add("low on battery");
            }
            if (_robot.Sensors?.IsOnCharger == true)
            {
                conditions.Add("on your charger");
            }
            return conditions;
        }

        private static string DescribeChange(List<string> before, List<string> now)
        {
            List<string> sentences = new List<string>();
            sentences.AddRange(now.Except(before).Select(condition => $"This just began: {condition}."));
            sentences.AddRange(before.Except(now).Select(condition => $"This just ended: {condition}."));
            return string.Join(" ", sentences);
        }
    }
}
