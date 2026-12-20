namespace War3Net.Drawing.Jpeg.Huffman
{
    internal sealed class JpegHuffmanTableSpec
    {
        public JpegHuffmanTableSpec(byte[] codeLengthCounts, byte[] values)
        {
            CodeLengthCounts = codeLengthCounts;
            Values = values;
        }

        public byte[] CodeLengthCounts { get; }

        public byte[] Values { get; }
    }
}