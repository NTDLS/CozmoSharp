using Cozmos.Api.Jobs;
using Cozmos.Api.Replies;
using Microsoft.AspNetCore.Mvc;

namespace Cozmos.Api.Controllers
{
    /// <summary>What all the controllers share.</summary>
    [ApiController]
    [Produces("application/json")]
    [ProducesResponseType<ErrorReply>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorReply>(StatusCodes.Status409Conflict)]
    public abstract class CozmoController : ControllerBase
    {
        protected CozmoController(CozmoActions actions)
        {
            Actions = actions;
        }

        protected CozmoActions Actions { get; }

        /// <summary>Cancelled when the caller goes away without waiting for the answer.</summary>
        protected CancellationToken CallerLeft
        {
            get { return HttpContext.RequestAborted; }
        }

        /// <summary>Waits for an action, and adds how Cozmo is afterward.</summary>
        protected async Task<ActionReply> Reply(Task<Job> action)
        {
            Job job = await action;
            return new ActionReply(job, Actions.GetStatus());
        }
    }
}
