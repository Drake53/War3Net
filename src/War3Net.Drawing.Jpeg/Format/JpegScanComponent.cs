namespace War3Net.Drawing.Jpeg.Format
{
    internal readonly struct JpegScanComponent
    {
        public JpegScanComponent(
            int frameComponentIndex,
            int dcTableId,
            int acTableId)
        {
            FrameComponentIndex = frameComponentIndex;
            DcTableId = dcTableId;
            AcTableId = acTableId;
        }

        public int FrameComponentIndex { get; }

        public int DcTableId { get; }

        public int AcTableId { get; }
    }
}