using Cozmos.Api.Events;
using Cozmos.Api.Jobs;
using Cozmos.Library;
using Cozmos.Library.Face;
using Cozmos.Library.Reactions;
using Cozmos.Library.Speech;
using Cozmos.Library.Vision;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Icon = Cozmos.Library.Face.Icon;  // the MCP package also has something called Icon

namespace Cozmos.Api.Mcp
{
    /// <summary>
    /// The tools that the LLM gets. The descriptions are written for the LLM, since it decides
    /// from them what to call. CozmoActions does the work.
    /// </summary>
    [McpServerToolType]
    public class CozmoTools
    {
        private const string BackgroundText =
            "True returns at once, while he is still busy. False returns when he is done.";

        private const string SpeedText =
            "Slow is the most exact, and best close to an edge or an object. Fast is for open space.";

        private const string RulerText =
            "The numbers above a photo are the degrees to give to turn, to face what is below them. The yellow lines " +
            "are where the floor is that far from his camera, so read the distance where an object touches the floor. " +
            "It is an estimate for a flat floor. Drive a little less than that, and then look again.";

        private const string ScanText =
            "His head stays as it is, so level it first with move_head if he looks up or down. ";

        private readonly CozmoActions _actions;
        private readonly EventLog _events;
        private readonly ToolText _text;

        public CozmoTools(CozmoActions actions, EventLog events, ToolText text)
        {
            _actions = actions;
            _events = events;
            _text = text;
        }

        // ---------------------------------------------------------------- Senses

        [McpServerTool(Name = "get_status", ReadOnly = true)]
        [Description("How Cozmo is right now: his battery, his charger, what keeps him from driving, his head and arm, " +
            "where he is, and what he is still busy with. The other tools only tell what they changed. Use it before he " +
            "drives or turns for the first time, to know if he is on his charger. After that you rarely need it.")]
        public string GetStatus()
        {
            return _text.DescribeAll();
        }

        [McpServerTool(Name = "get_events", ReadOnly = true)]
        [Description("Earlier events, oldest first: words that somebody said to him (Heard), dangers, lost " +
            "contact, his charger, a low battery and finished jobs. New ones come with every tool by themselves.")]
        public string GetEvents(
            [Description("How many, from 1 to 500.")][Range(1, EventLog.MaxEvents)] int count = 20)
        {
            List<CozmoEvent> events = _events.GetAfter(0).TakeLast(count).ToList();
            return events.Count == 0 ? "Nothing has happened yet." : string.Join("\n", events.Select(ToolText.DescribeEvent));
        }

        [McpServerTool(Name = "take_picture", ReadOnly = true)]
        [Description("Takes a photo with the camera in his head, about 5 cm above the floor. He looks where his " +
            "head and body point. Take one before you drive somewhere new, because he cannot sense obstacles. " +
            "In the dark, his infrared light comes on by itself. People can't see it. Then he only sees what is close, " +
            "and colors are wrong. " + RulerText)]
        public Task<CallToolResult> TakePicture()
        {
            return AnswerWithPicture(() =>
            {
                byte[] jpeg = _actions.TakePhotoWithRuler();
                return Task.FromResult<(string, byte[]?)>(($"Photo taken at {DateTime.Now:HH:mm:ss}.", jpeg));
            });
        }

        [McpServerTool(Name = "scan_sides")]
        [Description("The quick way to look for something. Takes photos ahead, to the left and to the right, and turns " +
            "back again. You get all three in one picture, from left to right, about 145 degrees wide. " + ScanText + RulerText)]
        public Task<CallToolResult> ScanSides(CancellationToken cancel = default)
        {
            return Scan(false, cancel);
        }

        [McpServerTool(Name = "scan_circle")]
        [Description("Looks all around, which takes much longer than scan_sides. Turns in a full circle, and you get " +
            "8 photos in one picture. " + ScanText + RulerText)]
        public Task<CallToolResult> ScanCircle(CancellationToken cancel = default)
        {
            return Scan(true, cancel);
        }

