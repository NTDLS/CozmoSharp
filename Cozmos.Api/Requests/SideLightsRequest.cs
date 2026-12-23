using Cozmos.Library;

namespace Cozmos.Api.Requests
{
    public class SideLightsRequest
    {
        public required bool Left { get; init; }

        public required bool Right { get; init; }

        public LightEffect Effect { get; init; } = LightEffect.Steady;
    }
}
