using Cozmos.Agent;
using Cozmos.Agent.Model;
using Cozmos.Agent.Storage;
using Cozmos.Agent.Tools;
using Cozmos.Library;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Cozmos.Tests
{
    /// <summary>Tests what the model in the chat gets to see of Cozmo's tools, without a Cozmo.</summary>
    [TestClass]
    public class CozmoToolsTests
    {
        private readonly Inbox _inbox = new Inbox();
        private readonly ToolBox _tools;

        public CozmoToolsTests()
        {
            _tools = new ToolBox(new CozmoTools(new CozmoRobot(), _inbox));
        }

        public TestContext TestContext { get; set; } = null!;

        [TestMethod]
        public void OffersEveryTool()
        {
            string[] names =
            {
                "get_status", "take_picture", "scan_sides", "scan_circle", "wait_for_event", "find_visitor", "find_cube", "pick_up_cube", "put_down_cube",
                "drive", "turn", "move_head", "move_arm", "react", "set_emotion", "say", "play_chirp", "show_text",
                "show_icon", "set_lights", "emergency_stop"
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
        [DataRow("find_visitor", """{"visitor": "Cat"}""", "not connected")]
        [DataRow("find_visitor", """{"visitor": "Horse"}""", "one of the names")]
        [DataRow("take_picture", "{}", "not connected")]
        [DataRow("say", """{"text": ""}""", "between 1 and 500")]
        [DataRow("set_lights", """{"color": "Purplish"}""", "not a color")]
        [DataRow("wait_for_event", """{"seconds": 900}""", "between 1 and 600")]
        [DataRow("emergency_stop", "{}", "reason")]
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
        [DataRow("", "1 seconds passed")]
        [DataRow("Hello", "The user wrote")]
        public async Task WaitsForTheUserEvenWithoutABody(string message, string expected)
        {
            if (message != "")
            {
                _inbox.Add(message);
            }
            ToolCall call = new ToolCall { Name = "wait_for_event", Arguments = """{"seconds": 1}""" };
            ToolResult result = await _tools.RunAsync(call, TestContext.CancellationToken);
            Assert.StartsWith(expected, result.Text);
        }

        [TestMethod]
        public async Task CanStopInAnEmergencyEvenWithoutABody()
        {
            ToolCall call = new ToolCall { Name = "emergency_stop", Arguments = """{"reason": "I smell smoke."}""" };
            ToolResult result = await _tools.RunAsync(call, TestContext.CancellationToken);
            Assert.AreEqual("I smell smoke.", result.EmergencyReason);
            Assert.StartsWith("You stopped everything.", result.Text);
        }

        [TestMethod]
        [DataRow(0x0u, false, "Now: heading 0 degrees, position x 120 y 0 mm.")]
        [DataRow(0x1000u, true, "Now: heading 0 degrees, position x 120 y 0 mm. You are on your charger. Your battery is low.")]
        public void OnlyTellsWhatBelongsToTheTool(uint status, bool isBatteryLow, string expectedPlace)
        {
            SensorState sensors = MakeSensors(status);
            Assert.AreEqual(expectedPlace, CozmoTools.DescribePlace(sensors, isBatteryLow));
            Assert.AreEqual("Taken from: heading 0 degrees, position x 120 y 0 mm, head 10 degrees.", CozmoTools.DescribeView(sensors));
        }

        /// <summary>With tiny negative numbers, which should not show as "-0".</summary>
        private static SensorState MakeSensors(uint status)
        {
            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);
            float head = float.DegreesToRadians(10);
            writer.Write(new byte[12]);
            foreach (float value in new[] { 120f, -0.3f, 0, -0.001f, 0, 0, 0, head, 0, 0, 0, 0, 0, 0, 0, 4.8f })
            {
                writer.Write(value);
            }
            writer.Write(status);
            writer.Write(new byte[8]);
            return SensorState.FromBytes(stream.ToArray());
        }

        [TestMethod]
        public void OnlyMentionsToolsThatExist()
        {
            string[] names = GetTools().Select(tool => tool.GetProperty("name").GetString()!).ToArray();
            List<string> texts = GetTools().Select(tool => tool.GetProperty("description").GetString()!).ToList();
            texts.Add(FirstPrompts.Cozmo);
            texts.Add(FirstPrompts.Generic);
            texts.Add(FirstPrompts.Marvin);  // the others share his part about the body
            texts.Add(FirstPrompts.AgentMode);
            foreach (string text in texts)
            {
                foreach (Match match in Regex.Matches(text, "[a-z]+_[a-z_]+"))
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
