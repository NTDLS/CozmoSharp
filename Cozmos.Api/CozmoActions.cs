using Cozmos.Api.Events;
using Cozmos.Api.Jobs;
using Cozmos.Api.Replies;
using Cozmos.Library;
using Cozmos.Library.Face;
using Cozmos.Library.Reactions;
using Cozmos.Library.Speech;
using Cozmos.Library.Vision;
using System.Drawing;
using Icon = Cozmos.Library.Face.Icon;  // Windows also has something called Icon

namespace Cozmos.Api
{
    /// <summary>
    /// Everything Cozmo can be asked to do. The web calls and the MCP tools both use this, so
    /// the limits are the same for both. Each action returns a job that says what really happened,
    /// or throws a CozmoException if he refused. A move stops if the caller cancels.
    /// </summary>
    public class CozmoActions
    {
        public const float MinDistanceMm = -100;
        public const float MaxDistanceMm = 500;
        public const float MaxTurnDegrees = 360;
        public const int MaxSpeechLength = 500;
        public const float MaxWaitSeconds = 600;

        /// <summary>His head and arm never stop exactly where they were told to. In degrees and millimeters.</summary>
        private const float CloseEnough = 4;

        private static readonly TimeSpan TimeToArrive = TimeSpan.FromSeconds(2);

        private readonly CozmoRobot _robot;
        private readonly JobRunner _jobs;
        private readonly EventLog _events;
        private readonly ApiSettings _settings;

        public CozmoActions(CozmoRobot robot, JobRunner jobs, EventLog events, ApiSettings settings)
        {
            _robot = robot;
            _jobs = jobs;
            _events = events;
            _settings = settings;
        }

        public StatusReply GetStatus()
        {
            return new StatusReply(_robot, _jobs, _events);
        }

        /// <summary>Returns a JPEG file.</summary>
        public byte[] TakePhoto()
        {
            CheckConnected();
            return _robot.TakePhoto();
        }

        /// <summary>A photo with a scale for turning and lines on the floor for the distance.</summary>
        public byte[] TakePhotoWithRuler()
        {
            CheckConnected();
            Photo photo = _robot.TakePhotoWithDirection();
            return PhotoSheet.Draw(new List<Photo> { photo }, photo.HeadingDegrees);
        }

        /// <summary>
        /// Looks around, and returns all photos in one JPEG file. It is null if he was stopped
        /// before the first photo.
        /// </summary>
        /// <param name="fullCircle">False only looks ahead, left and right.</param>
        /// <param name="cancel">Cancelled when the caller no longer waits.</param>
        public async Task<(Job Job, byte[]? Jpeg)> Scan(bool fullCircle, CancellationToken cancel)
        {
            byte[]? jpeg = null;
            Job job = await Run(fullCircle ? "Scan all around" : "Scan both sides", true, false, cancel, () =>
            {
                ScanResult result = fullCircle ? _robot.ScanCircle() : _robot.ScanSides();
                jpeg = result.Photos.Count == 0 ? null : result.DrawSheet();
                return (result.IsComplete, result.Message);
            });
            return (job, jpeg);
        }

        /// <summary>Turns until he sees a cube, and faces it.</summary>
        /// <param name="cube">Which cube to look for, or null for any.</param>
        /// <param name="cancel">Cancelled when the caller no longer waits.</param>
        public Task<Job> FindCube(Cube? cube, CancellationToken cancel)
        {
            return Run($"Find {cube?.ToString() ?? "a cube"}", true, false, cancel, () =>
            {
                CubeSearchResult result = _robot.FindCube(cube);
                return (result.Cube != null, result.Message);
            });
        }

        /// <summary>Finds a cube and picks it up.</summary>
        /// <param name="cube">Which cube, or null for the first one that he sees.</param>
        /// <param name="cancel">Cancelled when the caller no longer waits.</param>
        public Task<Job> PickUpCube(Cube? cube, CancellationToken cancel)
        {
            return Run($"Pick up {cube?.ToString() ?? "a cube"}", true, false, cancel, () =>
            {
                CubeLiftResult result = _robot.PickUpCube(cube);
                return (result.IsComplete, result.Message);
            });
        }

        public Task<Job> PutDownCube(CancellationToken cancel)
        {
            return Run("Put down the cube", true, false, cancel, () =>
            {
                CubeLiftResult result = _robot.PutDownCube();
                return (result.IsComplete, result.Message);
            });
        }

