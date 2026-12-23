using System.ComponentModel.DataAnnotations;

namespace Cozmos.Api.Requests
{
    public class TurnRequest : ActionRequest
    {
        /// <summary>How far to turn on the spot. Positive is left, and negative is right.</summary>
        [Range(-360, 360)]
        public required float Degrees { get; init; }
    }
}
