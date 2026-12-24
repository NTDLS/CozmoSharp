using System.Text;
using Cozmos.Agent.Model;
using Cozmos.Agent.Storage;

namespace Cozmos.Agent
{
    /// <summary>
    /// Makes room in a long conversation, by letting the model summarize the older part. The messages
    /// themselves stay in the database, but from then on the model only gets the summary of them.
    /// </summary>
    public class Compactor
    {
        /// <summary>The newest messages, up to about this many tokens, stay word for word.</summary>
        private const int KeepTokens = 8_000;

        /// <summary>What a tool answered matters less than what came of it, so long answers are cut here.</summary>
        private const int MaxToolTextLength = 2_000;

        /// <summary>About right for English. Only used where the server's own count can't help.</summary>
        private const float CharactersPerToken = 3.5f;

        private readonly CozmoDatabase _database;

        public Compactor(CozmoDatabase database)
        {
            _database = database;
        }

        /// <summary>Summarizes everything but the newest messages, and saves the summary in the session.</summary>
        /// <param name="session">The session that got too long.</param>
        /// <param name="messages">Its messages that aren't summarized yet, oldest first.</param>
        /// <param name="server">The model that writes the summary.</param>
        /// <param name="cancellationToken">Stops it, and leaves everything as it was.</param>
        /// <returns>False if there is nothing old enough to summarize.</returns>
        public async Task<bool> CompactAsync(
            Session session, List<ChatMessage> messages, ModelServer server, CancellationToken cancellationToken)
        {
            int keepTokens = Math.Min(KeepTokens, server.Settings.CompactionTarget / 4);
            List<ChatMessage> older = messages.Take(FindFirstToKeep(messages, keepTokens)).ToList();
            if (older.Count == 0)
            {
                return false;
            }

            string summary = await SummarizeAsync(session.Summary, older, server, cancellationToken);
            int savedTokens = older.Sum(CountTokens) + CountTokens(session.Summary) - CountTokens(summary);

            session.Summary = summary;
            session.LastSummarizedId = older[^1].Id;
            session.TokenCount = Math.Max(0, session.TokenCount - savedTokens);  // until the server counts again
            _database.SaveSession(session);
            return true;
        }

        /// <summary>Goes back from the newest message until there is enough to keep.</summary>
        private static int FindFirstToKeep(List<ChatMessage> messages, int keepTokens)
        {
            int first = messages.Count;
            int tokens = 0;
            while (first > 0 && tokens + CountTokens(messages[first - 1]) <= keepTokens)
            {
                first--;
                tokens += CountTokens(messages[first]);
            }

            // The result of a tool makes no sense without the message that asked for it.
            while (first < messages.Count && messages[first].Role == ChatMessage.Tool)
            {
                first++;
            }
            return first;
        }

        private async Task<string> SummarizeAsync(
            string oldSummary, List<ChatMessage> messages, ModelServer server, CancellationToken cancellationToken)
        {
            StringBuilder text = new StringBuilder();
            if (oldSummary != "")
            {
                text.AppendLine($"<earlier_summary>\n{oldSummary}\n</earlier_summary>\n");
            }
            text.AppendLine("<conversation>");
            messages.ForEach(message => text.AppendLine(Describe(message)));
            text.AppendLine("</conversation>");

            ModelRequest request = new ModelRequest
            {
                Messages = new List<ModelMessage>
                {
                    new ModelMessage("system", _database.GetUtilityPrompt(CozmoDatabase.CompactionPrompt)),
                    new ModelMessage("user", text.ToString())
                },
                MaxNewTokens = server.Settings.MaxNewTokens
            };

            string summary = "";
            await foreach (ReplyPiece piece in server.AskAsync(request, cancellationToken))
            {
                summary += piece.Text;
                if (piece.IsCutOff)
                {
                    throw new ModelException("The summary got too long. Raise the most new tokens in the settings.");
                }
            }
            return summary.Trim() == "" ? throw new ModelException("The model wrote no summary.") : summary.Trim();
        }

        private static string Describe(ChatMessage message)
        {
            if (message.Role == ChatMessage.Tool)
            {
                string result = message.Text.Length <= MaxToolTextLength
                    ? message.Text
                    : message.Text[..MaxToolTextLength] + " (cut off)";
                return $"[Tool {message.ToolText}]: {result}";
            }
            if (message.Role == ChatMessage.Automatic)
            {
                return $"[Automatic]: {message.Text}";
            }
            return message.Role == ChatMessage.User ? $"[User]: {message.Text}" : $"[Cozmo]: {message.Text}";
        }

        private static int CountTokens(ChatMessage message)
        {
            return CountTokens(message.Text) + message.ToolCalls.Sum(call => CountTokens(call.Name + call.Arguments));
        }

        private static int CountTokens(string text)
        {
            return (int)MathF.Ceiling(text.Length / CharactersPerToken);
        }
    }
}
