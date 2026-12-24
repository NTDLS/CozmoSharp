namespace Cozmos.Library.Listening
{
    /// <summary>The file that Whisper needs to understand English. It is about 150 MB.</summary>
    public static class SpeechModel
    {
        public const string FilePath = @"C:\AIModels\ggerganov\whisper.cpp\ggml-base.en.bin";

        private const string DownloadAddress =
            "https://huggingface.co/ggerganov/whisper.cpp/resolve/main/ggml-base.en.bin";

        public static bool IsDownloaded
        {
            get { return File.Exists(FilePath); }
        }

        public static void DownloadIfMissing()
        {
            ModelFile.DownloadIfMissing(FilePath, DownloadAddress, "speech model");
        }
    }
}
