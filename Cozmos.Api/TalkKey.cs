using Cozmos.Api.Events;
using Cozmos.Library;
using Cozmos.Library.Listening;
using System.Runtime.InteropServices;

namespace Cozmos.Api
{
    /// <summary>
    /// Hold the right Ctrl key to talk to Cozmo. It works in any window. Nothing is recorded
    /// while the key is up. The words become events, where the LLM finds them.
    /// </summary>
    public class TalkKey : BackgroundService
    {
        private const int RightCtrl = 0xA3;
        private const int CheckIntervalMs = 30;

        /// <summary>Anything shorter was a key press and not speech.</summary>
        private static readonly TimeSpan ShortestTalk = TimeSpan.FromSeconds(0.5);

        private readonly Listener _listener = new Listener();
        private readonly EventLog _events;
        private readonly ILogger<TalkKey> _logger;

        public TalkKey(EventLog events, ILogger<TalkKey> logger)
        {
            _events = events;
            _logger = logger;
        }

        public override void Dispose()
        {
            _listener.Dispose();
            base.Dispose();
        }

        protected override async Task ExecuteAsync(CancellationToken stopping)
        {
            _logger.LogInformation("Hold the right Ctrl key to talk to Cozmo.");
            while (!stopping.IsCancellationRequested)
            {
                await Task.Delay(CheckIntervalMs, stopping);
                if (IsKeyDown())
                {
                    await RecordWhileKeyIsDown(stopping);
                }
            }
        }

        private async Task RecordWhileKeyIsDown(CancellationToken stopping)
        {
            try
            {
                DateTime start = DateTime.UtcNow;
                _listener.Start();
                while (IsKeyDown())
                {
                    await Task.Delay(CheckIntervalMs, stopping);
                }

                bool isLongEnough = DateTime.UtcNow - start >= ShortestTalk;
                string words = isLongEnough ? await Task.Run(_listener.Stop, stopping) : "";
                if (words != "")
                {
                    _events.Add(EventKind.Heard, words);
                }
            }
            catch (CozmoException exception)
            {
                _logger.LogWarning("{Problem}", exception.Message);
                await Task.Delay(1000, stopping);
            }
        }

        private static bool IsKeyDown()
        {
            return (GetAsyncKeyState(RightCtrl) & 0x8000) != 0;
        }

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int key);
    }
}
