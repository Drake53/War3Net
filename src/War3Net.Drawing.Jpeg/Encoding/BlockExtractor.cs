namespace War3Net.Drawing.Jpeg.Encoding
{
    internal static class BlockExtractor
    {
        public static void ExtractBlocks(
            ReadOnlySpan<byte> pixels,
            int width,
            int height,
            int componentCount,
            int x,
            int y,
            Span<float> blocks)
        {
            if (componentCount == 4 && x + 8 <= width && BitConverter.IsLittleEndian)
            {
                ExtractInterior4(pixels, width, height, x, y, blocks);
                return;
            }

            for (var row = 0; row < 8; row++)
            {
                var sourceY = Math.Min(y + row, height - 1);
                var sourceRow = pixels.Slice(sourceY * width * componentCount, width * componentCount);
                var blockIndex = row * 8;

                for (var column = 0; column < 8; column++)
                {
                    var sourceX = Math.Min(x + column, width - 1);
                    var pixelIndex = sourceX * componentCount;
                    for (var componentIndex = 0; componentIndex < componentCount; componentIndex++)
                    {
                        blocks[(componentIndex * 64) + blockIndex + column] = sourceRow[pixelIndex + componentIndex] - 128f;
                    }
                }
            }
        }

        private static void ExtractInterior4(
            ReadOnlySpan<byte> pixels,
            int width,
            int height,
            int x,
            int y,
            Span<float> blocks)
        {
            var block0 = blocks.Slice(0, 64);
            var block1 = blocks.Slice(64, 64);
            var block2 = blocks.Slice(128, 64);
            var block3 = blocks.Slice(192, 64);

            for (var row = 0; row < 8; row++)
            {
                var sourceY = Math.Min(y + row, height - 1);
                var sourceRow = MemoryMarshal.Cast<byte, uint>(pixels.Slice(((sourceY * width) + x) * 4, 32));
                var blockIndex = row * 8;

                for (var column = 0; column < 8; column++)
                {
                    var pixel = sourceRow[column];
                    block0[blockIndex + column] = (pixel & 0xFF) - 128f;
                    block1[blockIndex + column] = ((pixel >> 8) & 0xFF) - 128f;
                    block2[blockIndex + column] = ((pixel >> 16) & 0xFF) - 128f;
                    block3[blockIndex + column] = (pixel >> 24) - 128f;
                }
            }
        }
    }
}