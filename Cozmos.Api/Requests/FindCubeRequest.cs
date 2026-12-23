using Cozmos.Library.Vision;

namespace Cozmos.Api.Requests
{
    public class FindCubeRequest
    {
        /// <summary>Which cube to look for. Leave it out for any cube.</summary>
        public Cube? Cube { get; init; }
    }
}
