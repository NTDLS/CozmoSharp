using System.Text;
using System.Text.Json;
using Cozmos.Agent;
using Cozmos.Agent.Model;
using Cozmos.Agent.Storage;
using Cozmos.Agent.Tools;
using Cozmos.Chat;
using Microsoft.Data.Sqlite;
using NTDLS.SqliteDapperWrapper;

namespace Cozmos.Tests
{
    /// <summary>Tests the saved chats, with a real database file and a pretend model.</summary>
    [TestClass]
    public class ConversationTests
    {
        private readonly string _folder = Path.Combine(Path.GetTempPath(), "CozmoTests-" + Guid.NewGuid());
        private readonly PretendTools _tools = new PretendTools();
        private CozmoDatabase _database = null!;

        public TestContext TestContext { get; set; } = null!;

        private string DatabasePath => Path.Combine(_folder, "Cozmo.db");

        [TestInitialize]
        public void OpenDatabase()
        {
            _database = new CozmoDatabase(DatabasePath);
        }

        [TestCleanup]
        public void DeleteDatabase()
        {
            Directory.Delete(_folder, true);
        }

        [TestMethod]
        public async Task SavesTheChatAndSendsItAllAgain()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            pretend.AnswerWith(
                """{"choices":[{"delta":{"reasoning":"Say hi"}}]}""",
                PretendModelServer.Text("Hi!"),
                """{"choices":[],"usage":{"total_tokens":42}}""");
            pretend.AnswerWith(PretendModelServer.Text("Fine."));

            Conversation conversation = AddConversation();
            await SendAsync(conversation, "Hello", pretend);

            // Open everything again, like after a restart.
            _database = new CozmoDatabase(DatabasePath);
            Session session = _database.GetSessions().Single();
            Assert.AreEqual(42, session.TokenCount);
            conversation = new Conversation(_database, session, new ToolBox(_tools));
            Assert.AreEqual("Say hi", conversation.Messages[1].Thinking);
            Assert.IsTrue(conversation.Messages[1].IsComplete);

            await SendAsync(conversation, "How are you?", pretend);
            string[] sent = pretend.Requests[1].GetProperty("messages").EnumerateArray()
                .Select(message => $"{message.GetProperty("role")}: {message.GetProperty("content")}").ToArray();
            StringAssert.StartsWith(sent[0], "system: You are Cozmo");
            CollectionAssert.AreEqual(new[] { "user: Hello", "assistant: Hi!", "user: How are you?" }, sent[1..]);
        }

        [TestMethod]
        public async Task KeepsWhatWasWrittenBeforeAStop()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            pretend.HangAfter(PretendModelServer.Text("Once upon"));
            Conversation conversation = AddConversation();
            using CancellationTokenSource stop = new CancellationTokenSource();
            using ModelServer server = Connect(pretend);

            ChatMessage reply = new ChatMessage();
            conversation.MessageStarted += message => reply = message;
            Task sending = conversation.SendAsync("Tell a story", server, stop.Token);
            while (reply.Role != ChatMessage.Assistant || reply.Text == "")
            {
                await Task.Delay(10, TestContext.CancellationToken);
            }
            stop.Cancel();
            await Assert.ThrowsAsync<OperationCanceledException>(() => sending);

