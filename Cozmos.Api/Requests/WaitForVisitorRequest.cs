using System.ComponentModel.DataAnnotations;

namespace Cozmos.Api.Requests
{
    public class WaitForVisitorRequest : ActionRequest
    {
        /// <summary>How long to wait at most.</summary>
        [Range(1, CozmoActions.MaxWaitSeconds)]
        public float Seconds { get; init; } = 60;

        /// <summary>Turns to the visitor and does the Greet reaction.</summary>
        public bool Greet { get; init; }
    }
}
