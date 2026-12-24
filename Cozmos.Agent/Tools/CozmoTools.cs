using Cozmos.Library;
using Cozmos.Library.Face;
using Cozmos.Library.Reactions;
using Cozmos.Library.Speech;
using Cozmos.Library.Vision;
using System.ComponentModel;
using System.Drawing;
using Icon = Cozmos.Library.Face.Icon;  // Windows also has something called Icon

namespace Cozmos.Agent.Tools
{
    /// <summary>
    /// Everything the model can do with Cozmo. Each method that returns a ToolResult is a tool, and its
    /// description is written for the model. The numbers in the descriptions must match the constants.
    /// </summary>
    public class CozmoTools
    {
        private const float MinDistanceMm = -100;
        private const float MaxDistanceMm = 500;
        private const float MaxTurnDegrees = 360;
        private const float MaxWaitSeconds = 600;
        private const int MaxSpeechLength = 500;

        /// <summary>His head and arm never stop exactly where they were told to. In degrees and millimeters.</summary>
        private const float CloseEnough = 4;

        private static readonly TimeSpan TimeToArrive = TimeSpan.FromSeconds(2);
        private static readonly TimeSpan StopInterval = TimeSpan.FromMilliseconds(50);
        private static readonly TimeSpan StopTimeout = TimeSpan.FromSeconds(3);

        private const string SpeedText =
            "Slow is the most exact, and best close to an edge or an object. Fast is for open space.";

        private const string RulerText =
            "The numbers above a photo are the degrees to give to turn, to face what is below them. The yellow lines " +
            "are where the floor is that far from your camera, so read the distance where an object touches the floor. " +
            "It is an estimate for a flat floor. Drive a little less than that, and then look again.";

        private const string ScanText =
            "Your head stays as it is, so level it first with move_head if you look up or down. ";

        private readonly CozmoRobot _robot;
        private readonly EventWatcher _watcher;

        /// <param name="robot">He doesn't have to be connected yet.</param>
        /// <param name="inbox">A message in here ends a wait early.</param>
        public CozmoTools(CozmoRobot robot, Inbox inbox)
        {
            _robot = robot;
            _watcher = new EventWatcher(robot, inbox);
        }

        // ---------------------------------------------------------------- Senses

        [Description("Your battery, your charger, what keeps you from driving, your head and arm, and where you are. The other tools " +
            "only tell what they changed. Use it before you drive or turn for the first time, to know if you are on your " +
            "charger. After that you rarely need it.")]
        public Task<ToolResult> GetStatus()
        {
            return Task.FromResult(new ToolResult(DescribeStatus()));
        }

        [Description("Takes a photo with the camera in your head, about 5 cm above the floor. You look where your " +
            "head and body point. Take one before you drive somewhere new, because you cannot sense obstacles. " +
            "In the dark, an infrared light that nobody else sees comes on by itself. Then you only see what is close, " +
            "and colors are wrong. " + RulerText)]
        public Task<ToolResult> TakePicture(CancellationToken cancel = default)
        {
            return Run(cancel, () =>
            {
                Photo photo = _robot.TakePhotoWithDirection();
                return new ToolResult($"Photo taken.\n{DescribeView()}", PhotoSheet.Draw(new List<Photo> { photo }, photo.HeadingDegrees));
            });
        }

        [Description("The quick way to look for something. Takes photos ahead, to the left and to the right, and turns " +
            "back again. You get all three in one picture, from left to right, about 145 degrees wide. " + ScanText + RulerText)]
        public Task<ToolResult> ScanSides(CancellationToken cancel = default)
        {
            return Run(cancel, () => Describe(_robot.ScanSides()));
        }

        [Description("Looks all around, which takes much longer than scan_sides. Turns in a full circle, and you get " +
            "8 photos in one picture. " + ScanText + RulerText)]
        public Task<ToolResult> ScanCircle(CancellationToken cancel = default)
        {
            return Run(cancel, () => Describe(_robot.ScanCircle()));
        }

        [Description("Pauses until something happens: a person, cat or dog comes into view, something moves in front of your camera, you are " +
            "picked up or put down, your battery gets low, or the user writes to you. This is how to guard, and how to " +
            "pass the time. First point your head and body at what you want to watch: with your head below 0 degrees you " +
            "mostly see the floor, and at 20 to 40 you see faces. You get a photo, and the names and directions of the " +
            "people, cats and dogs you recognize, so you can turn to them and greet them. Somebody who stays only counts as " +
            "new again after a minute out of view. Movement can also be a shadow, a light or a screen.")]
        public async Task<ToolResult> WaitForEvent(
            [Description("How long to wait at most, from 1 to 600. You sit completely still, so 10 to 40 looks alive.")] float seconds,
            [Description("Use false if something keeps moving that you don't care about, such as a TV. You still notice when a person, cat or dog comes.")] bool watchForMovement = true,
            CancellationToken cancel = default)
        {
            // Unlike the other tools this also works without his body, to wait until he gets it back.
            CheckRange("seconds", seconds, 1, MaxWaitSeconds);
            ToolResult result = await _watcher.WaitAsync(TimeSpan.FromSeconds(seconds), watchForMovement, cancel);
            return result.Photo == null ? result : new ToolResult($"{result.Text}\n{DescribeView()}", result.Photo);
        }

