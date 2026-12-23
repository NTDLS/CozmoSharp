using System.Text.Json;

namespace Cozmos.Agent.Model
{
    /// <summary>
    /// Reads one line of JSON from the model's stream.
    /// The rules here come from Einkr, where each of them fixed a real problem with vLLM.
    /// </summary>
    internal static class ReplyReader
    {
        /// <summary>Servers don't agree on what to call the model's thoughts.</summary>
        private static readonly string[] ThinkingNames = { "reasoning_content", "reasoning", "reasoning_text" };

        public static ReplyPiece Read(string json)
        {
            using JsonDocument document = JsonDocument.Parse(json);
            JsonElement root = document.RootElement;

            // vLLM can fail in the middle of a reply. It then sends this instead of the next piece.
            if (root.TryGetProperty("error", out JsonElement error))
            {
                throw new ModelException($"The model server failed: {ReadError(error)}");
            }

            int? tokenCount = ReadTokenCount(root);
            if (!root.TryGetProperty("choices", out JsonElement choices) || choices.GetArrayLength() == 0)
            {
                return new ReplyPiece { TokenCount = tokenCount };
            }

            // One piece can hold the last thought, the first word of the answer and the reason why the
            // model stopped, all at once. So every part is read, whatever the others hold.
            JsonElement choice = choices[0];
            choice.TryGetProperty("delta", out JsonElement delta);
            return new ReplyPiece
            {
                Thinking = ThinkingNames.Select(name => ReadText(delta, name)).FirstOrDefault(text => text != "") ?? "",
                Text = ReadText(delta, "content"),
                ToolCalls = ReadToolCalls(delta),
                IsCutOff = ReadText(choice, "finish_reason") == "length",
                TokenCount = tokenCount
            };
        }

        private static List<ToolCallPiece> ReadToolCalls(JsonElement delta)
        {
            if (delta.ValueKind != JsonValueKind.Object
                || !delta.TryGetProperty("tool_calls", out JsonElement calls)
                || calls.ValueKind != JsonValueKind.Array)
            {
                return new List<ToolCallPiece>();
            }
            return calls.EnumerateArray().Select(ReadToolCall).ToList();
        }

        private static ToolCallPiece ReadToolCall(JsonElement call)
        {
            call.TryGetProperty("function", out JsonElement function);
            return new ToolCallPiece
            {
                Index = call.TryGetProperty("index", out JsonElement index) ? index.GetInt32() : 0,
                Id = ReadText(call, "id"),
                Name = ReadText(function, "name"),
                Arguments = ReadText(function, "arguments")
            };
        }

        /// <summary>Finds the message in an error, which may be plain text or an object with a message.</summary>
        public static string ReadError(JsonElement error)
        {
            string message = ReadText(error, "message");
            return message == "" ? error.ToString() : message;
        }

        private static int? ReadTokenCount(JsonElement root)
        {
            if (root.TryGetProperty("usage", out JsonElement usage)
                && usage.ValueKind == JsonValueKind.Object
                && usage.TryGetProperty("total_tokens", out JsonElement total)
                && total.TryGetInt32(out int tokenCount))
            {
                return tokenCount;
            }
            return null;
        }

        private static string ReadText(JsonElement element, string name)
        {
            if (element.ValueKind == JsonValueKind.Object
                && element.TryGetProperty(name, out JsonElement value)
                && value.ValueKind == JsonValueKind.String)
            {
                return value.GetString() ?? "";
            }
            return "";
        }
    }
}
