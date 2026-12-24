using Cozmos.Api.Replies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Reflection;

namespace Cozmos.Api
{
    /// <summary>Explains what is wrong with a request, so that the LLM can correct it.</summary>
    public static class BadRequestText
    {
        public static IActionResult CreateReply(ActionContext context)
        {
            // Names that start with $ are places in JSON that could not be read. Then the other
            // messages only say that the request is missing, which does not help.
            List<KeyValuePair<string, ModelStateEntry>> problems = context.ModelState
                .Where(entry => entry.Value!.Errors.Count > 0)
                .Select(entry => KeyValuePair.Create(entry.Key, entry.Value!))
                .ToList();
            if (problems.Any(problem => problem.Key.StartsWith('$')))
            {
                problems.RemoveAll(problem => !problem.Key.StartsWith('$'));
            }

            IEnumerable<string> messages = problems.Select(problem =>
                DescribeNames(context, problem.Key) ?? problem.Value.Errors[0].ErrorMessage);
            return new BadRequestObjectResult(new ErrorReply(string.Join(" ", messages)));
        }

        /// <summary>Lists the names to choose from, or returns null if this is not a list of names.</summary>
        private static string? DescribeNames(ActionContext context, string key)
        {
            string field = key.TrimStart('$', '.');
            foreach (Type type in context.ActionDescriptor.Parameters.Select(parameter => parameter.ParameterType))
            {
                PropertyInfo? property = type.GetProperty(
                    field, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (property == null)
                {
                    continue;
                }

                Type valueType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                if (valueType.IsEnum)
                {
                    return $"{field} must be one of: {string.Join(", ", Enum.GetNames(valueType))}.";
                }
            }
            return null;
        }
    }
}
