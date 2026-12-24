using Cozmos.Agent.Model;

namespace Cozmos.Tests
{
    [TestClass]
    public class ModelServerTests
    {
        public TestContext TestContext { get; set; } = null!;

        [TestMethod]
        public async Task ReadsTheReplyPieceByPiece()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            pretend.AnswerWith(
                """{"choices":[{"delta":{"role":"assistant"}}]}""",
                """{"choices":[{"delta":{"reasoning_content":"Hmm"}}]}""",
                """{"choices":[{"delta":{"content":"Hel","reasoning":"."}}]}""",
                """{"choices":[{"delta":{"content":"lo"},"finish_reason":"stop"}]}""",
                """{"choices":[],"usage":{"prompt_tokens":10,"total_tokens":15}}""");

            List<ReplyPiece> pieces = await AskAsync(pretend);
            Assert.AreEqual("Hmm.", string.Concat(pieces.Select(piece => piece.Thinking)));
            Assert.AreEqual("Hello", string.Concat(pieces.Select(piece => piece.Text)));
            Assert.AreEqual(15, pieces[^1].TokenCount);
            Assert.IsFalse(pieces.Any(piece => piece.IsCutOff));
        }

        [TestMethod]
        public async Task NoticesThatTheModelRanOutOfRoom()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            pretend.AnswerWith("""{"choices":[{"delta":{"content":"Hel"},"finish_reason":"length"}]}""");
            Assert.IsTrue((await AskAsync(pretend))[0].IsCutOff);
        }

        [TestMethod]
        public async Task PutsTwoToolCallsBackTogether()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            pretend.AnswerWith(
                """{"choices":[{"delta":{"content":"","tool_calls":[{"index":0,"id":"a","function":{"name":"turn","arguments":""}}]}}]}""",
                """{"choices":[{"delta":{"tool_calls":[{"index":0,"function":{"arguments":"{\"degrees\""}}]}}]}""",
                """{"choices":[{"delta":{"tool_calls":[{"index":1,"id":"b","function":{"name":"find_cube","arguments":""}}]}}]}""",
                """{"choices":[{"delta":{"tool_calls":[{"index":0,"function":{"arguments":": 90}"}}]},"finish_reason":"tool_calls"}]}""");

            ToolCallBuilder builder = new ToolCallBuilder();
            (await AskAsync(pretend)).ForEach(piece => piece.ToolCalls.ForEach(builder.Add));
            string[] calls = builder.Build().Select(call => $"{call.Id} {call.Name} {call.Arguments}").ToArray();
            CollectionAssert.AreEqual(new[] { """a turn {"degrees": 90}""", "b find_cube {}" }, calls);
        }

        [TestMethod]
        public async Task SendsTheKeyTheModelAndTheThinkingChoice()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            pretend.AnswerWith(PretendModelServer.Text("Hi"));
            await AskAsync(pretend);

            Assert.AreEqual("Bearer secret", pretend.LastKey);
            Assert.AreEqual("small", pretend.Requests[0].GetProperty("model").GetString());
            Assert.IsFalse(pretend.Requests[0].GetProperty("chat_template_kwargs").GetProperty("enable_thinking").GetBoolean());
        }

        [TestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public async Task OnlySendsTheEffortWhileThinking(bool enableThinking)
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            pretend.AnswerWith(PretendModelServer.Text("Hi"));
            await AskAsync(pretend, enableThinking);

            Assert.AreEqual(700, pretend.Requests[0].GetProperty("max_tokens").GetInt32());
            Assert.AreEqual(enableThinking, pretend.Requests[0].TryGetProperty("reasoning_effort", out _));
            Assert.IsFalse(pretend.Requests[0].TryGetProperty("tools", out _));
        }

        [TestMethod]
        public async Task AdaptsToAServerThatIsNotVllm()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            pretend.Refuse(400, """{"error":{"message":"Unknown parameter: 'chat_template_kwargs'."}}""");
            pretend.Refuse(400, """{"error":{"message":"Unsupported parameter: 'max_tokens'. Use 'max_completion_tokens' instead."}}""");
            pretend.AnswerWith(PretendModelServer.Text("Hello"));

            Assert.AreEqual("Hello", (await AskAsync(pretend))[0].Text);
            Assert.IsTrue(pretend.Requests[0].TryGetProperty("max_tokens", out _));
            Assert.IsFalse(pretend.Requests[2].TryGetProperty("chat_template_kwargs", out _));
            Assert.IsFalse(pretend.Requests[2].TryGetProperty("max_tokens", out _));
            Assert.IsGreaterThan(0, pretend.Requests[2].GetProperty("max_completion_tokens").GetInt32());
        }

        [TestMethod]
        public async Task OnlySendsATemperatureThatWasSet()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            pretend.AnswerWith(PretendModelServer.Text("Hi"));
            await AskAsync(pretend);
            pretend.AnswerWith(PretendModelServer.Text("Hi"));
            await AskAsync(pretend, temperature: 0.7m);

            Assert.IsFalse(pretend.Requests[0].TryGetProperty("temperature", out _));
            Assert.AreEqual(0.7m, pretend.Requests[1].GetProperty("temperature").GetDecimal());
        }

        [TestMethod]
        [DataRow("""{"error":{"message":"No room"}}""")]
        [DataRow("""{"object":"error","message":"No room"}""")]
        [DataRow("No room")]
        public async Task TellsWhyTheServerRefused(string body)
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            pretend.Refuse(400, body);
            ModelException exception = await Assert.ThrowsExactlyAsync<ModelException>(() => AskAsync(pretend));
            Assert.AreEqual("The model server said no (400): No room", exception.Message);
        }

        [TestMethod]
        public async Task TellsWhenTheServerFailsHalfway()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            pretend.AnswerWith(PretendModelServer.Text("Hel"), """{"error":{"message":"Engine died"}}""");
            ModelException exception = await Assert.ThrowsExactlyAsync<ModelException>(() => AskAsync(pretend));
            StringAssert.Contains(exception.Message, "Engine died");
        }

        [TestMethod]
        public async Task TellsWhenTheReplyBreaksOff()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            pretend.BreakOffAfter(PretendModelServer.Text("Hel"));
            ModelException exception = await Assert.ThrowsExactlyAsync<ModelException>(() => AskAsync(pretend));
            StringAssert.Contains(exception.Message, "lost");
        }

        [TestMethod]
        public async Task TellsWhenNobodyIsThere()
        {
            using ModelServer server = new ModelServer(new ModelSettings { ServerUrl = "http://127.0.0.1:1" });
            ModelException exception = await Assert.ThrowsExactlyAsync<ModelException>(
                () => server.GetModelsAsync(TestContext.CancellationToken));
            StringAssert.Contains(exception.Message, "Can't reach");
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("/")]
        [DataRow("/v1")]
        [DataRow("/v1/")]
        public async Task FindsTheModels(string ending)
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            using ModelServer server = new ModelServer(new ModelSettings { ServerUrl = pretend.Url + ending });
            List<ModelInfo> models = await server.GetModelsAsync(TestContext.CancellationToken);
            CollectionAssert.AreEqual(new[] { "small", "other" }, models.Select(model => model.Name).ToArray());
            Assert.AreEqual(32768, models[0].ContextSize);
            Assert.IsNull(models[1].ContextSize);
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("192.168.1.50:8000")]
        [DataRow("ftp://192.168.1.50")]
        public void RefusesAWrongAddress(string address)
        {
            Assert.ThrowsExactly<ModelException>(() => new ModelServer(new ModelSettings { ServerUrl = address }));
        }

        private async Task<List<ReplyPiece>> AskAsync(
            PretendModelServer pretend, bool enableThinking = false, decimal? temperature = null)
        {
            ModelSettings settings = new ModelSettings
            {
                ServerUrl = pretend.Url,
                ApiKey = "secret",
                ModelName = "small",
                ReasoningEffort = "high",
                Temperature = temperature
            };
            using ModelServer server = new ModelServer(settings);
            List<ReplyPiece> pieces = new List<ReplyPiece>();
            ModelRequest request = new ModelRequest
            {
                Messages = new List<ModelMessage> { new ModelMessage("user", "Hello") },
                MaxNewTokens = 700,
                EnableThinking = enableThinking
            };
            await foreach (ReplyPiece piece in server.AskAsync(request, TestContext.CancellationToken))
            {
                pieces.Add(piece);
            }
            return pieces;
        }
    }
}
