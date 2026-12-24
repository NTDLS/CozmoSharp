using Cozmos.Api;
using Microsoft.AspNetCore.Builder;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Cozmos.Tests
{
    /// <summary>Runs the real API, but without a Cozmo.</summary>
    [TestClass]
    public class ApiTests
    {
        private const string Address = "http://127.0.0.1:5599/";

        private static readonly HttpClient Client = new HttpClient { BaseAddress = new Uri(Address) };
        private static WebApplication _app = null!;

        [ClassInitialize]
        public static async Task Start(TestContext context)
        {
            _app = Program.Build(new[] { "--Cozmo:Port=5599", "--Cozmo:ConnectAtStart=false", "--Cozmo:HoldToTalk=false" });
            await _app.StartAsync(CancellationToken.None);
        }

        [ClassCleanup]
        public static async Task Stop()
        {
            await _app.DisposeAsync();
        }

        [TestMethod]
        [DataRow("drive", "{\"distanceMm\": 501}", "between -100 and 500")]
        [DataRow("drive", "{\"distanceMm\": -101}", "between -100 and 500")]
        [DataRow("drive", "{}", "distanceMm")]
        [DataRow("drive", "{\"distance_cm\": 5}", "distance_cm")]
        [DataRow("drive", "{\"distanceMm\": \"far\"}", "distanceMm")]
        [DataRow("turn", "{\"degrees\": 400}", "between -360 and 360")]
        [DataRow("head", "{\"degrees\": 60}", "between -25 and 44.5")]
        [DataRow("arm", "{\"heightMm\": 10}", "between 32 and 92")]
        [DataRow("emotion", "{\"emotion\": \"Hungry\"}", "Neutral, Happy")]
        [DataRow("emotion", "{\"emotion\": 3}", "Neutral, Happy")]
        [DataRow("react", "{\"reaction\": \"Jump\"}", "Nod, Greet")]
        [DataRow("say", "{\"text\": \"\"}", "Text")]
        [DataRow("find-visitor", "{\"visitor\": \"Horse\"}", "Person, Cat, Dog")]
        [DataRow("wait-for-visitor", "{\"seconds\": 900}", "between 1 and 600")]
        [DataRow("volume", "{\"percent\": 101}", "between 0 and 100")]
        public async Task ExplainsBadRequests(string path, string json, string expected)
        {
            using StringContent content = new StringContent(json, null, "application/json");
            using HttpResponseMessage reply = await Client.PostAsync(path, content);
            Assert.AreEqual(HttpStatusCode.BadRequest, reply.StatusCode);
            Assert.Contains(expected, await ReadError(reply));
        }

        [TestMethod]
        [DataRow("drive", "{\"distanceMm\": 100}")]
        [DataRow("drive", "{\"distanceMm\": 100, \"background\": true}")]
        [DataRow("emotion", "{\"emotion\": \"Happy\"}")]
        [DataRow("say", "{\"text\": \"Hello\"}")]
        [DataRow("show/icon", "{\"icon\": \"Heart\"}")]
        [DataRow("lights/back", "{\"front\": \"Red\"}")]
        public async Task SaysWhenHeIsNotConnected(string path, string json)
        {
            using StringContent content = new StringContent(json, null, "application/json");
            using HttpResponseMessage reply = await Client.PostAsync(path, content);
            Assert.AreEqual(HttpStatusCode.Conflict, reply.StatusCode);
            Assert.Contains("not connected", await ReadError(reply));
        }

        [TestMethod]
        public async Task StatusAndStopWorkWithoutCozmo()
        {
            JsonElement status = await Client.GetFromJsonAsync<JsonElement>("status");
            Assert.IsFalse(status.GetProperty("isConnected").GetBoolean());
            Assert.AreEqual("Neutral", status.GetProperty("emotion").GetString());
            using HttpResponseMessage stop = await Client.PostAsync("stop", null);
            Assert.AreEqual(HttpStatusCode.OK, stop.StatusCode);
            using HttpResponseMessage photo = await Client.GetAsync("photo");
            Assert.AreEqual(HttpStatusCode.Conflict, photo.StatusCode);
            using HttpResponseMessage job = await Client.GetAsync("jobs/99");
            Assert.AreEqual(HttpStatusCode.NotFound, job.StatusCode);
        }

        [TestMethod]
        public async Task RefusesOtherHostNames()
        {
            // A web page could otherwise reach him through a name that points at this PC.
            using HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "stop");
            request.Headers.Host = "example.com";
            using HttpResponseMessage reply = await Client.SendAsync(request);
            Assert.AreEqual(HttpStatusCode.BadRequest, reply.StatusCode);
        }

        [TestMethod]
        public async Task DescribesItselfForTheLlm()
        {
            string text = await Client.GetStringAsync("openapi/v1.json");
            JsonElement document = JsonDocument.Parse(text).RootElement;
            JsonElement schemas = document.GetProperty("components").GetProperty("schemas");

            JsonElement distance = schemas.GetProperty("DriveRequest").GetProperty("properties").GetProperty("distanceMm");
            Assert.AreEqual(-100, distance.GetProperty("minimum").GetInt32());
            Assert.AreEqual(500, distance.GetProperty("maximum").GetInt32());
            Assert.Contains("backward", distance.GetProperty("description").GetString()!);
            Assert.AreEqual(16, schemas.GetProperty("Reaction").GetProperty("enum").GetArrayLength());

            foreach (JsonProperty path in document.GetProperty("paths").EnumerateObject())
            {
                foreach (JsonProperty method in path.Value.EnumerateObject())
                {
                    Assert.IsTrue(method.Value.TryGetProperty("summary", out _), $"{path.Name} has no description");
                }
            }
        }

        private static async Task<string> ReadError(HttpResponseMessage reply)
        {
            string text = await reply.Content.ReadAsStringAsync();
            Console.WriteLine(text);
            return JsonDocument.Parse(text).RootElement.GetProperty("error").GetString()!;
        }
    }
}
