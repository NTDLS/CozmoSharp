using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Cozmos.Tests
{
    /// <summary>Answers like vLLM does, but only says what a test tells it to.</summary>
    public sealed class PretendModelServer : IAsyncDisposable
    {
        private const string Models = """{"data":[{"id":"small","max_model_len":32768},{"id":"other"}]}""";

        private readonly WebApplication _app;
        private readonly Queue<Func<HttpResponse, Task>> _answers = new Queue<Func<HttpResponse, Task>>();

        private PretendModelServer(WebApplication app)
        {
            _app = app;
        }

        public string Url => _app.Urls.First();

        /// <summary>The requests that came in, oldest first.</summary>
        public List<JsonElement> Requests { get; } = new List<JsonElement>();

        /// <summary>The "Authorization" header of the last request.</summary>
        public string LastKey { get; private set; } = "";

        public static async Task<PretendModelServer> StartAsync()
        {
            WebApplicationBuilder builder = WebApplication.CreateSlimBuilder();
            builder.Logging.ClearProviders();
            builder.WebHost.UseUrls("http://127.0.0.1:0");
            PretendModelServer server = new PretendModelServer(builder.Build());
            server._app.MapGet("/v1/models", server.ListModelsAsync);
            server._app.MapPost("/v1/chat/completions", server.AnswerAsync);
            await server._app.StartAsync();
            return server;
        }

        public async ValueTask DisposeAsync()
        {
            await _app.DisposeAsync();
        }

        /// <summary>The next answer is made of these lines of JSON, and then ends normally.</summary>
        public void AnswerWith(params string[] lines)
        {
            _answers.Enqueue(response => WriteAsync(response, lines.Append("[DONE]")));
        }

        /// <summary>The next answer breaks off after these lines.</summary>
        public void BreakOffAfter(params string[] lines)
        {
            _answers.Enqueue(response => WriteAsync(response, lines));
        }

        /// <summary>The next answer starts with these lines and then never goes on.</summary>
        public void HangAfter(params string[] lines)
        {
            _answers.Enqueue(async response =>
            {
                await WriteAsync(response, lines);
                await Task.Delay(Timeout.Infinite, response.HttpContext.RequestAborted);
            });
        }

        /// <summary>The next request is refused.</summary>
        public void Refuse(int status, string body)
        {
            _answers.Enqueue(response =>
            {
                response.StatusCode = status;
                return response.WriteAsync(body);
            });
        }

        /// <summary>One line with a part of the answer.</summary>
        public static string Text(string text)
        {
            string content = JsonSerializer.Serialize(text);
            return $$$"""{"choices":[{"delta":{"content":{{{content}}} }}]}""";
        }

        /// <summary>One line with a complete tool call.</summary>
        public static string Tool(string name, string arguments = "{}", int index = 0)
        {
            object call = new { index, id = $"{name}-{index}", function = new { name, arguments } };
            return JsonSerializer.Serialize(new { choices = new[] { new { delta = new { tool_calls = new[] { call } } } } });
        }

        private Task ListModelsAsync(HttpContext context)
        {
            LastKey = context.Request.Headers.Authorization.ToString();
            return context.Response.WriteAsync(Models);
        }

        private async Task AnswerAsync(HttpContext context)
        {
            LastKey = context.Request.Headers.Authorization.ToString();
            using JsonDocument request = await JsonDocument.ParseAsync(context.Request.Body);
            Requests.Add(request.RootElement.Clone());
            await _answers.Dequeue()(context.Response);
        }

        private static async Task WriteAsync(HttpResponse response, IEnumerable<string> lines)
        {
            response.ContentType = "text/event-stream";
            foreach (string line in lines)
            {
                await response.WriteAsync($"data: {line}\n\n");
                await response.Body.FlushAsync();
            }
        }
    }
}