        [McpServerTool(Name = "find_visitor")]
        [Description("The best way to find a person, cat or dog. He turns, up to a full circle, until he recognizes one, and " +
            "then faces them and looks up at their face. He can't tell one person from another.")]
        public Task<CallToolResult> FindVisitor(
            [Description("Who to look for. Leave it out for anybody.")] Visitor? visitor = null,
            CancellationToken cancel = default)
        {
            return Answer(() => _text.DescribeMove(_actions.FindVisitor(visitor, cancel)));
        }

        [McpServerTool(Name = "wait_for_visitor")]
        [Description("Sits still until a person, cat or dog comes into view, and says who and in which direction. This is " +
            "how he guards and greets. First point his head and body at what he should watch: with his head below 0 " +
            "degrees he mostly sees the floor, and at 20 to 40 he sees faces. Somebody who stays only counts as new " +
            "again after a minute out of view. No other move can start while he waits, but stop ends it.")]
        public Task<CallToolResult> WaitForVisitor(
            [Description("How long to wait at most, from 1 to 600.")]
            [Range(1, CozmoActions.MaxWaitSeconds)] float seconds = 60,
            [Description("True turns to the visitor and does the Greet reaction right away. On his charger he doesn't turn.")] bool greet = false,
            [Description(BackgroundText)] bool background = false,
            CancellationToken cancel = default)
        {
            return Answer(() => _text.DescribeMove(_actions.WaitForVisitor(seconds, greet, background, cancel)));
        }

        [McpServerTool(Name = "find_cube")]
        [Description("The best way to find one of his cubes. He levels his head and turns, up to a full circle, until " +
            "he recognizes a cube, and then faces it and says how far away it is, " +
            "and if it lies in a way that his arm can hold. He only recognizes a cube within about " +
            "300 mm, so if he finds none, drive somewhere else and try again. Further away, look for it with scan_sides.")]
        public Task<CallToolResult> FindCube(
            [Description("Which cube to look for. Leave it out for any cube.")] Cube? cube = null,
            CancellationToken cancel = default)
        {
            return Answer(() => _text.DescribeMove(_actions.FindCube(cube, cancel)));
        }

        [McpServerTool(Name = "pick_up_cube")]
        [Description("The only good way to pick up a cube. Do not try it with drive and move_arm. He finds the cube " +
            "like find_cube does, lines up, drives in while he steers by his camera, lifts it, and checks that he " +
            "has it. This can take a minute. He needs about 200 mm of free, flat floor around the cube.")]
        public Task<CallToolResult> PickUpCube(
            [Description("Which cube to pick up. Leave it out for any cube.")] Cube? cube = null,
            CancellationToken cancel = default)
        {
            return Answer(() => _text.DescribeMove(_actions.PickUpCube(cube, cancel)));
        }

        [McpServerTool(Name = "put_down_cube")]
        [Description("Lowers the cube that he holds, and then backs away 60 mm. He CANNOT sense an edge behind him.")]
        public Task<CallToolResult> PutDownCube(CancellationToken cancel = default)
        {
            return Answer(() => _text.DescribeMove(_actions.PutDownCube(cancel)));
        }

        private Task<CallToolResult> Scan(bool fullCircle, CancellationToken cancel)
        {
            return AnswerWithPicture(async () =>
            {
                (Job job, byte[]? jpeg) = await _actions.Scan(fullCircle, cancel);
                return (ToolText.DescribeJob(job), jpeg);
            });
        }

        // ---------------------------------------------------------------- Moves

        [McpServerTool(Name = "drive")]
        [Description("Drives straight. He stops early at an edge in front of him, when " +
            "picked up, or when contact is lost, and says so. He CANNOT sense obstacles, or an edge behind him. " +
            "If something blocks him, his tracks may slip, and then the distance is wrong.")]
        public Task<CallToolResult> Drive(
            [Description("Millimeters, from -100 to 500. Positive is forward, and negative is backward.")]
            [Range(CozmoActions.MinDistanceMm, CozmoActions.MaxDistanceMm)] float distanceMm,
            [Description(SpeedText)] Speed speed = Speed.Normal,
            [Description(BackgroundText)] bool background = false,
            CancellationToken cancel = default)
        {
            return Answer(() => _text.DescribeMove(_actions.Drive(distanceMm, speed, background, cancel)));
        }

