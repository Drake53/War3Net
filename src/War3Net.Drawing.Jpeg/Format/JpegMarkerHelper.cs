namespace War3Net.Drawing.Jpeg.Format
{
    internal static class JpegMarkerHelper
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsRestartMarker(byte marker)
        {
            return marker >= (byte)JpegMarker.Restart0 && marker <= (byte)JpegMarker.Restart7;
        }

        public static bool IsSupportedStartOfFrameMarker(byte marker)
        {
            return marker == (byte)JpegMarker.StartOfFrame0 || marker == (byte)JpegMarker.StartOfFrame1;
        }

        public static bool IsUnsupportedStartOfFrameMarker(byte marker)
        {
            return (marker >= (byte)JpegMarker.StartOfFrame2 && marker <= (byte)JpegMarker.StartOfFrame7 && marker != (byte)JpegMarker.DefineHuffmanTable)
                || (marker >= (byte)JpegMarker.StartOfFrame9 && marker <= (byte)JpegMarker.StartOfFrame15 && marker != (byte)JpegMarker.DefineArithmeticCodingConditioning);
        }

        public static string GetStartOfFrameDescription(byte marker)
        {
            return (JpegMarker)marker switch
            {
                JpegMarker.StartOfFrame2 => "progressive DCT",
                JpegMarker.StartOfFrame3 => "lossless",
                JpegMarker.StartOfFrame5 => "differential sequential DCT",
                JpegMarker.StartOfFrame6 => "differential progressive DCT",
                JpegMarker.StartOfFrame7 => "differential lossless",
                JpegMarker.StartOfFrame9 => "arithmetic-coded sequential DCT",
                JpegMarker.StartOfFrame10 => "arithmetic-coded progressive DCT",
                JpegMarker.StartOfFrame11 => "arithmetic-coded lossless",
                JpegMarker.StartOfFrame13 => "differential arithmetic-coded sequential DCT",
                JpegMarker.StartOfFrame14 => "differential arithmetic-coded progressive DCT",
                JpegMarker.StartOfFrame15 => "differential arithmetic-coded lossless",
                _ => throw new ArgumentOutOfRangeException(nameof(marker)),
            };
        }
    }
}