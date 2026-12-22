namespace War3Net.Drawing.Blp.Tests
{
    [TestClass]
    public class BlpFileRegressionTests
    {
        [TestMethod]
        [DataRow(7, 4, 1, new byte[] { 26, 27, 28, 88, 27, 29, 33, 85, 27, 29, 33, 85, 26, 27, 28, 88 })]
        [DataRow(8, 2, 1, new byte[] { 26, 27, 28, 87, 27, 29, 33, 87 })]
        [DataRow(9, 1, 1, new byte[] { 26, 27, 28, 87 })]
        public void TestGetNonSquareMipMapPixels(
            int mipMapLevel,
            int expectedWidth,
            int expectedHeight,
            byte[] expectedPixels)
        {
            using var fileStream = File.OpenRead(TestDataProvider.GetPath("Blp/512x64_palette.blp"));
            using var blpFile = new BlpFile(fileStream);
            var actualPixels = blpFile.GetPixels(mipMapLevel, out var actualWidth, out var actualHeight);

            Assert.AreEqual(expectedWidth, actualWidth);
            Assert.AreEqual(expectedHeight, actualHeight);
            CollectionAssert.AreEqual(expectedPixels, actualPixels);
        }

        [TestMethod]
        public void TestGetRawBgraPixels()
        {
            using var fileStream = File.OpenRead(TestDataProvider.GetPath("Blp/512x256_BGRA.blp"));
            using var blpFile = new BlpFile(fileStream);
            var actualPixels = blpFile.GetPixels(0, out var actualWidth, out var actualHeight);

            Assert.AreEqual(512, actualWidth);
            Assert.AreEqual(256, actualHeight);
            Assert.AreEqual("1F1E6AD2DF7A0DDF144A9C47FFD37D4E19115AEA8BD97245635167AE67638BDE", Convert.ToHexString(SHA256.HashData(actualPixels)));
        }
    }
}