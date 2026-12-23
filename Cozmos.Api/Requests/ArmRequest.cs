using System.ComponentModel.DataAnnotations;
using Cozmos.Library;

namespace Cozmos.Api.Requests
{
    public class ArmRequest
    {
        /// <summary>The height to move his arm to. 32 is down, and 92 is up.</summary>
        [Range(CozmoRobot.MinArmHeightMm, CozmoRobot.MaxArmHeightMm)]
        public required float HeightMm { get; init; }
    }
}
