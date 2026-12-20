namespace War3Net.Drawing.Jpeg.Tests.Helpers
{
    internal static class BlpJpegExtractor
    {
        public static int GetMipmapCount(byte[] blp)
        {
            var count = 0;
            for (var i = 0; i < 16; i++)
            {
                if (BinaryPrimitives.ReadUInt32LittleEndian(blp.AsSpan(28 + (4 * i))) != 0)
                {
                    count++;
                }
            }

            return count;
        }

        public static byte[] ExtractMipmapJpeg(byte[] blp, int mipmapLevel)
        {
            var offset = BinaryPrimitives.ReadUInt32LittleEndian(blp.AsSpan(28 + (4 * mipmapLevel)));
            var size = BinaryPrimitives.ReadUInt32LittleEndian(blp.AsSpan(92 + (4 * mipmapLevel)));
            var headerSize = BinaryPrimitives.ReadUInt32LittleEndian(blp.AsSpan(156));

            var jpeg = new byte[headerSize + size];
            blp.AsSpan(160, (int)headerSize).CopyTo(jpeg);
            blp.AsSpan((int)offset, (int)size).CopyTo(jpeg.AsSpan((int)headerSize));
            return jpeg;
        }
    }
}