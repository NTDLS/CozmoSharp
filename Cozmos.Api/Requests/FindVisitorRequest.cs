using Cozmos.Library.Vision;

namespace Cozmos.Api.Requests
{
    public class FindVisitorRequest
    {
        /// <summary>Person, Cat or Dog. Leave it out for anybody.</summary>
        public Visitor? Visitor { get; init; }
    }
}
