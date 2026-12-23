using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Cozmos.Api.Events;
using Cozmos.Library;
using Cozmos.Library.Face;
using Cozmos.Library.Reactions;
using Cozmos.Library.Speech;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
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
        [Description("How Cozmo is right now, and what happened since your last call. Every other tool " +
            "also returns this, so only use it to check on him.")]
        public string GetStatus()
        {
            return _text.Describe("");
        }

        [McpServerTool(Name = "get_events", ReadOnly = true)]
        [Description("Earlier events, oldest first: words that somebody said to him (Heard), dangers, lost " +
            "contact, his charger, a low battery and finished jobs. New ones come with every tool by themselves.")]
        public string GetEvents([Range(1, EventLog.MaxEvents)] int count = 20)
        {
            List<CozmoEvent> events = _events.GetAfter(0).TakeLast(count).ToList();
            return events.Count == 0 ? "Nothing has happened yet." : string.Join("\n", events.Select(ToolText.DescribeEvent));
        }

        [McpServerTool(Name = "take_picture", ReadOnly = true)]
        [Description("Takes a photo with the camera in his head, about 5 cm above the floor. He looks where his " +
            "head and body point. Take one before you drive somewhere new, because he cannot sense obstacles. " +
            "In a dark room the photo is black.")]
        public List<ContentBlock> TakePicture()
        {
            byte[] jpeg = _actions.TakePhoto();
            return new List<ContentBlock>
            {
                new TextContentBlock { Text = _text.Describe($"Photo taken at {DateTime.Now:HH:mm:ss}.") },
                ImageContentBlock.FromBytes(jpeg, "image/jpeg")
            };
        }

        // ---------------------------------------------------------------- Moves

        [McpServerTool(Name = "drive")]
        [Description("Drives straight, at about 50 mm per second. He stops early at an edge in front of him, when " +
            "picked up, or when contact is lost, and says so. He CANNOT sense obstacles, or an edge behind him. " +
            "If something blocks him, his tracks may slip, and then the distance is wrong.")]
        public Task<string> Drive(
            [Description("Millimeters. Positive is forward, and negative is backward.")]
            [Range(CozmoActions.MinDistanceMm, CozmoActions.MaxDistanceMm)] float distanceMm,
            [Description(BackgroundText)] bool background = false,
            CancellationToken cancel = default)
        {
            return _text.Describe(_actions.Drive(distanceMm, background, cancel));
        }

        [McpServerTool(Name = "turn")]
        [Description("Turns on the spot. This is also how he looks to the side.")]
        public Task<string> Turn(
            [Description("Positive is left, and negative is right.")]
            [Range(-CozmoActions.MaxTurnDegrees, CozmoActions.MaxTurnDegrees)] float degrees,
            [Description(BackgroundText)] bool background = false,
            CancellationToken cancel = default)
        {
            return _text.Describe(_actions.Turn(degrees, background, cancel));
        }

        [McpServerTool(Name = "move_head", Idempotent = true)]
        [Description("Tilts his head to an angle, which also aims his camera.")]
        public Task<string> MoveHead(
            [Description("0 is level, and positive is up.")]
            [Range(CozmoRobot.MinHeadDegrees, CozmoRobot.MaxHeadDegrees)] float degrees,
            CancellationToken cancel = default)
        {
            return _text.Describe(_actions.MoveHead(degrees, cancel));
        }

        [McpServerTool(Name = "move_arm", Idempotent = true)]
        [Description("Moves his arm to a height. When it is up, it can block his camera.")]
        public Task<string> MoveArm(
            [Description("Millimeters. 32 is down, and 92 is up.")]
            [Range(CozmoRobot.MinArmHeightMm, CozmoRobot.MaxArmHeightMm)] float heightMm,
            CancellationToken cancel = default)
        {
            return _text.Describe(_actions.MoveArm(heightMm, cancel));
        }

        [McpServerTool(Name = "react")]
        [Description("A short performance of 2 to 8 seconds, with his eyes, head, arm, lights and sounds. ShakeHead, " +
            "HappyWiggle, Celebrate, Startled, Tantrum, LookAround, Sneak and Dizzy also use his wheels. " +
            "Nod means yes, and ShakeHead means no. FallAsleep lasts until WakeUp or another emotion or reaction.")]
        public Task<string> React(
            Reaction reaction,
            [Description(BackgroundText)] bool background = false,
            CancellationToken cancel = default)
        {
            return _text.Describe(_actions.React(reaction, background, cancel));
        }

        [McpServerTool(Name = "stop", Idempotent = true)]
        [Description("Stops his wheels, head and arm, and ends any move or reaction. This always works.")]
        public async Task<string> Stop()
        {
            await _actions.Stop();
            return _text.Describe("Stopped.");
        }

        // ---------------------------------------------------------------- Expressions

        [McpServerTool(Name = "set_emotion", Idempotent = true)]
        [Description("Changes how his eyes look. They stay that way until the next change.")]
        public Task<string> SetEmotion(Emotion emotion)
        {
            return _text.Describe(_actions.SetEmotion(emotion));
        }

        [McpServerTool(Name = "say")]
        [Description("Makes a sound: a chirp, spoken words, or both. The chirp comes first. If he is already " +
            "talking, it waits for its turn. Give at least one of text, chirp and volumePercent.")]
        public async Task<string> Say(
            [Description("Plain words to speak out loud, without emoji or formatting.")]
            [StringLength(CozmoActions.MaxSpeechLength)] string? text = null,
            [Description("A short sound without words. Reactions already include one.")] Chirp? chirp = null,
            [Description("How loud he is from now on. His owner may have set a lower limit.")]
            [Range(0, 100)] int? volumePercent = null,
            [Description(BackgroundText)] bool background = false,
            CancellationToken cancel = default)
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
        public Task<string> Show(
            [Description("Long text scrolls by.")] [StringLength(CozmoRobot.MaxTextLength)] string? text = null,
            Icon? icon = null,
            [Range(1, CozmoRobot.MaxShowSeconds)] float seconds = 5)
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
        public async Task<string> SetLights(
            string front,
            [Description("The same as the front if left out.")] string? middle = null,
            [Description("The same as the front if left out.")] string? back = null,
            LightEffect effect = LightEffect.Steady,
            [Description("Turns the small red lights on both sides on or off. They stay as they are if left out.")]
            bool? sides = null)
        {
            string text = (await _actions.SetBackLights(front, middle, back, effect)).Message + ".";
            if (sides != null)
            {
                text += " " + (await _actions.SetSideLights(sides.Value, sides.Value, effect)).Message + ".";
            }
            return _text.Describe(text);
        }
    }
}
