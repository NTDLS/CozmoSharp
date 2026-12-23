using System.ComponentModel.DataAnnotations;
using Cozmos.Library;
using Cozmos.Library.Face;

namespace Cozmos.Api.Requests
{
    public class ShowIconRequest
    {
        public required Icon Icon { get; init; }

        [Range(1, CozmoRobot.MaxShowSeconds)]
        public float Seconds { get; init; } = 5;
    }
}
