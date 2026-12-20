namespace War3Net.Drawing.Jpeg.Decoding
{
    internal static class JpegScanDecoder
    {
        private const int MaximumBaselineAcMagnitudeCategory = 10;
        private const int MaximumDcMagnitudeCategory = 15;
        private const int LastCoefficientIndex = 63;

        public static void DecodeScan(
            ref JpegBitReader reader,
            JpegFrameInfo frame,
            JpegScanInfo scan,
            HuffmanDecodingTable?[] dcTables,
            HuffmanDecodingTable?[] acTables,
            float[]?[] dequantizationTables,
            int restartInterval,
            Span<byte> output)
        {
            var componentCount = frame.ComponentCount;
            var scanComponentCount = scan.ComponentCount;

            var states = new JpegScanComponentState[scanComponentCount];
            for (var scanComponentIndex = 0; scanComponentIndex < scanComponentCount; scanComponentIndex++)
            {
                var scanComponent = scan.Components[scanComponentIndex];
                var frameComponent = frame.Components[scanComponent.FrameComponentIndex];

                var dcTable = dcTables[scanComponent.DcTableId];
                var acTable = acTables[scanComponent.AcTableId];
                var dequantizationTable = dequantizationTables[frameComponent.QuantizationTableId];

                if (dcTable is null || acTable is null)
                {
                    throw new InvalidDataException($"The scan references huffman table {scanComponent.DcTableId}/{scanComponent.AcTableId}, which has not been defined.");
                }

                if (dequantizationTable is null)
                {
                    throw new InvalidDataException($"The scan references quantization table {frameComponent.QuantizationTableId}, which has not been defined.");
                }

                states[scanComponentIndex] = new JpegScanComponentState
                {
                    DcTable = dcTable,
                    AcTable = acTable,
                    DequantizationTable = dequantizationTable,
                    Predictor = 0,
                    FrameComponentIndex = scanComponent.FrameComponentIndex,
                };
            }

            int mcuBlockCountX;
            int mcuBlockCountY;
            if (scanComponentCount == 1)
            {
                mcuBlockCountX = 1;
                mcuBlockCountY = 1;
            }
            else
            {
                mcuBlockCountX = frame.HorizontalSamplingFactor;
                mcuBlockCountY = frame.VerticalSamplingFactor;
            }

            var blocksPerComponent = mcuBlockCountX * mcuBlockCountY;
            var mcuCountX = (frame.Width + (8 * mcuBlockCountX) - 1) / (8 * mcuBlockCountX);
            var mcuCountY = (frame.Height + (8 * mcuBlockCountY) - 1) / (8 * mcuBlockCountY);

            var interleaveAllComponents = ScanCoversAllComponentsInFrameOrder(states, componentCount);

            var coefficients = new short[64];
            var dequantized = new float[64];
            var mcuSamples = new byte[scanComponentCount * blocksPerComponent * 64];
            var componentStride = blocksPerComponent * 64;

            var restartCountdown = restartInterval;
            var restartIndex = 0;

            for (var mcuY = 0; mcuY < mcuCountY; mcuY++)
            {
                for (var mcuX = 0; mcuX < mcuCountX; mcuX++)
                {
                    for (var scanComponentIndex = 0; scanComponentIndex < scanComponentCount; scanComponentIndex++)
                    {
                        ref var state = ref states[scanComponentIndex];
                        for (var blockIndex = 0; blockIndex < blocksPerComponent; blockIndex++)
                        {
                            Array.Clear(coefficients, 0, 64);
                            var hasAc = DecodeBlock(ref reader, ref state, coefficients);

                            var sampleBlock = mcuSamples.AsSpan((scanComponentIndex * componentStride) + (blockIndex * 64), 64);
                            if (hasAc)
                            {
                                BlockOps.DequantizeToFloat(coefficients, state.DequantizationTable, dequantized);
                                FloatDct.InverseTransform(dequantized);
                                BlockOps.ConvertClampToBytes(dequantized, sampleBlock);
                            }
                            else
                            {
                                var dc = (coefficients[0] * state.DequantizationTable[0]) + 128f;
                                dc = dc < 0f ? 0f : (dc > 255f ? 255f : dc);
                                sampleBlock.Fill((byte)(int)(dc + 0.5f));
                            }
                        }
                    }

                    if (reader.IsTruncated)
                    {
                        throw new InvalidDataException("The scan data ends before the whole image has been decoded.");
                    }

                    for (var blockY = 0; blockY < mcuBlockCountY; blockY++)
                    {
                        for (var blockX = 0; blockX < mcuBlockCountX; blockX++)
                        {
                            var pixelX = ((mcuX * mcuBlockCountX) + blockX) * 8;
                            var pixelY = ((mcuY * mcuBlockCountY) + blockY) * 8;
                            if (pixelX >= frame.Width || pixelY >= frame.Height)
                            {
                                continue;
                            }

                            var writeWidth = Math.Min(8, frame.Width - pixelX);
                            var writeHeight = Math.Min(8, frame.Height - pixelY);
                            var blockOffset = ((blockY * mcuBlockCountX) + blockX) * 64;

                            if (interleaveAllComponents)
                            {
                                OutputInterleaver.WriteBlock(mcuSamples, componentStride, blockOffset, componentCount, output, frame.Width, pixelX, pixelY, writeWidth, writeHeight);
                            }
                            else
                            {
                                for (var scanComponentIndex = 0; scanComponentIndex < scanComponentCount; scanComponentIndex++)
                                {
                                    OutputInterleaver.WriteBlockStrided(
                                        mcuSamples.AsSpan((scanComponentIndex * componentStride) + blockOffset, 64),
                                        output,
                                        frame.Width,
                                        componentCount,
                                        states[scanComponentIndex].FrameComponentIndex,
                                        pixelX,
                                        pixelY,
                                        writeWidth,
                                        writeHeight);
                                }
                            }
                        }
                    }

                    if (restartInterval > 0 && --restartCountdown == 0 && !(mcuX == mcuCountX - 1 && mcuY == mcuCountY - 1))
                    {
                        if (!reader.TryConsumeRestartMarker(restartIndex))
                        {
                            throw new InvalidDataException($"The scan data does not contain the expected restart marker RST{restartIndex} at a restart interval boundary.");
                        }

                        restartIndex = (restartIndex + 1) & 7;

                        for (var scanComponentIndex = 0; scanComponentIndex < scanComponentCount; scanComponentIndex++)
                        {
                            states[scanComponentIndex].Predictor = 0;
                        }

                        restartCountdown = restartInterval;
                    }
                }
            }
        }

        private static bool ScanCoversAllComponentsInFrameOrder(
            JpegScanComponentState[] states,
            int frameComponentCount)
        {
            if (states.Length != frameComponentCount)
            {
                return false;
            }

            for (var scanComponentIndex = 0; scanComponentIndex < states.Length; scanComponentIndex++)
            {
                if (states[scanComponentIndex].FrameComponentIndex != scanComponentIndex)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool DecodeBlock(
            ref JpegBitReader reader,
            ref JpegScanComponentState state,
            short[] coefficients)
        {
            var bitBuffer = reader.BitBuffer;
            var bitCount = reader.BitCount;
            var acTable = state.AcTable;

            reader.Refill(ref bitBuffer, ref bitCount);

            var dcCategory = DecodeSymbol(state.DcTable, ref bitBuffer, ref bitCount);
            var difference = 0;
            if (dcCategory > 0)
            {
                if (dcCategory > MaximumDcMagnitudeCategory)
                {
                    throw new InvalidDataException($"The scan data contains an invalid DC magnitude category {dcCategory}.");
                }

                difference = Extend(ReadBits(ref bitBuffer, ref bitCount, dcCategory), dcCategory);
            }

            var dc = state.Predictor + difference;
            if (dc != (short)dc)
            {
                throw new InvalidDataException($"The scan data contains an out-of-range DC coefficient {dc}.");
            }

            state.Predictor = dc;
            coefficients[0] = (short)dc;

            var hasAc = false;
            var toNatural = ZigZag.ToNatural;
            var coefficientIndex = 1;
            while (coefficientIndex < 64)
            {
                reader.Refill(ref bitBuffer, ref bitCount);

                var runSize = DecodeSymbol(acTable, ref bitBuffer, ref bitCount);
                var size = runSize & 15;
                if (size != 0)
                {
                    coefficientIndex += runSize >> 4;
                    if (coefficientIndex > LastCoefficientIndex)
                    {
                        ThrowCoefficientRunExceedsBlock();
                    }

                    if (size > MaximumBaselineAcMagnitudeCategory)
                    {
                        reader.Refill(ref bitBuffer, ref bitCount);
                    }

                    var value = Extend(ReadBits(ref bitBuffer, ref bitCount, size), size);
                    coefficients[toNatural[coefficientIndex]] = (short)value;
                    hasAc = true;
                    if (++coefficientIndex >= 64)
                    {
                        break;
                    }
                }
                else if (runSize == AcSymbol.EndOfBlock)
                {
                    break;
                }
                else if (runSize == AcSymbol.ZeroRun)
                {
                    if ((coefficientIndex += 16) > LastCoefficientIndex)
                    {
                        ThrowCoefficientRunExceedsBlock();
                    }
                }
                else
                {
                    ThrowUndefinedAcSymbol(runSize);
                }

                runSize = DecodeSymbol(acTable, ref bitBuffer, ref bitCount);
                size = runSize & 15;
                if (size != 0)
                {
                    coefficientIndex += runSize >> 4;
                    if (coefficientIndex > LastCoefficientIndex)
                    {
                        ThrowCoefficientRunExceedsBlock();
                    }

                    if (size > MaximumBaselineAcMagnitudeCategory)
                    {
                        reader.Refill(ref bitBuffer, ref bitCount);
                    }

                    var value = Extend(ReadBits(ref bitBuffer, ref bitCount, size), size);
                    coefficients[toNatural[coefficientIndex]] = (short)value;
                    hasAc = true;
                    coefficientIndex++;
                }
                else if (runSize == AcSymbol.EndOfBlock)
                {
                    break;
                }
                else if (runSize == AcSymbol.ZeroRun)
                {
                    if ((coefficientIndex += 16) > LastCoefficientIndex)
                    {
                        ThrowCoefficientRunExceedsBlock();
                    }
                }
                else
                {
                    ThrowUndefinedAcSymbol(runSize);
                }
            }

            reader.Store(bitBuffer, bitCount);
            return hasAc;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int DecodeSymbol(
            HuffmanDecodingTable table,
            ref ulong bitBuffer,
            ref int bitCount)
        {
            var entry = table.Lookup(bitBuffer);
            Consume(ref bitBuffer, ref bitCount, entry >> 8);
            return entry & 0xFF;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int ReadBits(
            ref ulong bitBuffer,
            ref int bitCount,
            int bits)
        {
            var value = (int)(bitBuffer >> (64 - bits));
            Consume(ref bitBuffer, ref bitCount, bits);
            return value;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void Consume(
            ref ulong bitBuffer,
            ref int bitCount,
            int bits)
        {
            bitCount -= bits;
            bitBuffer <<= bits;
        }

        private static void ThrowUndefinedAcSymbol(int symbol)
        {
            throw new InvalidDataException($"The scan data contains an undefined AC symbol 0x{symbol:X2}.");
        }

        private static void ThrowCoefficientRunExceedsBlock()
        {
            throw new InvalidDataException("The scan data contains a zero run that exceeds the block size.");
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static int Extend(int value, int size)
        {
            return value + (((value >> (size - 1)) - 1) & ((-1 << size) + 1));
        }
    }
}