namespace War3Net.Drawing.Jpeg.Tests.Helpers
{
    internal sealed record TestImage(byte[] Pixels, int Width, int Height)
    {
        public static TestImage FromBlp(string blpName)
        {
            var blp = File.ReadAllBytes(TestDataProvider.GetPath(Path.Combine("Blp", blpName)));
            return FromJpeg(BlpJpegExtractor.ExtractMipmapJpeg(blp, 0));
        }

        private static TestImage FromJpeg(byte[] jpeg)
        {
            var decoder = new JpegDecoder(jpeg);
            return new TestImage(decoder.Decode(), decoder.Width, decoder.Height);
        }
    }
}