        [McpServerTool(Name = "turn")]
        [Description("Turns on the spot. This is also how he looks to the side.")]
        public Task<CallToolResult> Turn(
            [Description("From -360 to 360. Positive is left, and negative is right.")]
            [Range(-CozmoActions.MaxTurnDegrees, CozmoActions.MaxTurnDegrees)] float degrees,
            [Description(SpeedText)] Speed speed = Speed.Normal,
            [Description(BackgroundText)] bool background = false,
            CancellationToken cancel = default)
        {
            return Answer(() => _text.DescribeMove(_actions.Turn(degrees, speed, background, cancel)));
        }

        [McpServerTool(Name = "move_head", Idempotent = true)]
        [Description("Tilts his head to an angle, which also aims his camera.")]
        public Task<CallToolResult> MoveHead(
            [Description("From -25 (down) to 44.5 (up). 0 is level.")]
            [Range(CozmoRobot.MinHeadDegrees, CozmoRobot.MaxHeadDegrees)] float degrees,
            CancellationToken cancel = default)
        {
            return Answer(() => _text.Describe(_actions.MoveHead(degrees, cancel)));
        }

        [McpServerTool(Name = "move_arm", Idempotent = true)]
        [Description("Moves his arm to a height. When it is up, it can block his camera.")]
        public Task<CallToolResult> MoveArm(
            [Description("Millimeters, from 32 (down) to 92 (up).")]
            [Range(CozmoRobot.MinArmHeightMm, CozmoRobot.MaxArmHeightMm)] float heightMm,
            CancellationToken cancel = default)
        {
            return Answer(() => _text.Describe(_actions.MoveArm(heightMm, cancel)));
        }

        [McpServerTool(Name = "react")]
        [Description("A short performance of 2 to 8 seconds, with his eyes, head, arm, lights and sounds. ShakeHead, " +
            "HappyWiggle, Celebrate, Startled, Tantrum, LookAround, Sneak and Dizzy also use his wheels. " +
            "Nod means yes, and ShakeHead means no. FallAsleep lasts until WakeUp or another emotion or reaction.")]
        public Task<CallToolResult> React(
            Reaction reaction,
            [Description(BackgroundText)] bool background = false,
            CancellationToken cancel = default)
        {
            return Answer(() => _text.Describe(_actions.React(reaction, background, cancel)));
        }

        [McpServerTool(Name = "stop", Idempotent = true)]
        [Description("Stops his wheels, head and arm, and ends any move or reaction. This always works.")]
        public async Task<string> Stop()
        {
            await _actions.Stop();
            return _text.DescribeMove("Stopped.");
        }

        // ---------------------------------------------------------------- Expressions

        [McpServerTool(Name = "set_emotion", Idempotent = true)]
        [Description("Changes how his eyes look. They stay that way until the next change.")]
        public Task<CallToolResult> SetEmotion(Emotion emotion)
        {
            return Answer(() => _text.Describe(_actions.SetEmotion(emotion)));
        }

        [McpServerTool(Name = "say")]
        [Description("Makes a sound: a chirp, spoken words, or both. The chirp comes first. If he is already " +
            "talking, it waits for its turn. Give at least one of text, chirp and volumePercent.")]
        public Task<CallToolResult> Say(
            [Description("Plain words to speak out loud, without emoji or formatting.")]
            [StringLength(CozmoActions.MaxSpeechLength)] string? text = null,
            [Description("A short sound without words. Reactions already include one.")] Chirp? chirp = null,
            [Description("From 0 to 100: how loud he is from now on. His owner may have set a lower limit.")]
            [Range(0, 100)] int? volumePercent = null,
            [Description(BackgroundText)] bool background = false,
            CancellationToken cancel = default)
        {
            return Answer(() => SayAll(text, chirp, volumePercent, background, cancel));
        }