        [Description("The best way to find a person, cat or dog. You turn, up to a full circle, until you recognize one, and " +
            "then face them and look up at their face. You can't tell one person from another.")]
        public Task<ToolResult> FindVisitor(
            [Description("Who to look for. Leave it out for anybody.")] Visitor? visitor = null,
            CancellationToken cancel = default)
        {
            return Run(cancel, () => DescribeMove(_robot.FindVisitor(visitor).Message));
        }

        // ---------------------------------------------------------------- Cubes

        [Description("The best way to find one of your cubes. You level your head and turn, up to a full circle, until " +
            "you recognize a cube, and then face it. It tells how far away the cube is, and if it lies in a way that " +
            "your arm can hold. You only recognize a cube within about 300 mm, so if you find none, drive somewhere " +
            "else and try again. Further away, look for it with scan_sides.")]
        public Task<ToolResult> FindCube(
            [Description("Which cube to look for. Leave it out for any cube.")] Cube? cube = null,
            CancellationToken cancel = default)
        {
            return Run(cancel, () => DescribeMove(_robot.FindCube(cube).Message));
        }

        [Description("The only good way to pick up a cube. Do not try it with drive and move_arm. You find the cube " +
            "like find_cube does, line up, drive in while you steer by your camera, lift it, and check that you " +
            "have it. This can take a minute. You need about 200 mm of free, flat floor around the cube.")]
        public Task<ToolResult> PickUpCube(
            [Description("Which cube to pick up. Leave it out for any cube.")] Cube? cube = null,
            CancellationToken cancel = default)
        {
            return Run(cancel, () => DescribeMove(_robot.PickUpCube(cube).Message));
        }

        [Description("Lowers the cube that you hold, and then backs away 60 mm. You CANNOT sense an edge behind you.")]
        public Task<ToolResult> PutDownCube(CancellationToken cancel = default)
        {
            return Run(cancel, () => DescribeMove(_robot.PutDownCube().Message));
        }

        // ---------------------------------------------------------------- Moves

        [Description("Drives straight. You stop early at an edge in front of you, when picked up, or when contact is " +
            "lost, and then it says so. You CANNOT sense obstacles, or an edge behind you. If something blocks you, " +
            "your tracks may slip, and then the distance is wrong.")]
        public Task<ToolResult> Drive(
            [Description("Millimeters, from -100 to 500. Positive is forward, and negative is backward.")] float distanceMm,
            [Description(SpeedText)] Speed speed = Speed.Normal,
            CancellationToken cancel = default)
        {
            CheckRange("distanceMm", distanceMm, MinDistanceMm, MaxDistanceMm);
            return Run(cancel, () => DescribeMove(_robot.DriveDistance(distanceMm, speed).Message));
        }

        [Description("Turns on the spot. This is also how you look to the side.")]
        public Task<ToolResult> Turn(
            [Description("From -360 to 360. Positive is left, and negative is right.")] float degrees,
            [Description(SpeedText)] Speed speed = Speed.Normal,
            CancellationToken cancel = default)
        {
            CheckRange("degrees", degrees, -MaxTurnDegrees, MaxTurnDegrees);
            return Run(cancel, () => DescribeMove(_robot.Turn(degrees, speed).Message));
        }

        [Description("Tilts your head to an angle, which also aims your camera.")]
        public Task<ToolResult> MoveHead(
            [Description("From -25 (down) to 44.5 (up). 0 is level.")] float degrees,
            CancellationToken cancel = default)
        {
            CheckRange("degrees", degrees, CozmoRobot.MinHeadDegrees, CozmoRobot.MaxHeadDegrees);
            return Run(cancel, () =>
            {
                _robot.SetHeadAngle(degrees);
                return WaitFor("Your head", "degrees", degrees, sensors => sensors.HeadAngleDegrees);
            });
        }

        [Description("Moves your arm to a height. When it is up, it can block your camera.")]
        public Task<ToolResult> MoveArm(
            [Description("Millimeters, from 32 (down) to 92 (up).")] float heightMm,
            CancellationToken cancel = default)
        {
            CheckRange("heightMm", heightMm, CozmoRobot.MinArmHeightMm, CozmoRobot.MaxArmHeightMm);
            return Run(cancel, () =>
            {
                _robot.SetArmHeight(heightMm);
                return WaitFor("Your arm", "mm", heightMm, sensors => sensors.ArmHeightMm);
            });
        }

