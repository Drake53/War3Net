using static War3Net.Drawing.Jpeg.Vector128Operations;

namespace War3Net.Drawing.Jpeg.Decoding
{
    internal static class OutputInterleaver
    {
        public static void WriteBlock(
            ReadOnlySpan<byte> mcuSamples,
            int componentStride,
            int blockOffset,
            int componentCount,
            Span<byte> output,
            int outputWidth,
            int pixelX,
            int pixelY,
            int writeWidth,
            int writeHeight)
        {
            switch (componentCount)
            {
                case 1:
                {
                    var samples = mcuSamples.Slice(blockOffset, 64);
                    for (var row = 0; row < writeHeight; row++)
                    {
                        samples.Slice(row * 8, writeWidth).CopyTo(output.Slice(((pixelY + row) * outputWidth) + pixelX, writeWidth));
                    }

                    break;
                }

                case 4 when BitConverter.IsLittleEndian:
                {
                    var samples0 = mcuSamples.Slice(blockOffset, 64);
                    var samples1 = mcuSamples.Slice(componentStride + blockOffset, 64);
                    var samples2 = mcuSamples.Slice((2 * componentStride) + blockOffset, 64);
                    var samples3 = mcuSamples.Slice((3 * componentStride) + blockOffset, 64);

                    if (writeWidth == 8 && SimdSupport.UseVector128)
                    {
                        WriteBlock4Vector128(samples0, samples1, samples2, samples3, output, outputWidth, pixelX, pixelY, writeHeight);
                        break;
                    }

                    for (var row = 0; row < writeHeight; row++)
                    {
                        var sourceRow = row * 8;
                        var destination = MemoryMarshal.Cast<byte, uint>(output.Slice((((pixelY + row) * outputWidth) + pixelX) * 4, writeWidth * 4));
                        for (var column = 0; column < writeWidth; column++)
                        {
                            destination[column] = samples0[sourceRow + column]
                                         | ((uint)samples1[sourceRow + column] << 8)
                                         | ((uint)samples2[sourceRow + column] << 16)
                                         | ((uint)samples3[sourceRow + column] << 24);
                        }
                    }

                    break;
                }

                default:
                {
                    for (var row = 0; row < writeHeight; row++)
                    {
                        var sourceRow = row * 8;
                        var destinationIndex = (((pixelY + row) * outputWidth) + pixelX) * componentCount;
                        for (var column = 0; column < writeWidth; column++)
                        {
                            for (var componentIndex = 0; componentIndex < componentCount; componentIndex++)
                            {
                                output[destinationIndex + componentIndex] = mcuSamples[(componentIndex * componentStride) + blockOffset + sourceRow + column];
                            }

                            destinationIndex += componentCount;
                        }
                    }

                    break;
                }
            }
        }

        public static void WriteBlockStrided(
            ReadOnlySpan<byte> samples,
            Span<byte> output,
            int outputWidth,
            int componentCount,
            int componentOffset,
            int pixelX,
            int pixelY,
            int writeWidth,
            int writeHeight)
        {
            for (var row = 0; row < writeHeight; row++)
            {
                var sourceRow = row * 8;
                var destinationIndex = ((((pixelY + row) * outputWidth) + pixelX) * componentCount) + componentOffset;
                for (var column = 0; column < writeWidth; column++)
                {
                    output[destinationIndex] = samples[sourceRow + column];
                    destinationIndex += componentCount;
                }
            }
        }

        private static void WriteBlock4Vector128(
            ReadOnlySpan<byte> samples0,
            ReadOnlySpan<byte> samples1,
            ReadOnlySpan<byte> samples2,
            ReadOnlySpan<byte> samples3,
            Span<byte> output,
            int outputWidth,
            int pixelX,
            int pixelY,
            int writeHeight)
        {
            ref var outputRef = ref MemoryMarshal.GetReference(output);

            for (var row = 0; row < writeHeight; row++)
            {
                var sourceRow = row * 8;

                var widened0 = Widen8(samples0.Slice(sourceRow, 8));
                var widened1 = Widen8(samples1.Slice(sourceRow, 8));
                var widened2 = Widen8(samples2.Slice(sourceRow, 8));
                var widened3 = Widen8(samples3.Slice(sourceRow, 8));

                var pair01 = Or(widened0, ShiftLeft(widened1, 8));
                var pair23 = Or(widened2, ShiftLeft(widened3, 8));

                var lower01 = WidenLower(pair01);
                var upper01 = WidenUpper(pair01);
                var lower23 = WidenLower(pair23);
                var upper23 = WidenUpper(pair23);

                var pixels0 = Or(lower01, ShiftLeft(lower23, 16));
                var pixels1 = Or(upper01, ShiftLeft(upper23, 16));

                var destinationOffset = (nuint)((((pixelY + row) * outputWidth) + pixelX) * 4);
                Store(pixels0.AsByte(), ref outputRef, destinationOffset);
                Store(pixels1.AsByte(), ref outputRef, destinationOffset + 16);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Vector128<ushort> Widen8(ReadOnlySpan<byte> row)
        {
            var value = BinaryPrimitives.ReadUInt64LittleEndian(row);
            return WidenLower(Vector128.CreateScalar(value).AsByte());
        }
    }
}