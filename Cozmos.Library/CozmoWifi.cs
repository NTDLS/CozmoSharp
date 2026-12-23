using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace Cozmos.Library
{
    /// <summary>
    /// Remembers which Wi-Fi adapter and network reach Cozmo, so that we can rejoin after a drop.
    /// It only ever touches that adapter, and only while the adapter is not on any network.
    /// </summary>
    public class CozmoWifi
    {
        /// <summary>Cozmo gives the PC an address that starts like this.</summary>
        public const string AddressStart = "172.31.1.";

        /// <summary>Joining takes a few seconds, and asking again too soon would start it over.</summary>
        private static readonly TimeSpan TimeToJoin = TimeSpan.FromSeconds(10);

        private readonly string _adapterName;
        private readonly string _networkName;
        private readonly Stopwatch _sinceLastTry = new Stopwatch();

        private CozmoWifi(string adapterName, string networkName)
        {
            _adapterName = adapterName;
            _networkName = networkName;
        }

        /// <summary>Call this while connected to Cozmo. Returns null if his network is not found.</summary>
        public static CozmoWifi? FindCurrent()
        {
            NetworkInterface? adapter = NetworkInterface.GetAllNetworkInterfaces().FirstOrDefault(IsOnCozmosNetwork);
            if (adapter == null)
            {
                return null;
            }

            string? networkName = FindNetworkName(RunNetsh("wlan", "show", "interfaces"), adapter.Name);
            return networkName == null ? null : new CozmoWifi(adapter.Name, networkName);
        }

        /// <summary>Asks Windows to rejoin, if the adapter is not on a network. Does not wait for it.</summary>
        public void RejoinIfNeeded()
        {
            NetworkInterface? adapter = NetworkInterface.GetAllNetworkInterfaces()
                .FirstOrDefault(candidate => candidate.Name == _adapterName);
            if (adapter == null || adapter.OperationalStatus == OperationalStatus.Up)
            {
                return;
            }
            if (_sinceLastTry.IsRunning && _sinceLastTry.Elapsed < TimeToJoin)
            {
                return;
            }

            _sinceLastTry.Restart();
            RunNetsh("wlan", "connect", $"name={_networkName}", $"interface={_adapterName}");
        }

        /// <summary>
        /// Finds the saved network that an adapter is using. The text has a block of lines for
        /// each adapter, such as "Name : Wi-Fi 2" and further down "Profile : Cozmo_05ADD4".
        /// </summary>
        public static string? FindNetworkName(string netshText, string adapterName)
        {
            bool isRightAdapter = false;
            foreach (string line in netshText.Split('\n'))
            {
                string[] parts = line.Split(':', 2);
                if (parts.Length < 2)
                {
                    continue;
                }

                string label = parts[0].Trim();
                string value = parts[1].Trim();
                if (label == "Name")
                {
                    isRightAdapter = value == adapterName;
                }
                else if (label == "Profile" && isRightAdapter)
                {
                    return value;
                }
            }
            return null;
        }

        private static bool IsOnCozmosNetwork(NetworkInterface adapter)
        {
            return adapter.GetIPProperties().UnicastAddresses.Any(address =>
                address.Address.AddressFamily == AddressFamily.InterNetwork
                && address.Address.ToString().StartsWith(AddressStart));
        }

        /// <summary>Runs the Windows network command, and returns what it prints.</summary>
        private static string RunNetsh(params string[] arguments)
        {
            ProcessStartInfo startInfo = new ProcessStartInfo("netsh", arguments)
            {
                RedirectStandardOutput = true,
                CreateNoWindow = true
            };
            using Process process = Process.Start(startInfo)!;
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            return output;
        }
    }
}
