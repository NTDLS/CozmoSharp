using Cozmos.Api.Events;
using Cozmos.Api.Jobs;
using Cozmos.Api.Replies;
using Cozmos.Library;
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
        protected CozmoController(CozmoRobot robot, JobRunner jobs, EventLog events)
        {
            Robot = robot;
            Jobs = jobs;
            Events = events;
        }

        protected CozmoRobot Robot { get; }

        protected JobRunner Jobs { get; }

        protected EventLog Events { get; }

        protected StatusReply GetStatusReply()
        {
            return new StatusReply(Robot, Jobs, Events);
        }

        protected void CheckConnected()
        {
            if (!Robot.IsConnected)
            {
                throw new CozmoException("Cozmo is not connected. Wait a little and check the status again. After a disconnect, call connect first.");
            }
        }

        /// <summary>For something that is over right away.</summary>
        protected Task<ActionReply> Do(string name, Func<string> work)
        {
            return Run(name, false, false, () => (true, work()));
        }

        /// <param name="name">For people and the LLM to read.</param>
        /// <param name="moves">True if Stop has to end it.</param>
        /// <param name="inBackground">Answers while it is still running.</param>
        /// <param name="work">Does it, and returns whether he did all of it, and what happened.</param>
        protected async Task<ActionReply> Run(
            string name, bool moves, bool inBackground, Func<(bool IsComplete, string Message)> work)
        {
            CheckConnected();
            Job job = await Jobs.Run(name, moves, inBackground, work, HttpContext.RequestAborted);
            return new ActionReply(job, GetStatusReply());
        }
    }
}
