using Cozmos.Api.Replies;
using Cozmos.Library;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Cozmos.Api
{
    /// <summary>Turns a CozmoException into a readable reply, such as when he is not connected.</summary>
    public class CozmoExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is CozmoException exception)
            {
                context.Result = new ConflictObjectResult(new ErrorReply(exception.Message));
                context.ExceptionHandled = true;
            }
        }
    }
}
