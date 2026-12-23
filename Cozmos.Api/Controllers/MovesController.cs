using Cozmos.Api.Events;
using Cozmos.Api.Jobs;
using Cozmos.Api.Replies;
using Cozmos.Api.Requests;
using Cozmos.Library;
using Cozmos.Library.Reactions;
using Microsoft.AspNetCore.Mvc;

namespace Cozmos.Api.Controllers
{
    /// <summary>Everything that moves. Every move ends by itself.</summary>
    public class MovesController : CozmoController
    {
        private static readonly TimeSpan TimeToArrive = TimeSpan.FromSeconds(2);

        /// <summary>His head and arm never stop exactly where they were told to. In degrees and millimeters.</summary>
        private const float CloseEnough = 4;

        public MovesController(CozmoRobot robot, JobRunner jobs, EventLog events)
            : base(robot, jobs, events)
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
            return Run($"Drive {request.DistanceMm} mm", true, request.Background, () =>
            {
                MoveResult result = Robot.DriveDistance(request.DistanceMm);
                return (result.IsComplete, result.Message);
            });
        }

        /// <summary>Turns on the spot.</summary>
        [HttpPost("turn")]
        public Task<ActionReply> Turn(TurnRequest request)
        {
            return Run($"Turn {request.Degrees} degrees", true, request.Background, () =>
            {
                MoveResult result = Robot.Turn(request.Degrees);
                return (result.IsComplete, result.Message);
            });
        }

        /// <summary>Tilts his head to an angle. His camera is in his head, so this aims it too.</summary>
        [HttpPost("head")]
        public Task<ActionReply> MoveHead(HeadRequest request)
        {
            return Run($"Head to {request.Degrees} degrees", true, false, () =>
            {
                Robot.SetHeadAngle(request.Degrees);
                return WaitFor("His head", "degrees", request.Degrees, sensors => sensors.HeadAngleDegrees);
            });
        }

        /// <summary>Moves his arm to a height. When it is up, it can block his view.</summary>
        [HttpPost("arm")]
        public Task<ActionReply> MoveArm(ArmRequest request)
        {
            return Run($"Arm to {request.HeightMm} mm", true, false, () =>
            {
                Robot.SetArmHeight(request.HeightMm);
                return WaitFor("His arm", "mm", request.HeightMm, sensors => sensors.ArmHeightMm);
            });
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
            return Run(request.Reaction.ToString(), true, request.Background, () =>
            {
                ReactionResult result = Robot.React(request.Reaction);
                return (result.IsComplete, result.Message);
            });
        }

        /// <summary>
        /// Stops his wheels, head and arm, and ends any move or reaction. This always works. It does
        /// not interrupt what he is saying.
        /// </summary>
        [HttpPost("stop")]
        public async Task<StatusReply> Stop()
        {
            await Jobs.Stop();
            return GetStatusReply();
        }

        /// <summary>Waits until he gets there, and says where he really is.</summary>
        private (bool IsComplete, string Message) WaitFor(
            string part, string unit, float target, Func<SensorState, float> getValue)
        {
            DateTime end = DateTime.UtcNow + TimeToArrive;
            while (true)
            {
                SensorState sensors = Robot.Sensors ?? throw new CozmoException("Contact with Cozmo was lost.");
                float value = getValue(sensors);
                bool isThere = Math.Abs(value - target) <= CloseEnough;
                if (isThere || DateTime.UtcNow > end)
                {
                    return (isThere, $"{part} is at {value:F0} {unit}");
                }
                Thread.Sleep(30);
            }
        }
    }
}
