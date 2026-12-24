using Cozmos.Library;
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

        /// <summary>Slow, Normal or Fast. Normal if left out.</summary>
        public Speed Speed { get; init; } = Speed.Normal;
    }
}
