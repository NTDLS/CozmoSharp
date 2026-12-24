using Cozmos.Agent.Storage;
using NTDLS.WinFormsHelpers;

namespace Cozmos.Chat
{
    internal static class Program
    {
        /// <summary>Start it with a folder to keep the chats there, instead of in the usual place.</summary>
        [STAThread]
        private static void Main(string[] args)
        {
            // This has to be first, because the next line can already create a window.
            ApplicationConfiguration.Initialize();
            Theming.InitializeApplication();

            string folder = args.Length > 0 ? args[0] : Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Cozmos.Chat");

            CozmoDatabase database = new CozmoDatabase(Path.Combine(folder, "Cozmo.db"));
            Application.Run(new ChatForm(database, Path.Combine(folder, "WebView2")));
        }
    }
}
