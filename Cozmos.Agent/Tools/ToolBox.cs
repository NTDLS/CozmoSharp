using System.Reflection;
using System.Text.Json;
using Cozmos.Agent.Model;
using Cozmos.Library;
using Microsoft.Extensions.AI;

namespace Cozmos.Agent.Tools
{
    /// <summary>
    /// The tools that the model can use. Every public method that returns a Task of ToolResult is one.
    /// The model decides from the names and descriptions what to use.
    /// </summary>
    public class ToolBox
    {
        private readonly List<AIFunction> _tools;

        /// <param name="owner">The object with the methods.</param>
        public ToolBox(object owner)
        {
            _tools = owner.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance)
                .Where(method => method.ReturnType == typeof(Task<ToolResult>))
                .Select(method => AIFunctionFactory.Create(method, owner, new AIFunctionFactoryOptions
                {
                    Name = JsonNamingPolicy.SnakeCaseLower.ConvertName(method.Name),  // TakePicture becomes take_picture
                    MarshalResult = (result, type, cancel) => ValueTask.FromResult(result)
                }))
                .ToList();
        }

        /// <summary>The names, descriptions and inputs, in the form that the model server wants.</summary>
        public IEnumerable<object> Definitions => _tools.Select(tool => new
        {
            type = "function",
            function = new { name = tool.Name, description = tool.Description, parameters = tool.JsonSchema }
        });

        /// <summary>
        /// Uses a tool. A mistake by the model or a refusal by Cozmo is also a result, because the model
        /// can learn from it. So is a bug, because the model may know another way, or can use emergency_stop.
        /// Only a stop by the user throws an exception.
        /// </summary>
        public async Task<ToolResult> RunAsync(ToolCall call, CancellationToken cancel)
        {
            AIFunction? tool = _tools.Find(item => item.Name == call.Name);
            if (tool == null)
            {
                return Error($"There is no tool called {call.Name}.");
            }

            try
            {
                Dictionary<string, object?> arguments =
                    JsonSerializer.Deserialize<Dictionary<string, object?>>(call.Arguments) ?? new Dictionary<string, object?>();

                // Otherwise a wrong name would be ignored, and he would do something else than the model meant.
                string? unknown = arguments.Keys.FirstOrDefault(name => !GetInputNames(tool).Contains(name));
                if (unknown != null)
                {
                    return Error($"{call.Name} has no input called {unknown}. It has: {string.Join(", ", GetInputNames(tool))}.");
                }
                return (ToolResult)(await tool.InvokeAsync(new AIFunctionArguments(arguments), cancel))!;
            }
            catch (JsonException exception)
            {
                return Error("A value has the wrong type, or is not one of the names in the list. " + exception.Message);
            }
            catch (Exception exception) when (exception is CozmoException || exception is ArgumentException)
            {
                return Error(exception.Message);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                return Error($"Something unexpected went wrong in {call.Name}: {exception.GetType().Name}, {exception.Message}");
            }
        }

        private static ToolResult Error(string message)
        {
            return new ToolResult("Error: " + message);
        }

        private static List<string> GetInputNames(AIFunction tool)
        {
            return tool.JsonSchema.TryGetProperty("properties", out JsonElement inputs)
                ? inputs.EnumerateObject().Select(input => input.Name).ToList()
                : new List<string>();
        }
    }
}
