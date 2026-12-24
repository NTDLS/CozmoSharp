using Cozmos.Agent.Model;
using Cozmos.Agent.Storage;
using Cozmos.Agent.Tools;

namespace Cozmos.Agent
{
    /// <summary>
    /// One session that is open. Sends what the user types to the model, lets the model use its tools
    /// until it has an answer, and saves everything.
    /// </summary>
    public class Conversation
    {
        /// <summary>Models sometimes stop without saying anything. Asking again usually helps.</summary>
        private const int MaxAttempts = 3;

        /// <summary>So that a confused model can't go on forever.</summary>
        private const int MaxRounds = 50;

        /// <summary>In agent mode, how often to try again if the server doesn't answer. That takes about 8 minutes.</summary>
        private const int MaxFailures = 10;

        /// <summary>Doing exactly the same thing more often than this in a row leads nowhere.</summary>
        private const int MaxRepeats = 5;

        private const string GoOnText =
            "You are still in agent mode. Go on with your task, or use wait_for_event if there is nothing to do right now.";

        /// <summary>What the user said is worth more than any summary of it, so this many characters stay.</summary>
        private const int MaxUserTextLength = 4_000;

        /// <summary>With less room than this, the model couldn't say anything useful.</summary>
        private const int MinNewTokens = 500;

        private readonly CozmoDatabase _database;
        private readonly Compactor _compactor;
        private readonly ToolBox _tools;
        private readonly Inbox _inbox;
        private readonly List<ChatMessage> _messages;
        private bool _isAgent;
        private string _lastCall = "";
        private int _repeats;
        private string? _emergencyReason;

        public Conversation(CozmoDatabase database, Session session, ToolBox tools, Inbox inbox)
        {
            _database = database;
            _tools = tools;
            _inbox = inbox;
            _compactor = new Compactor(database);
            Session = session;
            _messages = database.GetMessages(session);
        }

        /// <summary>A new message begins. It can still be empty, and grow until MessageFinished.</summary>
        public event Action<ChatMessage>? MessageStarted;

        public event Action<ChatMessage>? MessageFinished;

        /// <summary>Tells what happens to the conversation itself, such as summarizing it.</summary>
        public event Action<string>? StatusChanged;

        public Session Session { get; }

        /// <summary>In agent mode, pauses get longer in steps of this. Tests use a shorter one.</summary>
        public TimeSpan ShortPause { get; init; } = TimeSpan.FromSeconds(5);

        /// <summary>The newest saved messages, oldest first.</summary>
        public IReadOnlyList<ChatMessage> Messages => _messages;

        /// <summary>
        /// Sends a message, and returns when the model has answered it. In agent mode he never returns by himself,
        /// but works on the message until he is stopped, or stops himself in an emergency. If it fails or is stopped,
        /// whatever was written or done so far is kept. If there is nothing to keep, the user's message is taken
        /// back too, to send it again.
        /// </summary>
        public async Task SendAsync(string text, bool isAgent, ModelServer server, CancellationToken cancellationToken)
        {
            _isAgent = isAgent;
            _lastCall = "";
            _emergencyReason = null;
            await CompactIfNeededAsync(server, cancellationToken);  // in case that failed last time

            ChatMessage question = AddMessage(ChatMessage.User, text);
            try
            {
                if (isAgent)
                {
                    await WorkAsync(question, server, cancellationToken);
                }
                else
                {
                    await AnswerAsync(server, cancellationToken);
                }
            }
            finally
            {
                if (_messages[^1] == question)
                {
                    _database.DeleteMessage(question.Id);
                    _messages.Remove(question);
                }
                _database.SaveSession(Session);
            }
        }

