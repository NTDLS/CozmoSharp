namespace Cozmos.Library.Vision
{
    /// <summary>The file that VisitorFinder needs. The model is called D-FINE, and is about 40 MB.</summary>
    public static class VisitorModel
    {
        public static string FilePath
        {
            get { return Path.Combine(ModelFile.Folder, @"onnx-community\dfine_s_obj2coco-ONNX\onnx\model.onnx"); }
        }

        private const string DownloadAddress =
            "https://huggingface.co/onnx-community/dfine_s_obj2coco-ONNX/resolve/main/onnx/model.onnx";

        public static bool IsDownloaded
        {
            get { return File.Exists(FilePath); }
        }

        public static void DownloadIfMissing()
        {
            ModelFile.DownloadIfMissing(FilePath, DownloadAddress, "model that recognizes visitors");
        }
    }
}
