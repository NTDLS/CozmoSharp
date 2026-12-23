namespace Cozmos.Library.Listening
{
    /// <summary>
    /// The file that Whisper needs to understand English. It is about 150 MB, so it is
    /// downloaded once and kept with the other AI models on this PC.
    /// </summary>
    public static class SpeechModel
    {
        public const string FilePath = @"C:\AIModels\ggerganov\whisper.cpp\ggml-base.en.bin";

        private const string DownloadAddress =
            "https://huggingface.co/ggerganov/whisper.cpp/resolve/main/ggml-base.en.bin";

        public static bool IsDownloaded
        {
            get { return File.Exists(FilePath); }
        }

        /// <summary>Downloads the file if it is not there yet. This can take a few minutes.</summary>
        public static void DownloadIfMissing()
        {
            if (IsDownloaded)
            {
                return;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);

            // Use another name until it is complete, so that half a file is never used.
            string partialFile = FilePath + ".download";
            try
            {
                using HttpClient client = new HttpClient();
                using Stream source = client.GetStreamAsync(DownloadAddress).GetAwaiter().GetResult();
                using (FileStream target = File.Create(partialFile))
                {
                    source.CopyTo(target);
                }
                File.Move(partialFile, FilePath);
            }
            catch (Exception exception) when (exception is HttpRequestException || exception is IOException)
            {
                throw new CozmoException("The speech model could not be downloaded: " + exception.Message);
            }
        }
    }
}