        /// <summary>Turns until he sees a person, cat or dog, and faces them.</summary>
        /// <param name="visitor">Who to look for, or null for anybody.</param>
        /// <param name="cancel">Cancelled when the caller no longer waits.</param>
        public Task<Job> FindVisitor(Visitor? visitor, CancellationToken cancel)
        {
            return Run($"Find {visitor?.ToString() ?? "a visitor"}", true, false, cancel, () =>
            {
                VisitorSearchResult result = _robot.FindVisitor(visitor);
                return (result.Visitor != null, result.Message);
            });
        }

        /// <summary>Sits still until a person, cat or dog comes into view.</summary>
        public Task<Job> WaitForVisitor(float seconds, bool greet, bool inBackground, CancellationToken cancel)
        {
            CheckRange("The time in seconds", seconds, 1, MaxWaitSeconds);
            return Run("Wait for a visitor", true, inBackground, cancel, () =>
            {
                VisitorSearchResult result = _robot.WaitForVisitor(TimeSpan.FromSeconds(seconds), greet);
                return (result.Visitor != null, result.Message);
            });
        }

        // ---------------------------------------------------------------- Moves

        public Task<Job> Drive(float distanceMm, Speed speed, bool inBackground, CancellationToken cancel)
        {
            CheckRange("The distance", distanceMm, MinDistanceMm, MaxDistanceMm);
            return Run($"Drive {distanceMm} mm", true, inBackground, cancel, () =>
            {
                MoveResult result = _robot.DriveDistance(distanceMm, speed);
                return (result.IsComplete, result.Message);
            });
        }

        public Task<Job> Turn(float degrees, Speed speed, bool inBackground, CancellationToken cancel)
        {
            CheckRange("The angle", degrees, -MaxTurnDegrees, MaxTurnDegrees);
            return Run($"Turn {degrees} degrees", true, inBackground, cancel, () =>
            {
                MoveResult result = _robot.Turn(degrees, speed);
                return (result.IsComplete, result.Message);
            });
        }

        public Task<Job> MoveHead(float degrees, CancellationToken cancel)
        {
            CheckRange("The head angle", degrees, CozmoRobot.MinHeadDegrees, CozmoRobot.MaxHeadDegrees);
            return Run($"Head to {degrees} degrees", true, false, cancel, () =>
            {
                _robot.SetHeadAngle(degrees);
                return WaitFor("His head", "degrees", degrees, sensors => sensors.HeadAngleDegrees);
            });
        }

        public Task<Job> MoveArm(float heightMm, CancellationToken cancel)
        {
            CheckRange("The arm height", heightMm, CozmoRobot.MinArmHeightMm, CozmoRobot.MaxArmHeightMm);
            return Run($"Arm to {heightMm} mm", true, false, cancel, () =>
            {
                _robot.SetArmHeight(heightMm);
                return WaitFor("His arm", "mm", heightMm, sensors => sensors.ArmHeightMm);
            });
        }

        public Task<Job> React(Reaction reaction, bool inBackground, CancellationToken cancel)
        {
            return Run(reaction.ToString(), true, inBackground, cancel, () =>
            {
                ReactionResult result = _robot.React(reaction);
                return (result.IsComplete, result.Message);
            });
        }

        /// <summary>Ends every move. This works even while he is not connected.</summary>
        public Task Stop()
        {
            return _jobs.Stop();
        }

        // ---------------------------------------------------------------- Expressions

        public Task<Job> SetEmotion(Emotion emotion)
        {
            return Do("Emotion", () =>
            {
                _robot.Emotion = emotion;
                return $"He looks {emotion}";
            });
        }

        public Task<Job> Say(string text, bool inBackground, CancellationToken cancel)
        {
            CheckLength(text, MaxSpeechLength);
            return Run("Say", false, inBackground, cancel, () =>
            {
                _robot.Say(text);
                return DescribeSound("Said it");
            });
        }

        public Task<Job> PlayChirp(Chirp chirp, bool inBackground, CancellationToken cancel)
        {
            return Run($"Chirp {chirp}", false, inBackground, cancel, () =>
            {
                _robot.PlayChirp(chirp);
                return DescribeSound("Chirped");
            });
        }

