using Cozmos.Api;
using Cozmos.Api.Events;
using Cozmos.Api.Jobs;
using Cozmos.Api.Mcp;
using Cozmos.Library;
using Cozmos.Library.Face;
using Cozmos.Library.Protocol;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text.Json;

namespace Cozmos.Tests
{
    /// <summary>Uses the real MCP server like an LLM's program would, but without a Cozmo.</summary>
    [TestClass]
    public class McpTests
    {
        private static readonly ManualResetEventSlim SlowToolStarted = new ManualResetEventSlim();
        private static readonly ManualResetEventSlim SlowToolCancelled = new ManualResetEventSlim();
        private static WebApplication _app = null!;

        [ClassInitialize]
        public static async Task Start(TestContext context)
        {
            _app = Program.Build(
                new[] { "--Cozmo:Port=5598", "--Cozmo:ConnectAtStart=false", "--Cozmo:HoldToTalk=false" },
                services => services.AddSingleton(McpServerTool.Create(
                    WaitForCancel, new McpServerToolCreateOptions { Name = "slow_tool" })));
            await _app.StartAsync(CancellationToken.None);
        }

        [ClassCleanup]
        public static async Task Stop()
        {
            await _app.DisposeAsync();
        }

        [TestMethod]
        public async Task DescribesTheToolsForTheLlm()
        {
            await using McpClient client = await Connect();
            IList<McpClientTool> tools = await client.ListToolsAsync();
            string[] names =
            {
                "get_status", "get_events", "take_picture", "scan_sides", "scan_circle", "find_visitor", "wait_for_visitor", "find_cube", "pick_up_cube", "put_down_cube", "drive", "turn", "move_head", "move_arm", "react", "stop",
                "set_emotion", "say", "show", "set_lights", "slow_tool"
            };
            CollectionAssert.AreEquivalent(names, tools.Select(tool => tool.Name).ToArray());

            JsonElement distance = GetInput(tools, "drive", "distanceMm");
            Assert.AreEqual(-100, distance.GetProperty("minimum").GetDouble());
            Assert.AreEqual(500, distance.GetProperty("maximum").GetDouble());
            Assert.Contains("forward", distance.GetProperty("description").GetString()!);
            Assert.AreEqual(16, GetInput(tools, "react", "reaction").GetProperty("enum").GetArrayLength());
            Assert.Contains("Heart", GetInput(tools, "show", "icon").GetRawText());
            Assert.DoesNotContain("cancel", tools.Single(tool => tool.Name == "drive").JsonSchema.GetRawText());
        }

        [TestMethod]
        public async Task WritesEveryLimitInWords()
        {
            await using McpClient client = await Connect();
            foreach (McpClientTool tool in await client.ListToolsAsync())
            {
                if (!tool.JsonSchema.TryGetProperty("properties", out JsonElement inputs))
                {
                    continue;
                }
                foreach (JsonProperty input in inputs.EnumerateObject())
                {
                    // Not every LLM gets to see these two, but they all see the description.
                    foreach (string limit in new[] { "minimum", "maximum" })
                    {
                        if (input.Value.TryGetProperty(limit, out JsonElement number))
                        {
                            Assert.Contains(number.GetRawText(), input.Value.GetProperty("description").GetString()!, $"{tool.Name} {input.Name}");
                        }
                    }
                }
            }
        }

        [TestMethod]
        public async Task ARefusalIsAnAnswerAndNotAnException()
        {
            CozmoTools tools = ActivatorUtilities.CreateInstance<CozmoTools>(_app.Services);
            Assert.IsTrue((await tools.Drive(-200)).IsError);
            Assert.IsTrue((await tools.Say()).IsError);
            Assert.IsTrue((await tools.SetLights("Purplish")).IsError);
            Assert.IsTrue((await tools.TakePicture()).IsError);
            Assert.IsTrue((await tools.ScanSides()).IsError);
        }

        [TestMethod]
        [DataRow("drive", "{\"distanceMm\": 100}", "not connected")]
        [DataRow("drive", "{\"distanceMm\": 900}", "between -100 and 500")]
        [DataRow("drive", "{}", "distanceMm")]
        [DataRow("turn", "{\"degrees\": -400}", "between -360 and 360")]
        [DataRow("react", "{\"reaction\": \"Jump\"}", "one of the names")]
        [DataRow("take_picture", "{}", "not connected")]
        [DataRow("scan_sides", "{}", "not connected")]
        [DataRow("scan_circle", "{}", "not connected")]
        [DataRow("find_visitor", "{\"visitor\": \"Cat\"}", "not connected")]
        [DataRow("find_visitor", "{\"visitor\": \"Horse\"}", "one of the names")]
        [DataRow("wait_for_visitor", "{}", "not connected")]
        [DataRow("wait_for_visitor", "{\"seconds\": 900}", "between 1 and 600")]
        [DataRow("find_cube", "{}", "not connected")]
        [DataRow("pick_up_cube", "{}", "not connected")]
        [DataRow("put_down_cube", "{}", "not connected")]
        [DataRow("find_cube", "{\"cube\": \"Toaster\"}", "one of the names")]
        [DataRow("say", "{}", "at least one")]
        [DataRow("set_lights", "{\"front\": \"Purplish\"}", "not a color")]
        public async Task ExplainsErrors(string tool, string arguments, string expected)
        {
            await using McpClient client = await Connect();
            CallToolResult result = await Call(client, tool, arguments);
            Console.WriteLine(GetText(result));
            Assert.IsTrue(result.IsError);
            Assert.StartsWith("Error: ", GetText(result));
            Assert.Contains(expected, GetText(result));
        }

