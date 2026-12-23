using System.Text.Json;

namespace Cozmos.Agent.Model
{
    /// <summary>One message for the model server.</summary>
    public class ModelMessage
    {
        public ModelMessage(string role, string text)
        {
            Role = role;
            Text = text;
        }

        /// <summary>"system", "user", "assistant" or "tool".</summary>
        public string Role { get; }

        public string Text { get; }

        /// <summary>The tools that the model wanted to use in this message.</summary>
        public List<ToolCall> ToolCalls { get; init; } = new List<ToolCall>();

        /// <summary>Which call this is the result of. Only for the role "tool".</summary>
        public string? ToolCallId { get; init; }

        /// <summary>A JPEG file for the model to look at. Only for the role "user".</summary>
        public byte[]? Photo { get; init; }

        /// <summary>The message in the form that an OpenAI-compatible server wants.</summary>
        public Dictionary<string, object> ToJson()
        {
            Dictionary<string, object> json = new Dictionary<string, object> { ["role"] = Role, ["content"] = Text };
            if (ToolCalls.Count > 0)
            {
                json["tool_calls"] = ToolCalls.Select(call => new
                {
                    id = call.Id,
                    type = "function",
                    function = new { name = call.Name, arguments = GetArguments(call) }
                });
            }
            if (ToolCallId != null)
            {
                json["tool_call_id"] = ToolCallId;
            }
            if (Photo != null)
            {
                string url = "data:image/jpeg;base64," + Convert.ToBase64String(Photo);
                json["content"] = new object[]
                {
                    new { type = "text", text = Text },
                    new { type = "image_url", image_url = new { url } }
                };
            }
            return json;
        }

        /// <summary>
        /// vLLM refuses the whole conversation if the arguments of an old call aren't a JSON object. The
        /// result of that call already tells the model about its mistake, so leave them out.
        /// </summary>
        private static string GetArguments(ToolCall call)
        {
            try
            {
                using JsonDocument document = JsonDocument.Parse(call.Arguments);
                return document.RootElement.ValueKind == JsonValueKind.Object ? call.Arguments : "{}";
            }
            catch (JsonException)
            {
                return "{}";
            }
        }
    }
}
