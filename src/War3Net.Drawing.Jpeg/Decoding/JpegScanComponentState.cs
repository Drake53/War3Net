namespace War3Net.Drawing.Jpeg.Decoding
{
    internal struct JpegScanComponentState
    {
        public HuffmanDecodingTable DcTable;
        public HuffmanDecodingTable AcTable;
        public float[] DequantizationTable;
        public int Predictor;
        public int FrameComponentIndex;
    }
}