        [TestMethod]
        public async Task TellsWhatIsNewOnlyOnce()
        {
            await using McpClient client = await Connect();
            _app.Services.GetRequiredService<EventLog>().Add(EventKind.Heard, "come here");
            Assert.Contains("Heard: come here", GetText(await Call(client, "stop", "{}")));

            string status = GetText(await Call(client, "get_status", "{}"));
            Assert.Contains("not connected", status);
            Assert.DoesNotContain("come here", status);
            Assert.Contains("come here", GetText(await Call(client, "get_events", "{}")));
        }

        [TestMethod]
        public async Task OnlyTellsWhatBelongsToTheTool()
        {
            const string Place = "heading 0 degrees, position x 120 y 0 mm";
            CozmoRobot robot = MakeConnectedRobot();
            EventLog events = new EventLog(NullLogger<EventLog>.Instance);
            JobRunner jobs = new JobRunner(robot, events);
            CozmoActions actions = new CozmoActions(robot, jobs, events, new ApiSettings());
            CozmoTools tools = new CozmoTools(actions, events, new ToolText(actions, events));

            Assert.AreEqual("Head to 10 degrees: His head is at 10 degrees.", GetText(await tools.MoveHead(10)));
            Assert.AreEqual("Emotion: He looks Happy.", GetText(await tools.SetEmotion(Emotion.Happy)));
            Assert.AreEqual($"Stopped.\nNow: {Place}. He is on his charger.", await tools.Stop());
            Assert.StartsWith($"Now: {Place}, head 10 degrees, arm 45 mm, looks Happy, battery 4.8 V, on his charger", tools.GetStatus());
            Assert.AreEqual($"Photo.\nTaken from: {Place}, head 10 degrees.", new ToolText(actions, events).DescribePhoto("Photo."));
        }

        /// <summary>He only looks connected. Nothing is sent, and his sensors never change.</summary>
        private static CozmoRobot MakeConnectedRobot()
        {
            using MemoryStream stream = new MemoryStream();
            using BinaryWriter writer = new BinaryWriter(stream);
            float head = float.DegreesToRadians(10);
            writer.Write(new byte[12]);
            foreach (float value in new[] { 120f, -0.3f, 0, -0.001f, 0, 0, 0, head, 0, 0, 0, 0, 0, 0, 0, 4.8f })
            {
                writer.Write(value);
            }
            writer.Write(0x1000u);  // on his charger
            writer.Write(new byte[8]);

            Connection connection = new Connection(new IPEndPoint(IPAddress.Loopback, 5599));
            SetField(connection, "_lastContact", TimeSpan.FromHours(1));  // so that contact is never lost
            CozmoRobot robot = new CozmoRobot();
            SetField(robot, "_connection", connection);
            SetField(robot, "_sensors", SensorState.FromBytes(stream.ToArray()));
            return robot;
        }

        private static void SetField(object target, string name, object value)
        {
            target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(target, value);
        }

        [TestMethod]
        [DataRow(false, "2025-06-18")]
        [DataRow(false, null)]
        [DataRow(true, "2025-06-18")]
        [DataRow(true, null)]
        [DoNotParallelize]
        public async Task CancelReachesATool(bool disappears, string? version)
        {
            SlowToolStarted.Reset();
            SlowToolCancelled.Reset();
            List<Stream> connections = new List<Stream>();
            using HttpClient http = new HttpClient(new SocketsHttpHandler
            {
                ConnectCallback = async (context, cancel) =>
                {
                    TcpClient connection = new TcpClient();
                    await connection.ConnectAsync(context.DnsEndPoint.Host, context.DnsEndPoint.Port, cancel);
                    connections.Add(connection.GetStream());
                    return connections[^1];
                }
            });
            await using McpClient client = await Connect(http, version);
            using CancellationTokenSource stop = new CancellationTokenSource();
            Task call = client.CallToolAsync("slow_tool", cancellationToken: stop.Token).AsTask();
            Assert.IsTrue(SlowToolStarted.Wait(5000));

            if (disappears)
            {
                connections.ForEach(connection => connection.Dispose());  // as if the program had crashed
            }
            else
            {
                stop.Cancel();
            }
            Assert.IsTrue(SlowToolCancelled.Wait(3000), "The tool did not notice.");
            await Assert.ThrowsAsync<Exception>(() => call);
        }

        private static async Task<string> WaitForCancel(CancellationToken cancel)
        {
            SlowToolStarted.Set();
            using (cancel.Register(SlowToolCancelled.Set))
            {
                await Task.Delay(10000, cancel);
            }
            return "";
        }

        private static async Task<McpClient> Connect(HttpClient? http = null, string? version = null)
        {
            HttpClientTransport transport = new HttpClientTransport(
                new HttpClientTransportOptions { Endpoint = new Uri("http://localhost:5598/mcp") },
                http ?? new HttpClient(), null, http == null);
            return await McpClient.CreateAsync(transport, new McpClientOptions { ProtocolVersion = version });
        }

        private static async Task<CallToolResult> Call(McpClient client, string tool, string arguments)
        {
            return await client.CallToolAsync(tool, JsonSerializer.Deserialize<Dictionary<string, object?>>(arguments));
        }

        private static string GetText(CallToolResult result)
        {
            return string.Join("\n", result.Content.OfType<TextContentBlock>().Select(block => block.Text));
        }

        private static JsonElement GetInput(IList<McpClientTool> tools, string tool, string input)
        {
            return tools.Single(t => t.Name == tool).JsonSchema.GetProperty("properties").GetProperty(input);
        }
    }
}
