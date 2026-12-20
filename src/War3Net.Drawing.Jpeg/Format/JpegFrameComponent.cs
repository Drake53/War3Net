namespace War3Net.Drawing.Jpeg.Format
{
    internal readonly struct JpegFrameComponent
    {
        public JpegFrameComponent(
            byte id,
            int horizontalSamplingFactor,
            int verticalSamplingFactor,
            int quantizationTableId)
        {
            Id = id;
            HorizontalSamplingFactor = horizontalSamplingFactor;
            VerticalSamplingFactor = verticalSamplingFactor;
            QuantizationTableId = quantizationTableId;
        }

        public byte Id { get; }

        public int HorizontalSamplingFactor { get; }

        public int VerticalSamplingFactor { get; }

        public int QuantizationTableId { get; }
    }
}