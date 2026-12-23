using Cozmos.Api.Events;
using Cozmos.Api.Jobs;
using Cozmos.Api.Replies;
using Cozmos.Library;
using Microsoft.AspNetCore.Mvc;

namespace Cozmos.Api.Controllers
{
    /// <summary>Only one program can control Cozmo at a time, so this can let go of him.</summary>
    public class ConnectionController : CozmoController
    {
        private readonly RobotConnector _connector;

        public ConnectionController(CozmoRobot robot, JobRunner jobs, EventLog events, RobotConnector connector)
            : base(robot, jobs, events)
        {
            _connector = connector;
        }

        /// <summary>
        /// Connects to Cozmo. This is only needed after a disconnect. When contact is lost, he
        /// reconnects by himself.
        /// </summary>
        [HttpPost("connect")]
        public StatusReply Connect()
        {
            _connector.Connect();
            return GetStatusReply();
        }

        /// <summary>Lets go of Cozmo, so that another program can use him, until the next connect.</summary>
        [HttpPost("disconnect")]
        public StatusReply Disconnect()
        {
            _connector.Disconnect();
            return GetStatusReply();
        }
    }
}