        public Task<Job> SetVolume(int percent)
        {
            CheckRange("The volume", percent, 0, 100);
            return Do("Volume", () =>
            {
                _robot.VolumePercent = Math.Min(percent, _settings.MaxVolumePercent);
                return percent > _settings.MaxVolumePercent
                    ? $"The volume is {_robot.VolumePercent} percent, because his owner does not allow more"
                    : $"The volume is {_robot.VolumePercent} percent";
            });
        }

        public Task<Job> ShowText(string text, float seconds)
        {
            CheckLength(text, CozmoRobot.MaxTextLength);
            CheckSeconds(seconds);
            return Do("Show text", () =>
            {
                _robot.ShowText(text, seconds);
                return "The text is on his screen";
            });
        }

        public Task<Job> ShowIcon(Icon icon, float seconds)
        {
            CheckSeconds(seconds);
            return Do("Show icon", () =>
            {
                _robot.ShowIcon(icon, seconds);
                return $"{icon} is on his screen";
            });
        }

        public Task<Job> ShowPicture(Stream file, float seconds)
        {
            CheckSeconds(seconds);
            return Do("Show picture", () =>
            {
                using Image picture = ReadPicture(file);
                _robot.ShowImage(picture, seconds);
                return "The picture is on his screen";
            });
        }

        public Task<Job> ShowEyes()
        {
            return Do("Show eyes", () =>
            {
                _robot.ShowEyes();
                return "His eyes are back";
            });
        }

        /// <summary>The middle and back lights are the same as the front if they are null.</summary>
        public Task<Job> SetBackLights(string front, string? middle, string? back, LightEffect effect)
        {
            Color frontColor = ReadColor(front);
            Color middleColor = ReadColor(middle ?? front);
            Color backColor = ReadColor(back ?? front);
            return Do("Back lights", () =>
            {
                _robot.SetBackLights(frontColor, middleColor, backColor, effect);
                return "The lights on his back are set";
            });
        }

        public Task<Job> SetSideLights(bool left, bool right, LightEffect effect)
        {
            return Do("Side lights", () =>
            {
                _robot.SetSideLights(left, right, effect);
                return "The lights on his sides are set";
            });
        }

        // ---------------------------------------------------------------- Running them

        /// <summary>For something that is over right away.</summary>
        private Task<Job> Do(string name, Func<string> work)
        {
            return Run(name, false, false, CancellationToken.None, () => (true, work()));
        }

        /// <param name="name">For people and the LLM to read.</param>
        /// <param name="moves">True if Stop has to end it.</param>
        /// <param name="inBackground">Returns while it is still running.</param>
        /// <param name="cancel">Cancelled when the caller no longer waits.</param>
        /// <param name="work">Does it, and returns whether he did all of it, and what happened.</param>
        private Task<Job> Run(
            string name, bool moves, bool inBackground, CancellationToken cancel,
            Func<(bool IsComplete, string Message)> work)
        {
            CheckConnected();
            return _jobs.Run(name, moves, inBackground, work, cancel);
        }

        /// <summary>Waits until it comes to rest, and says where it really is.</summary>
        private (bool IsComplete, string Message) WaitFor(
            string part, string unit, float target, Func<SensorState, float> getValue)
        {
            DateTime end = DateTime.UtcNow + TimeToArrive;
            float previous;
            float value = float.NaN;
            do
            {
                Thread.Sleep(200);  // long enough to have started moving
                SensorState sensors = _robot.Sensors ?? throw new CozmoException("Contact with Cozmo was lost.");
                previous = value;
                value = getValue(sensors);
            }
            while (!(Math.Abs(value - previous) < 0.5f) && DateTime.UtcNow < end);

            return (Math.Abs(value - target) <= CloseEnough, $"{part} is at {value:F0} {unit}");
        }

        private (bool IsComplete, string Message) DescribeSound(string message)
        {
            return _robot.IsConnected ? (true, message) : (false, "Contact was lost, so he may not have finished");
        }

        // ---------------------------------------------------------------- Checks

        private void CheckConnected()
        {
            if (!_robot.IsConnected)
            {
                throw new CozmoException(
                    "Cozmo is not connected. Wait a little and check the status again. " +
                    "If his owner let another program use him, the owner has to connect him again.");
            }
        }

        private static void CheckSeconds(float seconds)
        {
            CheckRange("The time in seconds", seconds, 1, CozmoRobot.MaxShowSeconds);
        }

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

        private static Image ReadPicture(Stream file)
        {
            try
            {
                return Image.FromStream(file);
            }
            catch (ArgumentException)
            {
                throw new CozmoException("That is not a picture file that he can show.");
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