        /// <summary>Lets the model use its tools until it has an answer.</summary>
        private async Task AnswerAsync(ModelServer server, CancellationToken cancellationToken)
        {
            for (int round = 1; round <= MaxRounds; round++)
            {
                ChatMessage reply = await AskAsync(server, cancellationToken);
                await UseToolsAsync(reply.ToolCalls, cancellationToken);
                if (_emergencyReason != null)
                {
                    return;
                }
                if (!ReadInbox() && reply.ToolCalls.Count == 0)
                {
                    await CompactIfNeededAsync(server, cancellationToken);
                    return;
                }
            }
            throw new ModelException($"He did {MaxRounds} things in a row, so he was stopped. Tell him to go on if you like.");
        }

        /// <summary>Agent mode: goes on until the user stops it, an emergency, or until the server is gone for too long.</summary>
        private async Task WorkAsync(ChatMessage question, ModelServer server, CancellationToken cancellationToken)
        {
            int failures = 0;
            int repliesWithoutTools = 0;
            while (_emergencyReason == null)
            {
                ReadInbox();
                if (_messages[^1].Role == ChatMessage.Assistant)
                {
                    // He only talked, or was cut off. The more often that happens, the longer he has to wait.
                    await PauseAsync(ShortPause * Math.Min(repliesWithoutTools - 1, 12), cancellationToken);
                    if (!ReadInbox())
                    {
                        AddMessage(ChatMessage.Automatic, GoOnText);
                    }
                }
                await CompactIfNeededAsync(server, cancellationToken);
                _database.SaveSession(Session);

                try
                {
                    ChatMessage reply = await AskAsync(server, cancellationToken);
                    failures = 0;
                    repliesWithoutTools = reply.ToolCalls.Count == 0 ? repliesWithoutTools + 1 : 0;
                    await UseToolsAsync(reply.ToolCalls, cancellationToken);
                }
                catch (ModelException exception) when (exception.CanRetry && _messages[^1] != question && failures < MaxFailures)
                {
                    // The server may be restarting. If it never worked at all, the user has to know right away.
                    failures++;
                    TimeSpan pause = ShortPause * Math.Min(failures * failures, 12);
                    StatusChanged?.Invoke($"{exception.Message} He tries again in {pause.TotalSeconds:F0} seconds.");
                    await PauseAsync(pause, cancellationToken);
                }
            }
        }