        // ---------------------------------------------------------------- Expressions

        [Description("A short performance of 2 to 8 seconds, with your eyes, head, arm, lights and sounds. ShakeHead, " +
            "HappyWiggle, Celebrate, Startled, Tantrum, LookAround, Sneak and Dizzy also use your wheels. " +
            "Nod means yes, and ShakeHead means no. FallAsleep lasts until WakeUp or another emotion or reaction.")]
        public Task<ToolResult> React(Reaction reaction, CancellationToken cancel = default)
        {
            return Run(cancel, () => new ToolResult(_robot.React(reaction).Message));
        }

        [Description("Changes how your eyes look. They stay that way until the next change.")]
        public Task<ToolResult> SetEmotion(Emotion emotion, CancellationToken cancel = default)
        {
            return Run(cancel, () =>
            {
                _robot.Emotion = emotion;
                return new ToolResult($"You look {emotion}.");
            });
        }

        [Description("Speaks out loud with your own voice. People in the room only hear what you say with this.")]
        public Task<ToolResult> Say(
            [Description("Plain words without emoji or formatting, at most 500 characters.")] string text,
            CancellationToken cancel = default)
        {
            CheckLength(text, MaxSpeechLength);
            return Run(cancel, () =>
            {
                _robot.Say(text);
                return new ToolResult("Said it.");
            });
        }

        [Description("Makes a short sound without words. Reactions already include one.")]
        public Task<ToolResult> PlayChirp(Chirp chirp, CancellationToken cancel = default)
        {
            return Run(cancel, () =>
            {
                _robot.PlayChirp(chirp);
                return new ToolResult("Chirped.");
            });
        }

        [Description("Shows text on your small screen, instead of your eyes. Long text scrolls by.")]
        public Task<ToolResult> ShowText(
            [Description("At most 300 characters.")] string text,
            [Description("From 1 to 60.")] float seconds = 5,
            CancellationToken cancel = default)
        {
            CheckLength(text, CozmoRobot.MaxTextLength);
            CheckRange("seconds", seconds, 1, CozmoRobot.MaxShowSeconds);
            return Run(cancel, () =>
            {
                _robot.ShowText(text, seconds);
                return new ToolResult("The text is on your screen.");
            });
        }

        [Description("Shows a symbol on your small screen, instead of your eyes.")]
        public Task<ToolResult> ShowIcon(
            Icon icon,
            [Description("From 1 to 60.")] float seconds = 5,
            CancellationToken cancel = default)
        {
            CheckRange("seconds", seconds, 1, CozmoRobot.MaxShowSeconds);
            return Run(cancel, () =>
            {
                _robot.ShowIcon(icon, seconds);
                return new ToolResult($"{icon} is on your screen.");
            });
        }

        [Description("Sets the three lights along your back.")]
        public Task<ToolResult> SetLights(
            [Description("A name such as Red, or a code such as #FF8000. Black is off.")] string color,
            LightEffect effect = LightEffect.Steady,
            CancellationToken cancel = default)
        {
            Color lightColor = ReadColor(color);
            return Run(cancel, () =>
            {
                _robot.SetBackLights(lightColor, effect);
                return new ToolResult("The lights on your back are set.");
            });
        }

        // ---------------------------------------------------------------- Emergency

        [Description("Your way out of an emergency. Stops all your motors at once and ends what you are doing, also in " +
            "agent mode, until the user writes to you again. Use it if going on is dangerous for you or somebody else, " +
            "or if something is broken that you cannot fix, such as tools that keep failing with unexpected errors. " +
            "Do NOT use it because a task is done, boring or difficult, because you were picked up, or because your " +
            "battery is low. If somebody in the room should know, use say first.")]
        public Task<ToolResult> EmergencyStop(
            [Description("What happened, what you tried, and what the user should do. The user sees this.")] string reason)
        {
            // Not with Run, because this also has to work without his body.
            _robot.Stop();
            return Task.FromResult(new ToolResult("You stopped everything.") { EmergencyReason = reason });
        }

        // ---------------------------------------------------------------- Running them

        /// <summary>
        /// Does the work in the background, so that the window stays alive.
        /// If the user stops it, Cozmo stops as well.
        /// </summary>
        private async Task<ToolResult> Run(CancellationToken cancel, Func<ToolResult> work)
        {
            if (!_robot.IsConnected)
            {
                throw new CozmoException("You are not connected to your body. Ask the user to click Connect.");
            }

            Task<ToolResult> task = Task.Run(work, CancellationToken.None);
            try
            {
                return await task.WaitAsync(cancel);
            }
            catch (OperationCanceledException) when (cancel.IsCancellationRequested)
            {
                await StopUntilDone(task);
                throw;
            }
        }

