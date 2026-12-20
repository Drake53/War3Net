namespace War3Net.Drawing.Jpeg.Format
{
    internal readonly ref struct JpegSegment
    {
        public JpegSegment(
            int position,
            byte marker,
            ReadOnlySpan<byte> payload)
        {
            Position = position;
            Marker = marker;
            Payload = payload;
        }

        public int Position { get; }

        public byte Marker { get; }

        public ReadOnlySpan<byte> Payload { get; }
    }
}