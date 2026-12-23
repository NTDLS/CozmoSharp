using Cozmos.Library.Speech;

namespace Cozmos.Api.Requests
{
    public class ChirpRequest : ActionRequest
    {
        public required Chirp Chirp { get; init; }
    }
}