        /// <summary>Stops more than once, in case a move was only just about to begin.</summary>
        private async Task StopUntilDone(Task task)
        {
            DateTime end = DateTime.UtcNow + StopTimeout;
            do
            {
                _robot.Stop();
                await Task.WhenAny(task, Task.Delay(StopInterval));
            }
            while (!task.IsCompleted && DateTime.UtcNow < end);
        }

        /// <summary>Waits until it comes to rest, and says where it really is.</summary>
        private ToolResult WaitFor(string part, string unit, float target, Func<SensorState, float> getValue)
        {
            DateTime end = DateTime.UtcNow + TimeToArrive;
            float previous;
            float value = float.NaN;
            do
            {
                Thread.Sleep(200);  // long enough to have started moving
                SensorState sensors = _robot.Sensors ?? throw new CozmoException("Contact with your body was lost.");
                previous = value;
                value = getValue(sensors);
            }
            while (!(Math.Abs(value - previous) < 0.5f) && DateTime.UtcNow < end);

            string problem = Math.Abs(value - target) <= CloseEnough ? "" : $", and did not get to {target}. Something may block it";
            return new ToolResult($"{part} is at {Round(value)} {unit}{problem}.");
        }

        // ---------------------------------------------------------------- Describing

        // Each tool only tells what it is about. A model talks about whatever it reads, so with the battery in
        // every answer, it would talk about the battery all the time.

        private ToolResult Describe(ScanResult scan)
        {
            return new ToolResult($"{scan.Message}.\n{DescribeView()}", scan.Photos.Count == 0 ? null : scan.DrawSheet());
        }

        private ToolResult DescribeMove(string message)
        {
            SensorState? sensors = _robot.Sensors;
            return new ToolResult(sensors == null ? message : $"{message}\n{DescribePlace(sensors, _robot.IsBatteryLow)}");
        }

        private string DescribeView()
        {
            SensorState? sensors = _robot.Sensors;
            return sensors == null ? "" : DescribeView(sensors);
        }

        /// <summary>After a move: where he is now, and what matters for the next move.</summary>
        public static string DescribePlace(SensorState sensors, bool isBatteryLow)
        {
            string text = $"Now: {DescribePosition(sensors)}.";
            if (sensors.IsOnCharger)
            {
                text += " You are on your charger.";
            }
            if (isBatteryLow)
            {
                text += " Your battery is low.";
            }
            return text;
        }

        /// <summary>With a photo: from where he took it, and which way he looked.</summary>
        public static string DescribeView(SensorState sensors)
        {
            return $"Taken from: {DescribePosition(sensors)}, head {Round(sensors.HeadAngleDegrees)} degrees.";
        }

        private static string DescribePosition(SensorState sensors)
        {
            return $"heading {Round(sensors.HeadingDegrees)} degrees, " +
                $"position x {Round(sensors.PositionXMm)} y {Round(sensors.PositionYMm)} mm";
        }

        /// <summary>To a whole number, because a tiny negative one would otherwise show as "-0".</summary>
        private static int Round(float value)
        {
            return (int)MathF.Round(value);
        }

        /// <summary>Everything, for get_status.</summary>
        private string DescribeStatus()
        {
            SensorState? sensors = _robot.Sensors;
            if (!_robot.IsConnected || sensors == null)
            {
                return "Now: not connected to your body.";
            }

            List<string> facts = new List<string>
            {
                DescribePosition(sensors),
                $"head {Round(sensors.HeadAngleDegrees)} degrees",
                $"arm {Round(sensors.ArmHeightMm)} mm",
                $"battery {sensors.BatteryVolts:F2} V" + (_robot.IsBatteryLow ? " (LOW, you need your charger soon)" : "")
            };
            if (sensors.IsOnCharger)
            {
                facts.Add(sensors.IsCharging ? "charging" : "on your charger");
            }
            facts.AddRange(_robot.GetHazards().Select(hazard => $"you cannot drive: {HazardText.Describe(hazard)}"));
            return $"Now: {string.Join(", ", facts)}.";
        }

        // ---------------------------------------------------------------- Checks

        private static void CheckRange(string name, float value, float min, float max)
        {
            if (!(value >= min && value <= max))
            {
                throw new CozmoException($"{name} must be between {min} and {max}, but it was {value}.");
            }
        }

        private static void CheckLength(string text, int max)
        {
            if (string.IsNullOrWhiteSpace(text) || text.Length > max)
            {
                throw new CozmoException($"The text must have between 1 and {max} characters.");
            }
        }

        private static Color ReadColor(string text)
        {
            try
            {
                return ColorTranslator.FromHtml(text);
            }
            catch (Exception exception) when (exception is ArgumentException || exception is FormatException)
            {
                throw new CozmoException($"'{text}' is not a color. Use a name such as Red, or a code such as #FF8000.");
            }
        }
    }
}
