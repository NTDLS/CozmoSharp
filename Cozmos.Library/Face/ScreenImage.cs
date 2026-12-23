namespace Cozmos.Library.Face
{
    /// <summary>A picture for Cozmo's face: 128 x 32 pixels, each on or off.</summary>
    public class ScreenImage
    {
        public const int Width = 128;
        public const int Height = 32;

        private readonly bool[,] _pixels = new bool[Width, Height];

        public bool GetPixel(int x, int y)
        {
            return _pixels[x, y];
        }

        /// <summary>Pixels outside the screen are ignored.</summary>
        public void SetPixel(int x, int y, bool isOn)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height)
            {
                _pixels[x, y] = isOn;
            }
        }
    }
}
