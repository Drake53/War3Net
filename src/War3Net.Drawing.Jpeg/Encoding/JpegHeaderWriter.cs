namespace War3Net.Drawing.Jpeg.Encoding
{
    internal static class JpegHeaderWriter
    {
        private const byte FullSamplingFactors = 0x11;
        private const int HuffmanTableHeaderLength = 1 + JpegLimits.CodeLength;

        public static void WriteStartOfImage(PooledBufferWriter output)
        {
            var span = output.GetSpan(2);
            span[0] = 0xFF;
            span[1] = (byte)JpegMarker.StartOfImage;
            output.Advance(2);
        }

        public static void WriteEndOfImage(PooledBufferWriter output)
        {
            var span = output.GetSpan(2);
            span[0] = 0xFF;
            span[1] = (byte)JpegMarker.EndOfImage;
            output.Advance(2);
        }

        public static void WriteQuantizationTable(
            PooledBufferWriter output,
            ushort[] table)
        {
            const int Length = 2 + 65;
            var span = output.GetSpan(2 + Length);
            span[0] = 0xFF;
            span[1] = (byte)JpegMarker.DefineQuantizationTable;
            BinaryPrimitives.WriteUInt16BigEndian(span[2..], Length);
            span[4] = 0;

            var toNatural = ZigZag.ToNatural;
            for (var i = 0; i < 64; i++)
            {
                span[5 + i] = (byte)table[toNatural[i]];
            }

            output.Advance(2 + Length);
        }

        public static void WriteFrameHeader(
            PooledBufferWriter output,
            int width,
            int height,
            int componentCount)
        {
            var length = 8 + (3 * componentCount);
            var span = output.GetSpan(2 + length);
            span[0] = 0xFF;
            span[1] = (byte)JpegMarker.StartOfFrame0;
            BinaryPrimitives.WriteUInt16BigEndian(span[2..], (ushort)length);
            span[4] = 8;
            BinaryPrimitives.WriteUInt16BigEndian(span[5..], (ushort)height);
            BinaryPrimitives.WriteUInt16BigEndian(span[7..], (ushort)width);
            span[9] = (byte)componentCount;

            var offset = 10;
            for (var i = 0; i < componentCount; i++)
            {
                span[offset++] = (byte)(i + 1);
                span[offset++] = FullSamplingFactors;
                span[offset++] = 0;
            }

            output.Advance(offset);
        }

        public static void WriteHuffmanTables(
            PooledBufferWriter output,
            JpegHuffmanTableSpec dcSpec,
            JpegHuffmanTableSpec acSpec)
        {
            var length = 2 + HuffmanTableHeaderLength + dcSpec.Values.Length + HuffmanTableHeaderLength + acSpec.Values.Length;
            var span = output.GetSpan(2 + length);
            span[0] = 0xFF;
            span[1] = (byte)JpegMarker.DefineHuffmanTable;
            BinaryPrimitives.WriteUInt16BigEndian(span[2..], (ushort)length);

            var offset = WriteHuffmanTable(span, 4, 0x00, dcSpec);
            offset = WriteHuffmanTable(span, offset, 0x10, acSpec);

            output.Advance(offset);
        }

        public static void WriteRestartInterval(
            PooledBufferWriter output,
            int restartInterval)
        {
            var span = output.GetSpan(6);
            span[0] = 0xFF;
            span[1] = (byte)JpegMarker.DefineRestartInterval;
            BinaryPrimitives.WriteUInt16BigEndian(span[2..], 4);
            BinaryPrimitives.WriteUInt16BigEndian(span[4..], (ushort)restartInterval);
            output.Advance(6);
        }

        public static void WriteScanHeader(
            PooledBufferWriter output,
            int componentCount)
        {
            var length = 6 + (2 * componentCount);
            var span = output.GetSpan(2 + length);
            span[0] = 0xFF;
            span[1] = (byte)JpegMarker.StartOfScan;
            BinaryPrimitives.WriteUInt16BigEndian(span[2..], (ushort)length);
            span[4] = (byte)componentCount;

            var offset = 5;
            for (var i = 0; i < componentCount; i++)
            {
                span[offset++] = (byte)(i + 1);
                span[offset++] = 0x00;
            }

            span[offset++] = 0;
            span[offset++] = 63;
            span[offset++] = 0;

            output.Advance(offset);
        }

        public static void WriteRestartMarker(
            PooledBufferWriter output,
            int restartIndex)
        {
            var span = output.GetSpan(2);
            span[0] = 0xFF;
            span[1] = (byte)((byte)JpegMarker.Restart0 + restartIndex);
            output.Advance(2);
        }

        private static int WriteHuffmanTable(
            Span<byte> span,
            int offset,
            byte tableClassAndId,
            JpegHuffmanTableSpec spec)
        {
            span[offset++] = tableClassAndId;
            spec.CodeLengthCounts.CopyTo(span[offset..]);
            offset += JpegLimits.CodeLength;
            spec.Values.CopyTo(span[offset..]);
            return offset + spec.Values.Length;
        }
    }
}