using Cozmos.Cockpit;

namespace Cozmos.Tests
{
    [TestClass]
    public class CockpitSettingsTests
    {
        private readonly string _folder = Path.Combine(Path.GetTempPath(), "CozmoTests", Guid.NewGuid().ToString());

        private string SettingsFile => Path.Combine(_folder, "Settings.json");

        [TestCleanup]
        public void DeleteFolder()
        {
            if (Directory.Exists(_folder))
            {
                Directory.Delete(_folder, true);
            }
        }

        [TestMethod]
        public void RemembersTheLocalModelsFolder()
        {
            Assert.AreEqual(@"C:\AIModels", CockpitSettings.Load(SettingsFile).LocalModelsFolder);
            new CockpitSettings { LocalModelsFolder = @"D:\Models" }.Save(SettingsFile);
            Assert.AreEqual(@"D:\Models", CockpitSettings.Load(SettingsFile).LocalModelsFolder);
        }

        [TestMethod]
        public void StartsWithADamagedFile()
        {
            new CockpitSettings().Save(SettingsFile);
            File.WriteAllText(SettingsFile, "{ damaged");
            Assert.AreEqual(@"C:\AIModels", CockpitSettings.Load(SettingsFile).LocalModelsFolder);
        }
    }
}
