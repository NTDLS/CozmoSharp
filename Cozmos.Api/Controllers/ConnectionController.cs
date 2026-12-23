using Cozmos.Api.Replies;
using Microsoft.AspNetCore.Mvc;

namespace Cozmos.Api.Controllers
{
    /// <summary>Only one program can control Cozmo at a time, so this can let go of him.</summary>
    public class ConnectionController : CozmoController
    {
        private readonly RobotConnector _connector;

        public ConnectionController(CozmoActions actions, RobotConnector connector)
            : base(actions)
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
            return Actions.GetStatus();
        }

        /// <summary>Lets go of Cozmo, so that another program can use him, until the next connect.</summary>
        [HttpPost("disconnect")]
        public StatusReply Disconnect()
        {
            _connector.Disconnect();
            return Actions.GetStatus();
        }
    }
}
