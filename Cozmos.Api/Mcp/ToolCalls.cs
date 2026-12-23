using System.Text.Json;
using Cozmos.Library;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace Cozmos.Api.Mcp
{
    /// <summary>Goes around every tool call, for what all of them have in common.</summary>
    public static class ToolCalls
    {
        public static McpRequestHandler<CallToolRequestParams, CallToolResult> Handle(
            McpRequestHandler<CallToolRequestParams, CallToolResult> next)
        {
            return async (request, cancel) =>
            {
                // A client can cancel with a message, but it can also crash. Then only its
                // connection ends, and he has to stop as well.
                HttpContext? http = request.Services?.GetRequiredService<IHttpContextAccessor>().HttpContext;
                using CancellationTokenSource either = CancellationTokenSource.CreateLinkedTokenSource(
                    cancel, http?.RequestAborted ?? CancellationToken.None);
                try
                {
                    return await next(request, either.Token);
                }
                catch (JsonException exception)
                {
                    return CreateError("A value has the wrong type, or is not one of the names in the list. " + exception.Message);
                }
                catch (Exception exception) when (exception is CozmoException || exception is ArgumentException)
                {
                    return CreateError(exception.Message);
                }
            };
        }

        /// <summary>Without this, the LLM would only hear that there was an error, but not which.</summary>
        private static CallToolResult CreateError(string message)
        {
            return new CallToolResult
            {
                IsError = true,
                Content = new List<ContentBlock> { new TextContentBlock { Text = "Error: " + message } }
            };
        }
    }
}
