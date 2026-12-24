using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Cozmos.Agent.Model
{
    /// <summary>Talks to vLLM, or to another server with an OpenAI-compatible API.</summary>
    public sealed class ModelServer : IDisposable
    {
        private static readonly JsonSerializerOptions LeaveOutNulls =
            new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

        private readonly HttpClient _client;

        // Not every server knows the same words. We start with those of vLLM, and change them if they are refused.
        private bool _canSwitchThinking = true;
        private bool _wantsNewLimitName;

        public ModelServer(ModelSettings settings)
        {
            Settings = settings;

            // A long reply may take minutes, so only connecting has a time limit. The user can stop a reply.
            SocketsHttpHandler handler = new SocketsHttpHandler { ConnectTimeout = TimeSpan.FromSeconds(10) };
            _client = new HttpClient(handler)
            {
                BaseAddress = ReadAddress(settings.ServerUrl),
                Timeout = Timeout.InfiniteTimeSpan
            };
            if (settings.ApiKey != "")
            {
                _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", settings.ApiKey);
            }
        }

        public ModelSettings Settings { get; }

        public void Dispose()
        {
            _client.Dispose();
        }

        /// <summary>Asks the server which models it offers.</summary>
        public async Task<List<ModelInfo>> GetModelsAsync(CancellationToken cancellationToken)
        {
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, "v1/models");
            using HttpResponseMessage response = await SendAsync(request, cancellationToken);
            string json = await response.Content.ReadAsStringAsync(cancellationToken);

            try
            {
                using JsonDocument document = JsonDocument.Parse(json);
                return document.RootElement.GetProperty("data").EnumerateArray().Select(ReadModel).ToList();
            }
            catch (Exception exception) when (exception is JsonException or KeyNotFoundException or InvalidOperationException)
            {
                throw new ModelException("The server answered, but not with a list of models. Is the address right?");
            }
        }

        /// <summary>Sends the conversation, and returns the model's reply piece by piece while it is written.</summary>
        public async IAsyncEnumerable<ReplyPiece> AskAsync(
            ModelRequest modelRequest, [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            using HttpResponseMessage response = await SendQuestionAsync(modelRequest, cancellationToken);
            await using Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken);

            await using IAsyncEnumerator<SseItem<string>> lines =
                SseParser.Create(stream).EnumerateAsync(cancellationToken).GetAsyncEnumerator(cancellationToken);
            while (await MoveNextAsync(lines))
            {
                if (lines.Current.Data == "[DONE]")
                {
                    yield break;
                }
                yield return ReplyReader.Read(lines.Current.Data);
            }

            // The server always ends with [DONE], so without it the reply isn't complete.
            throw new ModelException("The connection to the model server was lost.");
        }

        /// <summary>Sends it again in other words if the server doesn't know one of ours.</summary>
        private async Task<HttpResponseMessage> SendQuestionAsync(ModelRequest modelRequest, CancellationToken cancellationToken)
        {
            while (true)
            {
                using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "v1/chat/completions");
                request.Content = CreateQuestion(modelRequest);
                try
                {
                    return await SendAsync(request, cancellationToken);
                }
                catch (ModelException exception) when (_canSwitchThinking && exception.Message.Contains("chat_template_kwargs"))
                {
                    _canSwitchThinking = false;
                }
                catch (ModelException exception) when (!_wantsNewLimitName && exception.Message.Contains("max_completion_tokens"))
                {
                    _wantsNewLimitName = true;
                }
            }
        }

        private JsonContent CreateQuestion(ModelRequest modelRequest)
        {
            bool sendsEffort = modelRequest.EnableThinking && Settings.ReasoningEffort != "";
            return JsonContent.Create(
                new
                {
                    model = Settings.ModelName,
                    messages = modelRequest.Messages.Select(message => message.ToJson()),
                    tools = modelRequest.Tools.Count == 0 ? null : modelRequest.Tools,
                    max_tokens = _wantsNewLimitName ? (int?)null : modelRequest.MaxNewTokens,
                    max_completion_tokens = _wantsNewLimitName ? modelRequest.MaxNewTokens : (int?)null,
                    temperature = Settings.Temperature,
                    stream = true,
                    stream_options = new { include_usage = true },
                    chat_template_kwargs = _canSwitchThinking ? new { enable_thinking = modelRequest.EnableThinking } : null,
                    reasoning_effort = sendsEffort ? Settings.ReasoningEffort : null  // refused if thinking is off
                },
                options: LeaveOutNulls);
        }

        private static async Task<bool> MoveNextAsync(IAsyncEnumerator<SseItem<string>> lines)
        {
            try
            {
                return await lines.MoveNextAsync();
            }
            catch (Exception exception) when (exception is IOException or HttpRequestException)
            {
                throw new ModelException("The connection to the model server was lost.");
            }
        }

        private async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            HttpResponseMessage response;
            try
            {
                response = await _client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            }
            catch (HttpRequestException exception)
            {
                throw new ModelException($"Can't reach the model server at {_client.BaseAddress}. {exception.Message}");
            }
            catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
            {
                throw new ModelException($"The model server at {_client.BaseAddress} doesn't answer.");
            }

            if (!response.IsSuccessStatusCode)
            {
                using (response)
                {
                    // The answer itself is the only place where the server says what is wrong.
                    string answer = await response.Content.ReadAsStringAsync(cancellationToken);
                    int status = (int)response.StatusCode;
                    bool isOurMistake = status >= 400 && status < 500 && status != 408 && status != 429;  // not a timeout, or too busy
                    throw new ModelException($"The model server said no ({status}): {ReadProblem(answer)}", !isOurMistake);
                }
            }
            return response;
        }

        private static string ReadProblem(string answer)
        {
            try
            {
                using JsonDocument document = JsonDocument.Parse(answer);
                JsonElement root = document.RootElement;
                bool hasError = root.ValueKind == JsonValueKind.Object && root.TryGetProperty("error", out _);
                return ReplyReader.ReadError(hasError ? root.GetProperty("error") : root);
            }
            catch (JsonException)
            {
                return answer.Length > 500 ? answer[..500] + "..." : answer;
            }
        }

        private static ModelInfo ReadModel(JsonElement model)
        {
            int? contextSize = null;
            if (model.TryGetProperty("max_model_len", out JsonElement size) && size.ValueKind == JsonValueKind.Number)
            {
                contextSize = size.GetInt32();
            }
            return new ModelInfo(model.GetProperty("id").GetString() ?? "", contextSize);
        }

        /// <summary>Accepts the address with or without "/v1" at the end.</summary>
        private static Uri ReadAddress(string serverUrl)
        {
            string address = serverUrl.Trim().TrimEnd('/');
            if (address.EndsWith("/v1", StringComparison.OrdinalIgnoreCase))
            {
                address = address[..^3];
            }

            bool isValid = Uri.TryCreate(address + "/", UriKind.Absolute, out Uri? uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
            if (!isValid)
            {
                throw new ModelException("The server address must look like http://192.168.1.50:8000");
            }
            return uri!;
        }
    }
}
