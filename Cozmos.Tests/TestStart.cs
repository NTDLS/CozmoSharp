using System.Drawing;
using System.Drawing.Imaging;

namespace Cozmos.Tests
{
    [TestClass]
    public class TestStart
    {
        /// <summary>
        /// Windows can fail to save a picture if several threads do so for the first time at the same
        /// moment. The tests run at the same time, so this saves one before they start.
        /// </summary>
        [AssemblyInitialize]
        public static void SaveOnePicture(TestContext context)
        {
            using Bitmap picture = new Bitmap(1, 1);
            picture.Save(new MemoryStream(), ImageFormat.Jpeg);
        }
    }
}