        /// <summary>Waits, but not any longer once the user writes something.</summary>
        private async Task PauseAsync(TimeSpan pause, CancellationToken cancellationToken)
        {
            DateTime end = DateTime.UtcNow + pause;
            while (DateTime.UtcNow < end && !_inbox.HasMessages)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(100), cancellationToken);
            }
        }

        /// <summary>Adds what the user wrote in the meantime. Returns false if there was nothing.</summary>
        private bool ReadInbox()
        {
            List<string> texts = _inbox.TakeAll();
            texts.ForEach(text => AddMessage(ChatMessage.User, text));
            return texts.Count > 0;
        }

        private ChatMessage AddMessage(string role, string text)
        {
            ChatMessage message = new ChatMessage { SessionId = Session.Id, Role = role, Text = text };
            Save(message);
            MessageStarted?.Invoke(message);
            return message;
        }

        /// <summary>
        /// Summarizes the older part if the conversation got too long. If that fails, he can still go on
        /// for a while, and it is tried again with the next message.
        /// </summary>
        private async Task CompactIfNeededAsync(ModelServer server, CancellationToken cancellationToken)
        {
            if (Session.TokenCount <= server.Settings.CompactionTarget)
            {
                return;
            }

            StatusChanged?.Invoke("Summarizing the older part of this chat...");
            try
            {
                bool isDone = await _compactor.CompactAsync(Session, GetUnsummarized(), server, cancellationToken);
                ForgetOldMessages();
                StatusChanged?.Invoke(isDone ? "The older part of this chat was summarized." : "");
            }
            catch (ModelException exception)
            {
                StatusChanged?.Invoke($"Summarizing failed. {exception.Message}");
            }
        }

        /// <summary>They stay in the database. Without this, an agent would fill the memory with photos.</summary>
        private void ForgetOldMessages()
        {
            int tooMany = _messages.Count - CozmoDatabase.MaxMessages;
            int summarized = _messages.Count(message => message.Id <= Session.LastSummarizedId);
            _messages.RemoveRange(0, Math.Clamp(tooMany, 0, summarized));
        }

        private List<ChatMessage> GetUnsummarized()
        {
            return _messages.Where(message => message.Id > Session.LastSummarizedId).ToList();
        }

        // ---------------------------------------------------------------- The model's replies

        private async Task<ChatMessage> AskAsync(ModelServer server, CancellationToken cancellationToken)
        {
            ChatMessage reply = new ChatMessage { SessionId = Session.Id, Role = ChatMessage.Assistant, IsComplete = false };
            MessageStarted?.Invoke(reply);
            try
            {
                for (int attempt = 1; attempt <= MaxAttempts && IsEmpty(reply); attempt++)
                {
                    reply.Thinking = "";
                    reply.Text = "";
                    await ReceiveAsync(reply, server, cancellationToken);
                }
                if (IsEmpty(reply))
                {
                    throw new ModelException("The model didn't say anything.");
                }
                return reply;
            }
            finally
            {
                if (!IsEmpty(reply))
                {
                    Save(reply);
                }
                MessageFinished?.Invoke(reply);
            }
        }

        private async Task ReceiveAsync(ChatMessage reply, ModelServer server, CancellationToken cancellationToken)
        {
            int room = server.Settings.ContextLength - Session.TokenCount;
            if (room < MinNewTokens)
            {
                throw new ModelException("This chat is full. Start a new one, or raise the context length in the settings.");
            }

            ModelRequest request = new ModelRequest
            {
                Messages = GetModelMessages(server.Settings.MaxPhotos),
                Tools = _tools.Definitions.ToList(),
                MaxNewTokens = Math.Min(server.Settings.MaxNewTokens, room),
                EnableThinking = server.Settings.EnableThinking
            };
            ToolCallBuilder toolCalls = new ToolCallBuilder();
            bool isCutOff = false;
            await foreach (ReplyPiece piece in server.AskAsync(request, cancellationToken))
            {
                reply.Thinking += piece.Thinking;
                reply.Text += piece.Text;
                piece.ToolCalls.ForEach(toolCalls.Add);
                isCutOff |= piece.IsCutOff;
                Session.TokenCount = piece.TokenCount ?? Session.TokenCount;
            }

            // Only now, because half a tool call is worth nothing.
            reply.ToolCalls = toolCalls.Build();
            reply.IsComplete = !isCutOff;
        }

        private static bool IsEmpty(ChatMessage reply)
        {
            return string.IsNullOrWhiteSpace(reply.Text) && reply.ToolCalls.Count == 0;
        }

        // ---------------------------------------------------------------- The tools

        /// <summary>Uses them one after the other. Every call gets a result, even if the user stops him halfway.</summary>
        private async Task UseToolsAsync(List<ToolCall> calls, CancellationToken cancellationToken)
        {
            foreach (ToolCall call in calls)
            {
                ChatMessage message = new ChatMessage
                {
                    SessionId = Session.Id, Role = ChatMessage.Tool, ToolCallId = call.Id,
                    ToolText = $"{call.Name} {(string.Equals(call.Arguments, "{}") ? "" : call.Arguments)}"
                };
                MessageStarted?.Invoke(message);

                ToolResult result = await UseToolAsync(call, cancellationToken);
                message.Text = result.Text;
                message.Photo = result.Photo;
                Save(message);
                MessageFinished?.Invoke(message);
                _emergencyReason ??= result.EmergencyReason;
            }
            if (_emergencyReason != null)
            {
                StatusChanged?.Invoke($"EMERGENCY STOP: {_emergencyReason}");
            }
            cancellationToken.ThrowIfCancellationRequested();
        }

        private async Task<ToolResult> UseToolAsync(ToolCall call, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return new ToolResult("Not done, because the user stopped you.");
            }
            if (_emergencyReason != null)
            {
                return new ToolResult("Not done, because of your emergency stop.");
            }
            if (IsRepeatedTooOften(call))
            {
                return new ToolResult($"Not done, because you did exactly this {MaxRepeats} times in a row. " +
                    "Check what that led to, and do something else first.");
            }
            try
            {
                return await _tools.RunAsync(call, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                return new ToolResult("The user stopped you before you were done.");
            }
        }

        /// <summary>Models can get stuck. Only waiting again and again is fine.</summary>
        private bool IsRepeatedTooOften(ToolCall call)
        {
            string text = $"{call.Name} {call.Arguments}";
            _repeats = text == _lastCall ? _repeats + 1 : 1;
            _lastCall = text;
            return _repeats > MaxRepeats && call.Name != "wait_for_event";
        }

        // ---------------------------------------------------------------- What the model gets to see

        private List<ModelMessage> GetModelMessages(int maxPhotos)
        {
            List<ModelMessage> messages = new List<ModelMessage> { new ModelMessage("system", GetSystemPrompt()) };

            if (Session.Summary != "")
            {
                messages.Add(new ModelMessage(ChatMessage.User,
                    $"(What the user wrote earlier, word for word)\n\n{GetEarlierUserTexts()}\n\n" +
                    $"(What happened earlier)\n\n{Session.Summary}"));
            }

            List<ChatMessage> unsummarized = GetUnsummarized();
            HashSet<ChatMessage> withNewPhoto = unsummarized.Where(message => message.Photo != null).TakeLast(maxPhotos).ToHashSet();
            List<ModelMessage> photos = new List<ModelMessage>();
            foreach (ChatMessage message in unsummarized)
            {
                if (message.Role != ChatMessage.Tool)
                {
                    messages.AddRange(photos);
                    photos.Clear();
                }

                string text = message.Text;
                if (withNewPhoto.Contains(message))
                {
                    // Many servers refuse a photo in the result of a tool, so it follows as a message of its own.
                    // All results of one reply have to stay together, so it waits until after the last one.
                    photos.Add(new ModelMessage(ChatMessage.User, $"The photo from {message.ToolText}:") { Photo = message.Photo });
                }
                else if (message.Photo != null)
                {
                    text += "\n(The photo was removed to save room. Take a new one if you need it.)";
                }
                string role = message.Role == ChatMessage.Automatic ? ChatMessage.User : message.Role;
                messages.Add(new ModelMessage(role, text)
                {
                    ToolCalls = message.ToolCalls,
                    ToolCallId = message.Role == ChatMessage.Tool ? message.ToolCallId : null
                });
            }
            messages.AddRange(photos);
            return messages;
        }

        /// <summary>Read each time, so that a change to a prompt works right away.</summary>
        private string GetSystemPrompt()
        {
            string prompt = _database.GetPersonalities().First(item => item.Id == Session.PersonalityId).Prompt;
            return _isAgent ? $"{prompt}\n\n{_database.GetUtilityPrompt(CozmoDatabase.AgentPrompt)}" : prompt;
        }

        /// <summary>
        /// After many summaries of summaries, little would be left of the task. So the user's own words stay,
        /// oldest first. If there isn't enough room, the oldest and the longest are left out.
        /// </summary>
        private string GetEarlierUserTexts()
        {
            string result = "";
            foreach (string text in _database.GetSummarizedUserTexts(Session))
            {
                if (result.Length + text.Length <= MaxUserTextLength)
                {
                    result = $"- {text}\n{result}";
                }
            }
            return result == "" ? "(too long to repeat)" : result.TrimEnd();
        }

        private void Save(ChatMessage message)
        {
            _database.AddMessage(message);
            _messages.Add(message);
        }
    }
}
