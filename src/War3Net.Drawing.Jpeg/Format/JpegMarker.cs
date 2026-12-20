namespace War3Net.Drawing.Jpeg.Format
{
    internal enum JpegMarker : byte
    {
        StartOfFrame0 = 0xC0,
        StartOfFrame1 = 0xC1,
        StartOfFrame2 = 0xC2,
        StartOfFrame3 = 0xC3,
        DefineHuffmanTable = 0xC4,
        StartOfFrame5 = 0xC5,
        StartOfFrame6 = 0xC6,
        StartOfFrame7 = 0xC7,
        JpegExtensions = 0xC8,
        StartOfFrame9 = 0xC9,
        StartOfFrame10 = 0xCA,
        StartOfFrame11 = 0xCB,
        DefineArithmeticCodingConditioning = 0xCC,
        StartOfFrame13 = 0xCD,
        StartOfFrame14 = 0xCE,
        StartOfFrame15 = 0xCF,
        Restart0 = 0xD0,
        Restart7 = 0xD7,
        StartOfImage = 0xD8,
        EndOfImage = 0xD9,
        StartOfScan = 0xDA,
        DefineQuantizationTable = 0xDB,
        DefineNumberOfLines = 0xDC,
        DefineRestartInterval = 0xDD,
        App0 = 0xE0,
        App15 = 0xEF,
        Comment = 0xFE,
        Temporary = 0x01,
    }
}