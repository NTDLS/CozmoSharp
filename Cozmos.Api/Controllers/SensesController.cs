using System.Globalization;
using Cozmos.Api.Events;
using Cozmos.Api.Jobs;
using Cozmos.Api.Replies;
using Cozmos.Library;
using Microsoft.AspNetCore.Mvc;

namespace Cozmos.Api.Controllers
{
    /// <summary>What Cozmo knows, sees and hears. Nothing here changes anything.</summary>
    public class SensesController : CozmoController
    {
        public SensesController(CozmoRobot robot, JobRunner jobs, EventLog events)
            : base(robot, jobs, events)
        {
        }

        /// <summary>How he is right now: connection, dangers, position, battery and running jobs.</summary>
        [HttpGet("status")]
        public StatusReply GetStatus()
        {
            return GetStatusReply();
        }

        /// <summary>
        /// Takes a photo and returns it as a JPEG file. The headers Cozmo-Heading-Degrees and
        /// Cozmo-Head-Degrees say which way he was looking.
        /// </summary>
        [HttpGet("photo")]
        [Produces("image/jpeg", "application/json")]
        [ProducesResponseType<FileResult>(StatusCodes.Status200OK, "image/jpeg")]
        public FileContentResult GetPhoto()
        {
            CheckConnected();
            byte[] jpeg = Robot.TakePhoto();
            SensorState? sensors = Robot.Sensors;
            if (sensors != null)
            {
                Response.Headers["Cozmo-Heading-Degrees"] = sensors.HeadingDegrees.ToString("F0", CultureInfo.InvariantCulture);
                Response.Headers["Cozmo-Head-Degrees"] = sensors.HeadAngleDegrees.ToString("F0", CultureInfo.InvariantCulture);
            }
            return File(jpeg, "image/jpeg");
        }

        /// <summary>
        /// What happened since an earlier event, oldest first: dangers, contact lost, his charger,
        /// a low battery, finished background jobs, and words that somebody said to him.
        /// </summary>
        /// <param name="after">The id of the last event you have seen. 0 returns all of them.</param>
        /// <param name="kind">Returns only this kind, such as Heard.</param>
        [HttpGet("events")]
        public List<CozmoEvent> GetEvents(int after = 0, EventKind? kind = null)
        {
            return Events.GetAfter(after).Where(e => kind == null || e.Kind == kind).ToList();
        }

        /// <summary>Whether a job is still running, and what happened if it is not.</summary>
        [HttpGet("jobs/{id}")]
        [ProducesResponseType<ErrorReply>(StatusCodes.Status404NotFound)]
        public ActionResult<Job> GetJob(int id)
        {
            Job? job = Jobs.Find(id);
            return job == null ? NotFound(new ErrorReply($"There is no job {id}. Only the last 50 are kept.")) : job;
        }
    }
}
