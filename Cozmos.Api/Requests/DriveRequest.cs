using System.ComponentModel.DataAnnotations;

namespace Cozmos.Api.Requests
{
    public class DriveRequest : ActionRequest
    {
        /// <summary>
        /// How far to drive straight. Negative is backward, where he cannot sense an edge.
        /// </summary>
        [Range(CozmoActions.MinDistanceMm, CozmoActions.MaxDistanceMm)]
        public required float DistanceMm { get; init; }
    }
}
