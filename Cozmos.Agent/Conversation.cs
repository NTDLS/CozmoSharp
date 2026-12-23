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

        /// <summary>Photos take a lot of room, so the model only gets the newest ones again.</summary>
        private const int MaxPhotos = 3;

        /// <summary>With less room than this, the model couldn't say anything useful.</summary>
        private const int MinNewTokens = 500;

        private readonly CozmoDatabase _database;
        private readonly Compactor _compactor;
        private readonly ToolBox _tools;
        private readonly List<ChatMessage> _messages;

        public Conversation(CozmoDatabase database, Session session, ToolBox tools)
        {
            _database = database;
            _tools = tools;
            _compactor = new Compactor(database);
            Session = session;
            _messages = database.GetMessages(session.Id);
        }

        /// <summary>A new message begins. It can still be empty, and grow until MessageFinished.</summary>
        public event Action<ChatMessage>? MessageStarted;

        public event Action<ChatMessage>? MessageFinished;

        /// <summary>Tells what happens to the conversation itself, such as summarizing it.</summary>
        public event Action<string>? StatusChanged;

        public Session Session { get; }

        /// <summary>The saved messages, oldest first.</summary>
        public IReadOnlyList<ChatMessage> Messages => _messages;

        /// <summary>
        /// Sends a message, and returns when the model has answered it. If it fails or is stopped, whatever
        /// was written or done so far is kept. If there is nothing to keep, the user's message is taken back
        /// too, so that it can be sent again.
        /// </summary>
        public async Task SendAsync(string text, ModelServer server, CancellationToken cancellationToken)
        {
            await CompactIfNeededAsync(server, cancellationToken);  // in case that failed last time

            ChatMessage question = new ChatMessage { SessionId = Session.Id, Role = ChatMessage.User, Text = text };
            MessageStarted?.Invoke(question);
            Save(question);
            try
            {
                for (int round = 1; round <= MaxRounds; round++)
                {
                    ChatMessage reply = await AskAsync(server, cancellationToken);
                    if (reply.ToolCalls.Count == 0)
                    {
                        await CompactIfNeededAsync(server, cancellationToken);
                        return;
                    }
                    await UseToolsAsync(reply.ToolCalls, cancellationToken);
                }
                throw new ModelException($"He did {MaxRounds} things in a row, so he was stopped. Tell him to go on if you like.");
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
                StatusChanged?.Invoke(isDone ? "The older part of this chat was summarized." : "");
            }
            catch (ModelException exception)
            {
                StatusChanged?.Invoke($"Summarizing failed. {exception.Message}");
            }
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
                Messages = GetModelMessages(),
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
                    ToolText = $"{call.Name} {call.Arguments}"
                };
                MessageStarted?.Invoke(message);

                ToolResult result = await UseToolAsync(call, cancellationToken);
                message.Text = result.Text;
                message.Photo = result.Photo;
                Save(message);
                MessageFinished?.Invoke(message);
            }
            cancellationToken.ThrowIfCancellationRequested();
        }

        private async Task<ToolResult> UseToolAsync(ToolCall call, CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return new ToolResult("Not done, because the user stopped you.");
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

        // ---------------------------------------------------------------- What the model gets to see

        private List<ModelMessage> GetModelMessages()
        {
            // Read each time, so that a change to the personality works right away.
            Personality personality = _database.GetPersonalities().First(item => item.Id == Session.PersonalityId);
            List<ModelMessage> messages = new List<ModelMessage> { new ModelMessage("system", personality.Prompt) };

            if (Session.Summary != "")
            {
                messages.Add(new ModelMessage(ChatMessage.User, $"(What happened earlier in this conversation)\n\n{Session.Summary}"));
            }

            List<ChatMessage> unsummarized = GetUnsummarized();
            HashSet<ChatMessage> withNewPhoto = unsummarized.Where(message => message.Photo != null).TakeLast(MaxPhotos).ToHashSet();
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
                messages.Add(new ModelMessage(message.Role, text)
                {
                    ToolCalls = message.ToolCalls,
                    ToolCallId = message.Role == ChatMessage.Tool ? message.ToolCallId : null
                });
            }
            messages.AddRange(photos);
            return messages;
        }

        private void Save(ChatMessage message)
        {
            _database.AddMessage(message);
            _messages.Add(message);
        }
    }
}
