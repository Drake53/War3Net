namespace War3Net.Drawing.Jpeg.Benchmarks
{
    internal static class BenchmarkHelpers
    {
        public static string GetTestDataPath(string relativePath)
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, ".git")))
            {
                directory = directory.Parent;
            }

            if (directory is null)
            {
                throw new DirectoryNotFoundException("Could not locate the repository root from " + AppContext.BaseDirectory);
            }

            return Path.Combine(directory.FullName, "tests", "War3Net.TestTools.UnitTesting", "TestData", relativePath);
        }

        public static byte[] ExtractMipmapJpeg(
            byte[] blp,
            int mipmapLevel)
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