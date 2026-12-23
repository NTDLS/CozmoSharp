using System.ComponentModel.DataAnnotations;

namespace Cozmos.Api.Requests
{
    public class VolumeRequest
    {
        /// <summary>The owner may have set a lower limit. The reply says so.</summary>
        [Range(0, 100)]
        public required int Percent { get; init; }
    }
}
