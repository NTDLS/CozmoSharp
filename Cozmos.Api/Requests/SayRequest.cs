using System.ComponentModel.DataAnnotations;

namespace Cozmos.Api.Requests
{
    public class SayRequest : ActionRequest
    {
        /// <summary>Plain words, without emoji or formatting.</summary>
        [StringLength(CozmoActions.MaxSpeechLength, MinimumLength = 1)]
        public required string Text { get; init; }
    }
}
