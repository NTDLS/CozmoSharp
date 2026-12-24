using Cozmos.Library;
using System.Text.Json;

namespace Cozmos.Cockpit
{
    /// <summary>What Cockpit remembers for the next time. To add something, just give it a property here.</summary>
    public class CockpitSettings
    {
        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions { WriteIndented = true };

        /// <summary>Where the AI models are that run on this PC, such as the one that understands speech.</summary>
        public string LocalModelsFolder { get; set; } = ModelFile.DefaultFolder;

        /// <summary>Returns the usual settings if there is no file yet, or if it can't be read.</summary>
        public static CockpitSettings Load(string file)
        {
            try
            {
                return JsonSerializer.Deserialize<CockpitSettings>(File.ReadAllText(file)) ?? new CockpitSettings();
            }
            catch (Exception exception) when (exception is IOException || exception is JsonException)
            {
                return new CockpitSettings();
            }
        }

        public void Save(string file)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, JsonSerializer.Serialize(this, Options));
        }
    }
}
