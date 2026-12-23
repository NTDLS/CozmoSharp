using Cozmos.Api.Jobs;
using Cozmos.Api.Replies;
using Cozmos.Api.Requests;
using Cozmos.Library;
using Microsoft.AspNetCore.Mvc;

namespace Cozmos.Api.Controllers
{
    /// <summary>Everything that moves. Every move ends by itself.</summary>
    public class MovesController : CozmoController
    {
        public MovesController(CozmoActions actions)
            : base(actions)
        {
        }

        /// <summary>
        /// Drives straight at about 50 mm per second. He stops early at an edge, when picked up, or
        /// when contact is lost, but he cannot sense obstacles. If something blocks him, his tracks
        /// may slip, and then the distance is wrong.
        /// </summary>
        [HttpPost("drive")]
        public Task<ActionReply> Drive(DriveRequest request)
        {
            return Reply(Actions.Drive(request.DistanceMm, request.Background, CallerLeft));
        }

        /// <summary>Turns on the spot.</summary>
        [HttpPost("turn")]
        public Task<ActionReply> Turn(TurnRequest request)
        {
            return Reply(Actions.Turn(request.Degrees, request.Background, CallerLeft));
        }

        /// <summary>
        /// Takes photos ahead, to the left and to the right, and turns back again. Returns them as
        /// one JPEG file. The header Cozmo-Message says what happened.
        /// </summary>
        [HttpPost("scan/sides")]
        [Produces("image/jpeg", "application/json")]
        [ProducesResponseType<FileResult>(StatusCodes.Status200OK, "image/jpeg")]
        public Task<FileContentResult> ScanSides()
        {
            return Scan(false);
        }

        /// <summary>The same in a full circle, with 8 photos. This takes much longer.</summary>
        [HttpPost("scan/circle")]
        [Produces("image/jpeg", "application/json")]
        [ProducesResponseType<FileResult>(StatusCodes.Status200OK, "image/jpeg")]
        public Task<FileContentResult> ScanCircle()
        {
            return Scan(true);
        }

        private async Task<FileContentResult> Scan(bool fullCircle)
        {
            (Job job, byte[]? jpeg) = await Actions.Scan(fullCircle, CallerLeft);
            Response.Headers["Cozmo-Message"] = job.Message;
            return File(jpeg ?? throw new CozmoException(job.Message), "image/jpeg");
        }

        /// <summary>Tilts his head to an angle. His camera is in his head, so this aims it too.</summary>
        [HttpPost("head")]
        public Task<ActionReply> MoveHead(HeadRequest request)
        {
            return Reply(Actions.MoveHead(request.Degrees, CallerLeft));
        }

        /// <summary>Moves his arm to a height. When it is up, it can block his view.</summary>
        [HttpPost("arm")]
        public Task<ActionReply> MoveArm(ArmRequest request)
        {
            return Reply(Actions.MoveArm(request.HeightMm, CallerLeft));
        }

        /// <summary>
        /// A short performance of 2 to 8 seconds with his eyes, head, arm, lights and sounds.
        /// ShakeHead, HappyWiggle, Celebrate, Startled, Tantrum, LookAround, Sneak and Dizzy also use
        /// his wheels, but not while he is on his charger. FallAsleep lasts until WakeUp or
        /// another emotion or reaction.
        /// </summary>
        [HttpPost("react")]
        public Task<ActionReply> React(ReactRequest request)
        {
            return Reply(Actions.React(request.Reaction, request.Background, CallerLeft));
        }

        /// <summary>
        /// Stops his wheels, head and arm, and ends any move or reaction. This always works. It does
        /// not interrupt what he is saying.
        /// </summary>
        [HttpPost("stop")]
        public async Task<StatusReply> Stop()
        {
            await Actions.Stop();
            return Actions.GetStatus();
        }
    }
}
