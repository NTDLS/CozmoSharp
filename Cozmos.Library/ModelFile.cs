namespace Cozmos.Library
{
    /// <summary>
    /// The files of AI models are too large to come with the program, so each is downloaded once and kept
    /// with the other AI models on this PC.
    /// </summary>
    public static class ModelFile
    {
        public const string DefaultFolder = @"C:\AIModels";

        /// <summary>Where all the models are. Inside, each has its own folder: author\model.</summary>
        public static string Folder { get; set; } = DefaultFolder;

        /// <summary>Downloads the file if it is not there yet. This can take a few minutes.</summary>
        /// <param name="path">Where it is kept.</param>
        /// <param name="address">Where it comes from.</param>
        /// <param name="name">For the error message, such as "speech model".</param>
        public static void DownloadIfMissing(string path, string address, string name)
        {
            if (File.Exists(path))
            {
                return;
            }

            // Use another name until it is complete, so that half a file is never used.
            string partialFile = path + ".download";
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                using HttpClient client = new HttpClient();
                using Stream source = client.GetStreamAsync(address).GetAwaiter().GetResult();
                using (FileStream target = File.Create(partialFile))
                {
                    source.CopyTo(target);
                }
                File.Move(partialFile, path);
            }
            catch (Exception exception) when (exception is HttpRequestException || exception is IOException || exception is UnauthorizedAccessException)
            {
                throw new CozmoException($"The {name} could not be downloaded: {exception.Message}");
            }
        }
    }
}