        private async Task<string> SayAll(string? text, Chirp? chirp, int? volumePercent, bool background, CancellationToken cancel)
        {
            if (text == null && chirp == null && volumePercent == null)
            {
                throw new CozmoException("Give at least one of text, chirp and volumePercent.");
            }

            List<string> results = new List<string>();
            if (volumePercent != null)
            {
                results.Add(ToolText.DescribeJob(await _actions.SetVolume(volumePercent.Value)));
            }
            if (chirp != null)
            {
                // Words that follow would otherwise overtake it.
                results.Add(ToolText.DescribeJob(await _actions.PlayChirp(chirp.Value, background && text == null, cancel)));
            }
            if (text != null)
            {
                results.Add(ToolText.DescribeJob(await _actions.Say(text, background, cancel)));
            }
            return _text.Describe(string.Join(" ", results));
        }

        [McpServerTool(Name = "show", Idempotent = true)]
        [Description("Shows text or a symbol on his small screen, instead of his eyes. Without either, his eyes come " +
            "back right away.")]
        public Task<CallToolResult> Show(
            [Description("Long text scrolls by.")][StringLength(CozmoRobot.MaxTextLength)] string? text = null,
            Icon? icon = null,
            [Description("From 1 to 60.")][Range(1, CozmoRobot.MaxShowSeconds)] float seconds = 5)
        {
            return Answer(() => ShowOnScreen(text, icon, seconds));
        }

        private Task<string> ShowOnScreen(string? text, Icon? icon, float seconds)
        {
            if (text != null && icon != null)
            {
                throw new CozmoException("His screen can show text or an icon, but not both.");
            }
            if (text != null)
            {
                return _text.Describe(_actions.ShowText(text, seconds));
            }
            return _text.Describe(icon != null ? _actions.ShowIcon(icon.Value, seconds) : _actions.ShowEyes());
        }

        [McpServerTool(Name = "set_lights", Idempotent = true)]
        [Description("Sets the three lights along his back. A color is a name such as Red, or a code such as #FF8000. " +
            "Black is off.")]
        public Task<CallToolResult> SetLights(
            string front,
            [Description("The same as the front if left out.")] string? middle = null,
            [Description("The same as the front if left out.")] string? back = null,
            LightEffect effect = LightEffect.Steady,
            [Description("Turns the small red lights on both sides on or off. They stay as they are if left out.")]
            bool? sides = null)
        {
            return Answer(() => SetAllLights(front, middle, back, effect, sides));
        }

        private async Task<string> SetAllLights(string front, string? middle, string? back, LightEffect effect, bool? sides)
        {
            string text = (await _actions.SetBackLights(front, middle, back, effect)).Message + ".";
            if (sides != null)
            {
                text += " " + (await _actions.SetSideLights(sides.Value, sides.Value, effect)).Message + ".";
            }
            return _text.Describe(text);
        }

        // ---------------------------------------------------------------- Answers

        /// <summary>
        /// Turns a refusal into an error that the LLM can read. If the exception left our code
        /// instead, Visual Studio would pause the whole program each time.
        /// </summary>
        private static async Task<CallToolResult> Answer(Func<Task<string>> action)
        {
            try
            {
                return CreateResult(await action());
            }
            catch (CozmoException exception)
            {
                return ToolCalls.CreateError(exception.Message);
            }
        }

        /// <summary>The same for a text with a picture. The picture can be null.</summary>
        private async Task<CallToolResult> AnswerWithPicture(Func<Task<(string Text, byte[]? Jpeg)>> action)
        {
            try
            {
                (string text, byte[]? jpeg) = await action();
                CallToolResult result = CreateResult(_text.DescribePhoto(text));
                if (jpeg != null)
                {
                    result.Content.Add(ImageContentBlock.FromBytes(jpeg, "image/jpeg"));
                }
                return result;
            }
            catch (CozmoException exception)
            {
                return ToolCalls.CreateError(exception.Message);
            }
        }

        private static CallToolResult CreateResult(string text)
        {
            return new CallToolResult { Content = new List<ContentBlock> { new TextContentBlock { Text = text } } };
        }
    }
}
