using Cozmos.Library.Reactions;

namespace Cozmos.Api.Requests
{
    public class ReactRequest : ActionRequest
    {
        public required Reaction Reaction { get; init; }
    }
}
