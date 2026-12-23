using System.Text.Json;
using System.Text.RegularExpressions;
using Cozmos.Agent.Model;
using Cozmos.Agent.Tools;
using Cozmos.Library;

namespace Cozmos.Tests
{
    /// <summary>Tests what the model in the chat gets to see of Cozmo's tools, without a Cozmo.</summary>
    [TestClass]
    public class CozmoToolsTests
    {
        private readonly ToolBox _tools = new ToolBox(new CozmoTools(new CozmoRobot()));

        public TestContext TestContext { get; set; } = null!;

        [TestMethod]
        public void OffersEveryTool()
        {
            string[] names =
            {
                "get_status", "take_picture", "scan_sides", "scan_circle", "find_cube", "pick_up_cube", "put_down_cube",
                "drive", "turn", "move_head", "move_arm", "react", "set_emotion", "say", "play_chirp", "show_text",
                "show_icon", "set_lights"
            };
            CollectionAssert.AreEquivalent(names, GetTools().Select(tool => tool.GetProperty("name").GetString()).ToArray());
            Assert.IsTrue(GetTools().All(tool => tool.GetProperty("description").GetString() != ""));
        }

        [TestMethod]
        public void DescribesTheInputs()
        {
            JsonElement drive = GetTools().Single(tool => tool.GetProperty("name").GetString() == "drive").GetProperty("parameters");
            Assert.AreEqual("distanceMm", drive.GetProperty("required").EnumerateArray().Single().GetString());
            string text = drive.GetRawText();
            Assert.Contains("-100 to 500", text);
            Assert.Contains("\"Slow\"", text);
            Assert.DoesNotContain("cancel", text);
        }

        [TestMethod]
        [DataRow("drive", """{"distanceMm": 900}""", "between -100 and 500")]
        [DataRow("drive", """{"distanceMm": "far"}""", "wrong type")]
        [DataRow("drive", "{}", "distanceMm")]
        [DataRow("drive", """{"distanceMm": 50, "speed": "Slow"}""", "not connected")]
        [DataRow("drive", """{"distance": 50}""", "no input called distance")]
        [DataRow("drive", """{"distanceMm": 5""", "wrong type")]
        [DataRow("turn", """{"degrees": -400}""", "between -360 and 360")]
        [DataRow("move_head", """{"degrees": 50}""", "between -25 and 44.5")]
        [DataRow("move_arm", """{"heightMm": 20}""", "between 32 and 92")]
        [DataRow("react", """{"reaction": "Jump"}""", "one of the names")]
        [DataRow("find_cube", """{"cube": "Toaster"}""", "one of the names")]
        [DataRow("find_cube", """{"cube": "Lamp"}""", "not connected")]
        [DataRow("pick_up_cube", "{}", "not connected")]
        [DataRow("take_picture", "{}", "not connected")]
        [DataRow("say", """{"text": ""}""", "between 1 and 500")]
        [DataRow("set_lights", """{"color": "Purplish"}""", "not a color")]
        [DataRow("fly", "{}", "no tool called fly")]
        public async Task ExplainsWhatIsWrong(string name, string arguments, string expected)
        {
            ToolCall call = new ToolCall { Name = name, Arguments = arguments };
            ToolResult result = await _tools.RunAsync(call, TestContext.CancellationToken);
            Console.WriteLine(result.Text);
            Assert.StartsWith("Error: ", result.Text);
            Assert.Contains(expected, result.Text);
        }

        [TestMethod]
        public void OnlyMentionsToolsThatExist()
        {
            string[] names = GetTools().Select(tool => tool.GetProperty("name").GetString()!).ToArray();
            foreach (JsonElement tool in GetTools())
            {
                foreach (Match match in Regex.Matches(tool.GetProperty("description").GetString()!, "[a-z]+_[a-z_]+"))
                {
                    Assert.Contains(match.Value, names);
                }
            }
        }

        private List<JsonElement> GetTools()
        {
            return JsonSerializer.SerializeToElement(_tools.Definitions).EnumerateArray()
                .Select(definition => definition.GetProperty("function")).ToList();
        }
    }
}
