namespace Cozmos.Library.Vision
{
    /// <summary>
    /// Rebuilds normal JPEG files from Cozmo's camera data.
    ///
    /// To save time, he leaves out two things: the header, which is the same for every picture,
    /// and the 0 byte that JPEG needs after every 255 byte.
    /// </summary>
    public static class CameraJpeg
    {
        /// <summary>Where the height and then the width go in the header, as 2 bytes each.</summary>
        private const int SizePosition = 0x5E;

        private static readonly byte[] Header = Convert.FromHexString(
            "FFD8FFE000104A46494600010100000100010000FFDB004300100B0C0E0C0A100E0D0E1211101318" +
            "281A181616183123251D283A333D3C3933383740485C4E404457453738506D51575F626768673E4D" +
            "71797064785C656763FFC00011080000000003012100021100031100FFC400D20000010501010101" +
            "010100000000000000000102030405060708090A0B100002010303020403050504040000017D0102" +
            "0300041105122131410613516107227114328191A1082342B1C11552D1F02433627282090A161718" +
            "191A25262728292A3435363738393A434445464748494A535455565758595A636465666768696A73" +
            "7475767778797A838485868788898A92939495969798999AA2A3A4A5A6A7A8A9AAB2B3B4B5B6B7B8" +
            "B9BAC2C3C4C5C6C7C8C9CAD2D3D4D5D6D7D8D9DAE1E2E3E4E5E6E7E8E9EAF1F2F3F4F5F6F7F8F9FA" +
            "FFDA000C03010002000300003F00");

        /// <param name="data">Camera data, without the first byte, which says if it is in color.</param>
        public static byte[] Build(ReadOnlySpan<byte> data, int width, int height)
        {
            byte[] header = (byte[])Header.Clone();
            header[SizePosition] = (byte)(height >> 8);
            header[SizePosition + 1] = (byte)height;
            header[SizePosition + 2] = (byte)(width >> 8);
            header[SizePosition + 3] = (byte)width;

            using MemoryStream jpeg = new MemoryStream();
            jpeg.Write(header);
            foreach (byte value in data.TrimEnd((byte)0xFF))  // he pads the end with 255s
            {
                jpeg.WriteByte(value);
                if (value == 0xFF)
                {
                    jpeg.WriteByte(0);
                }
            }
            jpeg.WriteByte(0xFF);  // these two bytes mark the end of a JPEG
            jpeg.WriteByte(0xD9);
            return jpeg.ToArray();
        }
    }
}
