namespace Cozmos.Cockpit
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            string folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            Application.Run(new MainForm(Path.Combine(folder, "Cozmos.Cockpit", "Settings.json")));
        }
    }
}
