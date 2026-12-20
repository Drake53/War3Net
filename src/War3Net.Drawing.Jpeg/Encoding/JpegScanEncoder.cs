namespace War3Net.Drawing.Jpeg.Encoding
{
    internal static class JpegScanEncoder
    {
        public static void EncodeScan(
            PooledBufferWriter output,
            ReadOnlySpan<byte> pixels,
            int width,
            int height,
            int componentCount,
            float[] reciprocalTable,
            HuffmanEncodingTable dcTable,
            HuffmanEncodingTable acTable,
            int restartInterval)
        {
            var mcuCountX = (width + 7) / 8;
            var mcuCountY = (height + 7) / 8;

            var writer = new JpegBitWriter(output);

            var predictors = new int[componentCount];
            var blocks = new float[componentCount * 64];
            var quantized = new short[64];

            var restartCountdown = restartInterval;
            var restartIndex = 0;

            for (var mcuY = 0; mcuY < mcuCountY; mcuY++)
            {
                for (var mcuX = 0; mcuX < mcuCountX; mcuX++)
                {
                    BlockExtractor.ExtractBlocks(pixels, width, height, componentCount, mcuX * 8, mcuY * 8, blocks);

                    for (var componentIndex = 0; componentIndex < componentCount; componentIndex++)
                    {
                        var block = blocks.AsSpan(componentIndex * 64, 64);
                        FloatDct.ForwardTransform(block);
                        BlockOps.QuantizeFromFloat(block, reciprocalTable, quantized);
                        EncodeBlock(ref writer, quantized, dcTable, acTable, ref predictors[componentIndex]);
                    }

                    if (restartInterval > 0 && --restartCountdown == 0 && !(mcuX == mcuCountX - 1 && mcuY == mcuCountY - 1))
                    {
                        writer.Flush();
                        JpegHeaderWriter.WriteRestartMarker(output, restartIndex);
                        restartIndex = (restartIndex + 1) & 7;
                        Array.Clear(predictors, 0, predictors.Length);
                        restartCountdown = restartInterval;
                    }
                }
            }

            writer.Flush();
        }

        private static void EncodeBlock(
            ref JpegBitWriter writer,
            short[] coefficients,
            HuffmanEncodingTable dcTable,
            HuffmanEncodingTable acTable,
            ref int predictor)
        {
            int dc = coefficients[0];
            var difference = dc - predictor;
            predictor = dc;

            var dcSize = 32 - BitOperations.LeadingZeroCount((uint)Math.Abs(difference));
            writer.WriteBits(dcTable.Codes[dcSize], dcTable.Sizes[dcSize]);
            if (dcSize > 0)
            {
                writer.WriteBits((uint)(difference < 0 ? difference - 1 : difference), dcSize);
            }

            var toNatural = ZigZag.ToNatural;
            var run = 0;
            for (var coefficientIndex = 1; coefficientIndex < 64; coefficientIndex++)
            {
                int value = coefficients[toNatural[coefficientIndex]];
                if (value == 0)
                {
                    run++;
                    continue;
                }

                while (run > 15)
                {
                    writer.WriteBits(acTable.Codes[AcSymbol.ZeroRun], acTable.Sizes[AcSymbol.ZeroRun]);
                    run -= 16;
                }

                var acSize = 32 - BitOperations.LeadingZeroCount((uint)Math.Abs(value));
                var symbol = (run << 4) | acSize;
                writer.WriteBits(acTable.Codes[symbol], acTable.Sizes[symbol]);
                writer.WriteBits((uint)(value < 0 ? value - 1 : value), acSize);
                run = 0;
            }

            if (run > 0)
            {
                writer.WriteBits(acTable.Codes[AcSymbol.EndOfBlock], acTable.Sizes[AcSymbol.EndOfBlock]);
            }
        }
    }
}