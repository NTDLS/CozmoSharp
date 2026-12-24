using Cozmos.Api.Events;
using Cozmos.Api.Jobs;
using Cozmos.Api.Mcp;
using Cozmos.Library;
using ModelContextProtocol;
using ModelContextProtocol.AspNetCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Cozmos.Api
{
    public static class Program
    {
        private const string Description =
            "Controls a small Anki Cozmo robot on tracks.\n\n" +
            "- Distances are in millimeters and angles in degrees. Forward, left and up are positive.\n" +
            "- He has no distance sensor, so he cannot sense walls, furniture, people or pets. " +
            "Take a photo before driving somewhere new.\n" +
            "- To find something, scan first instead of turning and taking photos one at a time. Then make one turn " +
            "and one drive with the numbers in the picture. For his cubes, use find_cube and pick_up_cube.\n" +
            "- He senses an edge in front of him and stops, but he cannot sense one behind him. " +
            "Only drive backward over ground he has just covered.\n" +
            "- His head only tilts. To look to the side, turn all of him.\n" +
            "- His position is an estimate that drifts, and it starts again from 0 when he reconnects.\n" +
            "- He has no microphone. Words come from the PC, as events of the kind Heard.\n" +
            "- An action answers when it is done and says what really happened. With background set " +
            "to true it answers at once, and an event of the kind Finished follows.\n" +
            "- He can talk while he moves, but he can only do one move or reaction at a time.";

        public static void Main(string[] args)
        {
            Build(args).Run();
        }

        /// <param name="args">Settings such as --Cozmo:Port=5561.</param>
        /// <param name="addServices">Tests add their own MCP tool here.</param>
        public static WebApplication Build(string[] args, Action<IServiceCollection>? addServices = null)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                Args = args,
                ApplicationName = typeof(Program).Assembly.GetName().Name,
                ContentRootPath = AppContext.BaseDirectory  // finds appsettings.json wherever we are started from
            });

            ApiSettings settings = builder.Configuration.GetSection("Cozmo").Get<ApiSettings>() ?? new ApiSettings();

            // Only programs on this PC can reach the API.
            builder.WebHost.ConfigureKestrel(options => options.ListenLocalhost(settings.Port));

            builder.Services.AddSingleton(settings);
            builder.Services.AddSingleton<CozmoRobot>();
            builder.Services.AddSingleton<EventLog>();
            builder.Services.AddSingleton<JobRunner>();
            builder.Services.AddSingleton<CozmoActions>();
            builder.Services.AddSingleton<ToolText>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddSingleton<RobotConnector>();
            builder.Services.AddHostedService(services => services.GetRequiredService<RobotConnector>());
            builder.Services.AddHostedService<RobotWatcher>();
            if (settings.HoldToTalk)
            {
                builder.Services.AddHostedService<TalkKey>();
            }

            builder.Services
                .AddControllers(options => options.Filters.Add<CozmoExceptionFilter>())
                .AddJsonOptions(options => SetUpJson(options.JsonSerializerOptions))
                .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = BadRequestText.CreateReply);

            // The OpenAPI description has its own copy of the JSON options.
            builder.Services.ConfigureHttpJsonOptions(options => SetUpJson(options.SerializerOptions));
            builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, context, cancel) =>
            {
                document.Info.Title = "Cozmo";
                document.Info.Description = Description;
                return Task.CompletedTask;
            }));

            JsonSerializerOptions toolJson = new JsonSerializerOptions(McpJsonUtilities.DefaultOptions);
            toolJson.Converters.Insert(0, CreateNameConverter());
            builder.Services
                .AddMcpServer(options => options.ServerInstructions = Description)
                .WithHttpTransport(options =>
                {
                    // Older clients cancel with a second message, which only finds the first one if
                    // they have a session.
                    options.SessionMode = HttpServerSessionMode.StatefulForInitializeClients;
                })
                .WithRequestFilters(filters => filters.AddCallToolFilter(ToolCalls.Handle))
                .WithTools<CozmoTools>(toolJson);

            addServices?.Invoke(builder.Services);
            WebApplication app = builder.Build();
            app.MapMcp("/mcp");
            app.MapOpenApi();
            app.MapControllers();

            // Without this, he would finish his move before the program ends.
            app.Lifetime.ApplicationStopping.Register(app.Services.GetRequiredService<CozmoRobot>().Stop);
            return app;
        }

        /// <summary>Uses names such as Happy, instead of numbers.</summary>
        private static JsonStringEnumConverter CreateNameConverter()
        {
            return new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false);
        }

        private static void SetUpJson(JsonSerializerOptions options)
        {
            options.Converters.Add(CreateNameConverter());
            options.NumberHandling = JsonNumberHandling.Strict;

            // A misspelled field is an error, instead of being ignored without a word.
            options.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
        }
    }
}
