using Cozmos.Library;

namespace Cozmos.Api
{
    /// <summary>
    /// Keeps trying until Cozmo answers for the first time. After that, the library reconnects by
    /// itself. Only one program can control him, so Disconnect makes room for the app.
    /// </summary>
    public class RobotConnector : BackgroundService
    {
        private static readonly TimeSpan RetryInterval = TimeSpan.FromSeconds(5);

        private readonly CozmoRobot _robot;
        private readonly ILogger<RobotConnector> _logger;
        private readonly object _lock = new object();
        private volatile bool _isWanted;
        private bool _hasConnected;
        private string? _lastProblem;

        public RobotConnector(CozmoRobot robot, ApiSettings settings, ILogger<RobotConnector> logger)
        {
            _robot = robot;
            _logger = logger;
            _isWanted = settings.ConnectAtStart;
        }

        /// <summary>Connects now. If that fails, it keeps trying in the background.</summary>
        public void Connect()
        {
            _isWanted = true;
            ConnectIfNeeded();
        }

        public void Disconnect()
        {
            _isWanted = false;
            lock (_lock)
            {
                _robot.Disconnect();
                _hasConnected = false;
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stopping)
        {
            while (!stopping.IsCancellationRequested)
            {
                try
                {
                    await Task.Run(ConnectIfNeeded, stopping);
                }
                catch (CozmoException exception)
                {
                    if (exception.Message != _lastProblem)
                    {
                        _logger.LogWarning("{Problem} Still trying.", exception.Message);
                        _lastProblem = exception.Message;
                    }
                }
                await Task.Delay(RetryInterval, stopping);
            }
        }

        private void ConnectIfNeeded()
        {
            lock (_lock)
            {
                if (_isWanted && !_hasConnected)
                {
                    _robot.Connect();
                    _hasConnected = true;
                    _lastProblem = null;
                }
            }
        }
    }
}
