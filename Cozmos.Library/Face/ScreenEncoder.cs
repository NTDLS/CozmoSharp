namespace Cozmos.Library.Face
{
    /// <summary>
    /// Packs a picture into the compact form that Cozmo's screen expects.
    ///
    /// The picture is sent column by column, from left to right. Each byte is one instruction,
    /// and its top two bits say which kind:
    ///   00  skip some blank columns
    ///   01  repeat the previous column some number of times
    ///   10  a run of 1 to 16 pixels that are all on or all off
    ///   11  a run of 17 to 32 pixels that are all on or all off
    /// </summary>
    public class ScreenEncoder
    {
        /// <summary>
        /// In bytes. Cozmo's memory is small, and it has to hold the sound as well.
        /// </summary>
        private const int MaxEncodedSize = 600;

        private const int SkipColumns = 0x00;
        private const int RepeatColumn = 0x40;
        private const int ShortRun = 0x80;
        private const int LongRun = 0xC0;

        // The lowest two bits of a run say what to do with its pixels.
        private const int PixelsOff = 0;
        private const int PixelsOn = 1;
        private const int PixelsOnToEndOfColumn = 2;

        private readonly List<byte> _output = new List<byte>();
        private List<byte> _previousColumn = new List<byte>();
        private int _blankColumns;
        private int _repeatedColumns;

        public static byte[] Encode(ScreenImage image)
        {
            ScreenEncoder encoder = new ScreenEncoder();
            for (int x = 0; x < ScreenImage.Width; x++)
            {
                encoder.AddColumn(image, x);
            }
            encoder.WriteBlankColumns();
            encoder.WriteRepeatedColumns();
            return encoder._output.ToArray();
        }

        /// <summary>False if the picture has too much fine detail to send to Cozmo.</summary>
        public static bool Fits(ScreenImage image)
        {
            return Encode(image).Length <= MaxEncodedSize;
        }

        private void AddColumn(ScreenImage image, int x)
        {
            List<byte> column = EncodeColumn(image, x);
            if (column.Count == 0)
            {
                WriteRepeatedColumns();
                _blankColumns++;
                return;
            }

            WriteBlankColumns();
            if (column.SequenceEqual(_previousColumn))
            {
                _repeatedColumns++;
            }
            else
            {
                WriteRepeatedColumns();
                _output.AddRange(column);
                _previousColumn = column;
            }
        }

        /// <summary>Returns the runs in a column, or an empty list if the column is blank.</summary>
        private static List<byte> EncodeColumn(ScreenImage image, int x)
        {
            List<byte> runs = new List<byte>();
            int y = 0;
            while (y < ScreenImage.Height)
            {
                int start = y;
                bool isOn = image.GetPixel(x, start);
                while (y < ScreenImage.Height && image.GetPixel(x, y) == isOn)
                {
                    y++;
                }

                bool isWholeColumn = y - start == ScreenImage.Height;
                if (isWholeColumn && !isOn)
                {
                    return new List<byte>();
                }
                runs.Add(EncodeRun(y - start, isOn, y == ScreenImage.Height));
            }
            return runs;
        }

        private static byte EncodeRun(int length, bool isOn, bool reachesEndOfColumn)
        {
            int pixels = PixelsOff;
            if (isOn)
            {
                pixels = reachesEndOfColumn ? PixelsOnToEndOfColumn : PixelsOn;
            }

            if (length <= 16)
            {
                return (byte)(ShortRun | ((length - 1) << 2) | pixels);
            }
            return (byte)(LongRun | ((length - 17) << 2) | pixels);
        }

        private void WriteBlankColumns()
        {
            if (_blankColumns > 0)
            {
                WriteCount(SkipColumns, _blankColumns);
                _blankColumns = 0;
                _previousColumn = new List<byte>();
            }
        }

        private void WriteRepeatedColumns()
        {
            if (_repeatedColumns > 0)
            {
                WriteCount(RepeatColumn, _repeatedColumns);
                _repeatedColumns = 0;
            }
        }

        /// <summary>One instruction can count to 64, so bigger counts take several.</summary>
        private void WriteCount(int instruction, int count)
        {
            RemoveLastRunIfOff();
            while (count > 0)
            {
                int part = Math.Min(count, 64);
                _output.Add((byte)(instruction | (part - 1)));
                count -= part;
            }
        }

        /// <summary>Moving to another column ends this one, so a last run of "off" is not needed.</summary>
        private void RemoveLastRunIfOff()
        {
            if (_output.Count > 0)
            {
                byte last = _output[^1];
                bool isRun = (last & ShortRun) != 0;
                if (isRun && (last & 0x03) == PixelsOff)
                {
                    _output.RemoveAt(_output.Count - 1);
                }
            }
        }
    }
}
