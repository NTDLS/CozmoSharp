using System.Drawing;
using Cozmos.Api.Events;
using Cozmos.Api.Jobs;
using Cozmos.Api.Replies;
using Cozmos.Api.Requests;
using Cozmos.Library;
using Microsoft.AspNetCore.Mvc;

namespace Cozmos.Api.Controllers
{
    /// <summary>His eyes, voice, screen and lights.</summary>
    public class ExpressionsController : CozmoController
    {
        private const int MaxPictureBytes = 10_000_000;

        private readonly ApiSettings _settings;

        public ExpressionsController(CozmoRobot robot, JobRunner jobs, EventLog events, ApiSettings settings)
            : base(robot, jobs, events)
        {
            _settings = settings;
        }

        /// <summary>Changes his eyes. They stay that way until the next change.</summary>
        [HttpPost("emotion")]
        public Task<ActionReply> SetEmotion(EmotionRequest request)
        {
            return Do("Emotion", () =>
            {
                Robot.Emotion = request.Emotion;
                return $"He looks {request.Emotion}";
            });
        }

        /// <summary>Says something out loud. If he is already talking, it waits for its turn.</summary>
        [HttpPost("say")]
        public Task<ActionReply> Say(SayRequest request)
        {
            return Run("Say", false, request.Background, () =>
            {
                Robot.Say(request.Text);
                return DescribeSound("Said it");
            });
        }

        /// <summary>Makes a short sound without words. Most reactions already include one.</summary>
        [HttpPost("chirp")]
        public Task<ActionReply> PlayChirp(ChirpRequest request)
        {
            return Run($"Chirp {request.Chirp}", false, request.Background, () =>
            {
                Robot.PlayChirp(request.Chirp);
                return DescribeSound("Chirped");
            });
        }

        /// <summary>Sets how loud his voice and chirps are.</summary>
        [HttpPost("volume")]
        public Task<ActionReply> SetVolume(VolumeRequest request)
        {
            return Do("Volume", () =>
            {
                Robot.VolumePercent = Math.Min(request.Percent, _settings.MaxVolumePercent);
                return request.Percent > _settings.MaxVolumePercent
                    ? $"The volume is {Robot.VolumePercent} percent, because his owner does not allow more"
                    : $"The volume is {Robot.VolumePercent} percent";
            });
        }

        /// <summary>Shows text on his small screen instead of his eyes.</summary>
        [HttpPost("show/text")]
        public Task<ActionReply> ShowText(ShowTextRequest request)
        {
            return Do("Show text", () =>
            {
                Robot.ShowText(request.Text, request.Seconds);
                return "The text is on his screen";
            });
        }

        /// <summary>Shows a small symbol instead of his eyes.</summary>
        [HttpPost("show/icon")]
        public Task<ActionReply> ShowIcon(ShowIconRequest request)
        {
            return Do("Show icon", () =>
            {
                Robot.ShowIcon(request.Icon, request.Seconds);
                return $"{request.Icon} is on his screen";
            });
        }

        /// <summary>
        /// Shows a picture instead of his eyes. Send the file itself. His screen is 128 x 32, in
        /// black and white, so light lines on black work best.
        /// </summary>
        /// <param name="seconds">How long to show it, up to 60.</param>
        [HttpPost("show/picture")]
        [Consumes("image/png", "image/jpeg", "image/gif", "image/bmp")]
        [RequestSizeLimit(MaxPictureBytes)]
        public async Task<ActionReply> ShowPicture(float seconds = 5)
        {
            using MemoryStream file = new MemoryStream();
            await Request.Body.CopyToAsync(file);
            return await Do("Show picture", () =>
            {
                using Image picture = ReadPicture(file);
                Robot.ShowImage(picture, seconds);
                return "The picture is on his screen";
            });
        }

        /// <summary>Brings his eyes back right away.</summary>
        [HttpPost("show/eyes")]
        public Task<ActionReply> ShowEyes()
        {
            return Do("Show eyes", () =>
            {
                Robot.ShowEyes();
                return "His eyes are back";
            });
        }

        /// <summary>Sets the three lights along his back.</summary>
        [HttpPost("lights/back")]
        public Task<ActionReply> SetBackLights(BackLightsRequest request)
        {
            return Do("Back lights", () =>
            {
                Color front = ReadColor(request.Front);
                Color middle = ReadColor(request.Middle ?? request.Front);
                Color back = ReadColor(request.Back ?? request.Front);
                Robot.SetBackLights(front, middle, back, request.Effect);
                return "The lights on his back are set";
            });
        }

        /// <summary>Turns the small red lights on his sides on or off. They pulse when his battery is low.</summary>
        [HttpPost("lights/side")]
        public Task<ActionReply> SetSideLights(SideLightsRequest request)
        {
            return Do("Side lights", () =>
            {
                Robot.SetSideLights(request.Left, request.Right, request.Effect);
                return "The lights on his sides are set";
            });
        }

        private (bool IsComplete, string Message) DescribeSound(string message)
        {
            return Robot.IsConnected ? (true, message) : (false, "Contact was lost, so he may not have finished");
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
