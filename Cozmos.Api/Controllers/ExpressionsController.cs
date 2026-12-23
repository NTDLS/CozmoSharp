using Cozmos.Api.Replies;
using Cozmos.Api.Requests;
using Microsoft.AspNetCore.Mvc;

namespace Cozmos.Api.Controllers
{
    /// <summary>His eyes, voice, screen and lights.</summary>
    public class ExpressionsController : CozmoController
    {
        private const int MaxPictureBytes = 10_000_000;

        public ExpressionsController(CozmoActions actions)
            : base(actions)
        {
        }

        /// <summary>Changes his eyes. They stay that way until the next change.</summary>
        [HttpPost("emotion")]
        public Task<ActionReply> SetEmotion(EmotionRequest request)
        {
            return Reply(Actions.SetEmotion(request.Emotion));
        }

        /// <summary>Says something out loud. If he is already talking, it waits for its turn.</summary>
        [HttpPost("say")]
        public Task<ActionReply> Say(SayRequest request)
        {
            return Reply(Actions.Say(request.Text, request.Background, CallerLeft));
        }

        /// <summary>Makes a short sound without words. Most reactions already include one.</summary>
        [HttpPost("chirp")]
        public Task<ActionReply> PlayChirp(ChirpRequest request)
        {
            return Reply(Actions.PlayChirp(request.Chirp, request.Background, CallerLeft));
        }

        /// <summary>Sets how loud his voice and chirps are.</summary>
        [HttpPost("volume")]
        public Task<ActionReply> SetVolume(VolumeRequest request)
        {
            return Reply(Actions.SetVolume(request.Percent));
        }

        /// <summary>Shows text on his small screen instead of his eyes.</summary>
        [HttpPost("show/text")]
        public Task<ActionReply> ShowText(ShowTextRequest request)
        {
            return Reply(Actions.ShowText(request.Text, request.Seconds));
        }

        /// <summary>Shows a small symbol instead of his eyes.</summary>
        [HttpPost("show/icon")]
        public Task<ActionReply> ShowIcon(ShowIconRequest request)
        {
            return Reply(Actions.ShowIcon(request.Icon, request.Seconds));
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
            return await Reply(Actions.ShowPicture(file, seconds));
        }

        /// <summary>Brings his eyes back right away.</summary>
        [HttpPost("show/eyes")]
        public Task<ActionReply> ShowEyes()
        {
            return Reply(Actions.ShowEyes());
        }

        /// <summary>Sets the three lights along his back.</summary>
        [HttpPost("lights/back")]
        public Task<ActionReply> SetBackLights(BackLightsRequest request)
        {
            return Reply(Actions.SetBackLights(request.Front, request.Middle, request.Back, request.Effect));
        }

        /// <summary>Turns the small red lights on his sides on or off. They pulse when his battery is low.</summary>
        [HttpPost("lights/side")]
        public Task<ActionReply> SetSideLights(SideLightsRequest request)
        {
            return Reply(Actions.SetSideLights(request.Left, request.Right, request.Effect));
        }
    }
}
