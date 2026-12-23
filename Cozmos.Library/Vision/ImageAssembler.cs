namespace Cozmos.Library.Vision
{
    /// <summary>
    /// Each picture arrives in several chunks. This puts them back together.
    /// Chunks are never resent, so if one is missing the whole picture is dropped.
    /// </summary>
    public class ImageAssembler
    {
        private readonly List<byte> _data = new List<byte>();
        private uint _imageId;
        private int _nextChunk;

        /// <summary>Returns the camera data when a picture is complete, and null until then.</summary>
        public byte[]? AddChunk(byte[] message)
        {
            using BinaryReader reader = new BinaryReader(new MemoryStream(message));
            reader.ReadUInt32();  // time
            uint imageId = reader.ReadUInt32();
            reader.ReadUInt32();  // debug information
            reader.ReadByte();    // encoding
            reader.ReadByte();    // resolution
            int chunkCount = reader.ReadByte();
            int chunk = reader.ReadByte();
            reader.ReadUInt16();  // status
            int length = reader.ReadUInt16();

            if (chunk == 0)
            {
                _data.Clear();
                _imageId = imageId;
                _nextChunk = 0;
            }
            if (imageId != _imageId || chunk != _nextChunk)
            {
                _nextChunk = -1;  // skip the rest of this picture
                return null;
            }

            _data.AddRange(reader.ReadBytes(length));
            _nextChunk++;
            return _nextChunk == chunkCount ? _data.ToArray() : null;
        }
    }
}
