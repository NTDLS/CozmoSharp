using System.ComponentModel.DataAnnotations;

namespace Cozmos.Api.Requests
{
    public class TurnRequest : ActionRequest
    {
        /// <summary>How far to turn on the spot. Positive is left, and negative is right.</summary>
        [Range(-CozmoActions.MaxTurnDegrees, CozmoActions.MaxTurnDegrees)]
        public required float Degrees { get; init; }
    }
}
