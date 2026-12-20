namespace War3Net.Drawing.Jpeg.Tests
{
    [TestClass]
    public class JpegDecoderRejectionTests
    {
        [TestMethod]
        [DataRow("Blp/colorJpg75Mip8Blp1.jpg", DisplayName = "Chroma-subsampled baseline")]
        public void TestUnsupportedFilesAreRejectedByIdentify(string path)
        {
            var jpeg = File.ReadAllBytes(TestDataProvider.GetPath(path));

            _ = Assert.ThrowsExactly<NotSupportedException>(() => new JpegDecoder(jpeg));
        }
    }
}