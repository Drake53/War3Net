namespace War3Net.Drawing.Jpeg.Huffman
{
    internal sealed class HuffmanEncodingTable
    {
        private HuffmanEncodingTable(ushort[] codes, byte[] sizes)
        {
            Codes = codes;
            Sizes = sizes;
        }

        public ushort[] Codes { get; }

        public byte[] Sizes { get; }

        public static HuffmanEncodingTable Build(JpegHuffmanTableSpec spec)
        {
            var counts = spec.CodeLengthCounts;
            var values = spec.Values;

            var codes = new ushort[JpegLimits.SymbolCount];
            var sizes = new byte[JpegLimits.SymbolCount];

            var code = 0;
            var valueIndex = 0;
            for (var length = 1; length <= JpegLimits.CodeLength; length++)
            {
                for (var i = 0; i < counts[length - 1]; i++)
                {
                    var symbol = values[valueIndex++];
                    codes[symbol] = (ushort)code;
                    sizes[symbol] = (byte)length;
                    code++;
                }

                code <<= 1;
            }

            return new HuffmanEncodingTable(codes, sizes);
        }
    }
}