namespace War3Net.Drawing.Jpeg.Huffman
{
    internal readonly struct JpegHuffmanTableDefinition
    {
        private const int HeaderLength = 1 + JpegLimits.CodeLength;

        private JpegHuffmanTableDefinition(
            int tableClass,
            int tableId,
            JpegHuffmanTableSpec spec,
            int length)
        {
            TableClass = tableClass;
            TableId = tableId;
            Spec = spec;
            Length = length;
        }

        public int TableClass { get; }

        public int TableId { get; }

        public JpegHuffmanTableSpec Spec { get; }

        public int Length { get; }

        public static JpegHuffmanTableDefinition Parse(ReadOnlySpan<byte> payload)
        {
            if (payload.Length < HeaderLength)
            {
                throw new InvalidDataException("DHT segment is too short.");
            }

            var tableClass = payload[0] >> 4;
            var tableId = payload[0] & 0x0F;

            if (tableClass > 1)
            {
                throw new InvalidDataException($"Invalid huffman table class {tableClass}.");
            }

            if (tableId >= JpegLimits.TableCount)
            {
                throw new InvalidDataException($"Invalid huffman table id {tableId}.");
            }

            var codeLengthCounts = payload.Slice(1, JpegLimits.CodeLength).ToArray();
            var totalCodes = 0;
            for (var i = 0; i < codeLengthCounts.Length; i++)
            {
                totalCodes += codeLengthCounts[i];
            }

            if (totalCodes > JpegLimits.SymbolCount)
            {
                throw new InvalidDataException("DHT segment defines more than 256 huffman codes.");
            }

            if (payload.Length < HeaderLength + totalCodes)
            {
                throw new InvalidDataException("DHT segment is too short for its code counts.");
            }

            var values = payload.Slice(HeaderLength, totalCodes).ToArray();
            var spec = new JpegHuffmanTableSpec(codeLengthCounts, values);
            return new JpegHuffmanTableDefinition(tableClass, tableId, spec, HeaderLength + totalCodes);
        }
    }
}