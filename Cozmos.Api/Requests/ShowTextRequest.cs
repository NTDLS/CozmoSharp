using Cozmos.Library;
using System.ComponentModel.DataAnnotations;

namespace Cozmos.Api.Requests
{
    public class ShowTextRequest
    {
        /// <summary>Text that is too long for his screen scrolls by.</summary>
        [StringLength(CozmoRobot.MaxTextLength, MinimumLength = 1)]
        public required string Text { get; init; }

        [Range(1, CozmoRobot.MaxShowSeconds)]
        public float Seconds { get; init; } = 5;
    }
}
