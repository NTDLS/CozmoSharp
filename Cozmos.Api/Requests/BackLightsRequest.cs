using Cozmos.Library;

namespace Cozmos.Api.Requests
{
    public class BackLightsRequest
    {
        /// <summary>A name such as Red, or a code such as #FF8000. Black is off.</summary>
        public required string Front { get; init; }

        /// <summary>The same as the front if left out.</summary>
        public string? Middle { get; init; }

        /// <summary>The same as the front if left out.</summary>
        public string? Back { get; init; }

        public LightEffect Effect { get; init; } = LightEffect.Steady;
    }
}
