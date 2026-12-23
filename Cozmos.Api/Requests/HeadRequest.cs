using System.ComponentModel.DataAnnotations;
using Cozmos.Library;

namespace Cozmos.Api.Requests
{
    public class HeadRequest
    {
        /// <summary>The angle to tilt his head to. 0 is level, and positive is up.</summary>
        [Range(CozmoRobot.MinHeadDegrees, CozmoRobot.MaxHeadDegrees)]
        public required float Degrees { get; init; }
    }
}