            List<ChatMessage> saved = _database.GetMessages(conversation.Session.Id);
            Assert.AreEqual("Once upon", saved[1].Text);
            Assert.IsFalse(saved[1].IsComplete);
        }

        [TestMethod]
        public async Task TakesTheMessageBackIfThereIsNoReply()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            pretend.Refuse(500, "Broken");
            Conversation conversation = AddConversation();

            await Assert.ThrowsExactlyAsync<ModelException>(() => SendAsync(conversation, "Hello", pretend));
            Assert.IsEmpty(conversation.Messages);
            Assert.IsEmpty(_database.GetMessages(conversation.Session.Id));
        }

        [TestMethod]
        public async Task AsksAgainIfTheModelSaysNothing()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            pretend.AnswerWith("""{"choices":[{"delta":{},"finish_reason":"stop"}]}""");
            pretend.AnswerWith(PretendModelServer.Text("Hi!"));
            Conversation conversation = AddConversation();

            await SendAsync(conversation, "Hello", pretend);
            Assert.AreEqual("Hi!", conversation.Messages[1].Text);
            Assert.HasCount(2, conversation.Messages);
        }

        [TestMethod]
        public async Task UsesToolsUntilThereIsAnAnswer()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            pretend.AnswerWith(PretendModelServer.Text("Let me look."),
                PretendModelServer.Tool("take_photo"), PretendModelServer.Tool("add", """{"a": 2, "b": 3}""", 1));
            pretend.AnswerWith(PretendModelServer.Text("I see a cat."));
            Conversation conversation = AddConversation();
            await SendAsync(conversation, "Look!", pretend);

            string[] expected =
            {
                "system", "user Look!", "assistant Let me look.", "tool take_photo-0 Photo 1", "tool add-1 5",
                "user photo: The photo from take_photo {}:"
            };
            CollectionAssert.AreEqual(expected, DescribeRequest(pretend.Requests[1]));

            List<ChatMessage> saved = _database.GetMessages(conversation.Session.Id);
            Assert.HasCount(5, saved);
            Assert.AreEqual("add", saved[1].ToolCalls[1].Name);
            CollectionAssert.AreEqual(new byte[] { 1 }, saved[2].Photo);
            Assert.AreEqual("I see a cat.", saved[4].Text);
        }

        [TestMethod]
        public async Task OnlySendsTheNewestPhotos()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            for (int i = 0; i < 4; i++)
            {
                pretend.AnswerWith(PretendModelServer.Tool("take_photo"));
            }
            pretend.AnswerWith(PretendModelServer.Text("Done."));
            await SendAsync(AddConversation(), "Look!", pretend);

            string[] sent = DescribeRequest(pretend.Requests[4]);
            Assert.HasCount(3, sent.Where(message => message.StartsWith("user photo")).ToList());
            Assert.Contains("removed", sent.First(message => message.StartsWith("tool")));
        }

        [TestMethod]
        public async Task NeverSendsBrokenArgumentsBack()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            pretend.AnswerWith(PretendModelServer.Tool("add", """{"a": 2, "b"""));
            pretend.AnswerWith(PretendModelServer.Text("Oops."));
            await SendAsync(AddConversation(), "Add!", pretend);

            JsonElement messages = pretend.Requests[1].GetProperty("messages");
            Assert.AreEqual("{}", messages[2].GetProperty("tool_calls")[0].GetProperty("function").GetProperty("arguments").GetString());
            Assert.StartsWith("Error: ", messages[3].GetProperty("content").GetString()!);
        }

        [TestMethod]
        public async Task GivesEveryToolAResultWhenStopped()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            pretend.AnswerWith(PretendModelServer.Tool("wait"), PretendModelServer.Tool("take_photo", "{}", 1));
            Conversation conversation = AddConversation();
            using CancellationTokenSource stop = new CancellationTokenSource();
            using ModelServer server = Connect(pretend);

            Task sending = conversation.SendAsync("Wait", server, stop.Token);
            await _tools.Waiting.Task.WaitAsync(TestContext.CancellationToken);
            stop.Cancel();
            await Assert.ThrowsAsync<OperationCanceledException>(() => sending);

            Assert.HasCount(4, conversation.Messages);
            Assert.Contains("stopped", conversation.Messages[2].Text);
            Assert.Contains("Not done", conversation.Messages[3].Text);
            Assert.IsNull(conversation.Messages[3].Photo);
        }

        [TestMethod]
        public async Task StopsAModelThatNeverStops()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            for (int i = 0; i < 60; i++)
            {
                pretend.AnswerWith(PretendModelServer.Tool("add", """{"a": 1, "b": 1}"""));
            }
            await Assert.ThrowsExactlyAsync<ModelException>(() => SendAsync(AddConversation(), "Add!", pretend));
            Assert.HasCount(50, pretend.Requests);
        }

        [TestMethod]
        public async Task SummarizesTheOlderPartAtTheEndOfATurn()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            Conversation conversation = AddConversation();
            string longText = new string('x', 7000);  // about 2,000 tokens, and the test keeps 2,500
            pretend.AnswerWith(PretendModelServer.Text(longText), Usage(9_000));
            await SendAsync(conversation, "First", pretend);
            Assert.HasCount(1, pretend.Requests);  // still below 10,000

            pretend.AnswerWith(PretendModelServer.Text(longText), Usage(10_500));
            pretend.AnswerWith(PretendModelServer.Text("He said First."), Usage(77));
            await SendAsync(conversation, "Second", pretend);
            string toSummarize = pretend.Requests[2].GetProperty("messages")[1].GetProperty("content").GetString()!;
            Assert.Contains("[User]: First", toSummarize);
            Assert.DoesNotContain("Second", toSummarize);
            Assert.IsGreaterThan(8_000, conversation.Session.TokenCount);
            Assert.IsLessThan(9_000, conversation.Session.TokenCount);

            // Also after a restart, the user still sees everything, but the model only gets the summary.
            conversation = new Conversation(_database, _database.GetSessions().Single(), new ToolBox(_tools));
            Assert.HasCount(4, conversation.Messages);
            pretend.AnswerWith(PretendModelServer.Text("Third!"), Usage(3_000));
            await SendAsync(conversation, "Third", pretend);
            string[] sent = DescribeRequest(pretend.Requests[3]);
            Assert.HasCount(5, sent);
            Assert.EndsWith("He said First.", sent[1]);
            Assert.AreEqual("user Second", sent[2]);
            Assert.AreEqual("user Third", sent[4]);
        }

        [TestMethod]
        public async Task GoesOnIfSummarizingFails()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            Conversation conversation = AddConversation();
            pretend.AnswerWith(PretendModelServer.Text(new string('x', 9000)), Usage(10_500));
            pretend.Refuse(500, "Broken");
            await SendAsync(conversation, "First", pretend);
            Assert.AreEqual("", conversation.Session.Summary);

            pretend.AnswerWith(PretendModelServer.Text("Summary"));  // tried again before the next message
            pretend.AnswerWith(PretendModelServer.Text("Hi"));
            await SendAsync(conversation, "Second", pretend);
            Assert.AreEqual("Summary", conversation.Session.Summary);
        }

        [TestMethod]
        public async Task NeverAsksForMoreThanFits()
        {
            await using PretendModelServer pretend = await PretendModelServer.StartAsync();
            Conversation conversation = AddConversation();
            conversation.Session.TokenCount = 9_500;
            pretend.AnswerWith(PretendModelServer.Text("Hi"));
            await SendAsync(conversation, "Hello", pretend);
            Assert.AreEqual(2_500, pretend.Requests[0].GetProperty("max_tokens").GetInt32());
        }

        [TestMethod]
        public void BringsADatabaseFromTheFirstVersionUpToDate()
        {
            Session session = AddConversation().Session;
            _database.AddMessage(new ChatMessage { SessionId = session.Id, Role = ChatMessage.User, Text = "Old" });
            string prompt = _database.GetPersonalities()[0].Prompt;
            int rules = prompt.IndexOf("Your tools control");

            // Turn it back into what the first version made.
            new SqliteManagedFactory(DatabasePath).Execute(
                """
                ALTER TABLE Message DROP COLUMN ToolCalls;
                ALTER TABLE Message DROP COLUMN ToolCallId;
                ALTER TABLE Message DROP COLUMN ToolText;
                ALTER TABLE Message DROP COLUMN Photo;
                UPDATE Personality SET Prompt = @Prompt;
                ALTER TABLE Session DROP COLUMN Summary;
                ALTER TABLE Session DROP COLUMN LastSummarizedId;
                DROP TABLE UtilityPrompt;
                PRAGMA user_version = 1;
                """,
                new { Prompt = prompt[..rules].TrimEnd() });
            SqliteConnection.ClearAllPools();

            _database = new CozmoDatabase(DatabasePath);
            Assert.AreEqual(prompt, _database.GetPersonalities()[0].Prompt);
            Assert.AreEqual("Old", _database.GetMessages(session.Id).Single().Text);
        }

        [TestMethod]
        public void DeletesASessionWithItsMessages()
        {
            Session session = AddConversation().Session;
            _database.AddMessage(new ChatMessage { SessionId = session.Id, Role = ChatMessage.User, Text = "Hello" });
            _database.DeleteSession(session.Id);
            Assert.IsEmpty(_database.GetSessions());
            Assert.IsEmpty(_database.GetMessages(session.Id));
        }

        [TestMethod]
        public void ShowsTheLastUsedSessionFirst()
        {
            Session first = AddConversation().Session;
            Thread.Sleep(5);
            Session second = AddConversation().Session;
            Thread.Sleep(5);
            _database.AddMessage(new ChatMessage { SessionId = first.Id, Role = ChatMessage.User, Text = "Hello" });
            CollectionAssert.AreEqual(
                new[] { first.Id, second.Id }, _database.GetSessions().Select(session => session.Id).ToArray());
        }

        [TestMethod]
        public void ReplacesADeletedPersonality()
        {
            Session session = AddConversation().Session;
            Personality grumpy = _database.AddPersonality("Grumpy", "You are grumpy.");
            _database.DeletePersonality(session.PersonalityId, grumpy.Id);
            Assert.AreEqual(grumpy.Id, _database.GetSessions().Single().PersonalityId);
            Assert.AreEqual("Grumpy", _database.GetPersonalities().Single().Name);
        }

        [TestMethod]
        public void SavesTheSettingsWithAnUnreadableKey()
        {
            _database.SaveModelSettings(new ModelSettings
            {
                ServerUrl = "http://server", ApiKey = "very-secret", ModelName = "small", EnableThinking = true,
                ReasoningEffort = "xhigh", ContextLength = 1000, MaxNewTokens = 200, CompactionTarget = 900
            });

            ModelSettings settings = new CozmoDatabase(DatabasePath).GetModelSettings();
            Assert.AreEqual("http://server", settings.ServerUrl);
            Assert.AreEqual("very-secret", settings.ApiKey);
            Assert.IsTrue(settings.EnableThinking);
            Assert.AreEqual("xhigh", settings.ReasoningEffort);
            Assert.AreEqual(1000, settings.ContextLength);
            Assert.AreEqual(200, settings.MaxNewTokens);
            Assert.AreEqual(900, settings.CompactionTarget);
            string file = Encoding.Latin1.GetString(File.ReadAllBytes(DatabasePath));
            Assert.DoesNotContain("very-secret", file);
        }

        [TestMethod]
        public void NeverUsesHtmlFromTheModel()
        {
            string html = ChatPage.ToHtml(new ChatMessage
            {
                Role = ChatMessage.Assistant, Text = "**Bold** <script>alert(1)</script>"
            });
            StringAssert.Contains(html, "<strong>Bold</strong>");
            Assert.DoesNotContain("<script>", html);
        }

        /// <summary>One line for each message: its role, the call that it answers, and its text.</summary>
        private static string[] DescribeRequest(JsonElement request)
        {
            return request.GetProperty("messages").EnumerateArray().Select(message =>
            {
                string role = message.GetProperty("role").GetString()!;
                JsonElement content = message.GetProperty("content");
                if (role == "system")
                {
                    return role;  // too long to compare
                }
                if (content.ValueKind == JsonValueKind.Array)
                {
                    Assert.StartsWith("data:image/jpeg;base64,", content[1].GetProperty("image_url").GetProperty("url").GetString()!);
                    return $"{role} photo: {content[0].GetProperty("text")}";
                }
                return role == "tool" ? $"tool {message.GetProperty("tool_call_id")} {content}" : $"{role} {content}";
            }).ToArray();
        }

        private Conversation AddConversation()
        {
            Session session = _database.AddSession("Test", _database.GetPersonalities()[0].Id);
            return new Conversation(_database, session, new ToolBox(_tools));
        }

        private async Task SendAsync(Conversation conversation, string text, PretendModelServer pretend)
        {
            using ModelServer server = Connect(pretend);
            await conversation.SendAsync(text, server, TestContext.CancellationToken);
        }

        private static ModelServer Connect(PretendModelServer pretend)
        {
            return new ModelServer(new ModelSettings
            {
                ServerUrl = pretend.Url, ModelName = "small", ContextLength = 12_000, MaxNewTokens = 4_000, CompactionTarget = 10_000
            });
        }

        private static string Usage(int tokens)
        {
            return $$$"""{"choices":[],"usage":{"total_tokens":{{{tokens}}} }}""";
        }

        private class PretendTools
        {
            private byte _photos;

            public TaskCompletionSource Waiting { get; } = new TaskCompletionSource();

            public Task<ToolResult> TakePhoto()
            {
                _photos++;
                return Task.FromResult(new ToolResult($"Photo {_photos}", new[] { _photos }));
            }

            public Task<ToolResult> Add(int a, int b)
            {
                return Task.FromResult(new ToolResult($"{a + b}"));
            }

            public async Task<ToolResult> Wait(CancellationToken cancel)
            {
                Waiting.SetResult();
                await Task.Delay(Timeout.Infinite, cancel);
                return new ToolResult("Never");
            }
        }
    }
}
