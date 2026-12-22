namespace War3Net.Drawing.Blp.Tests
{
    [TestClass]
    public class BlpImageTest
    {
        [TestMethod]
        [DynamicData(nameof(GetBlpImageData))]
        public void TestGetBlpPixels(
            string inputImagePath,
            int mipMapLevel,
            int expectedWidth,
            int expectedHeight,
            string expectedPixelHash)
        {
            using var fileStream = File.OpenRead(inputImagePath);
            using var blpFile = new BlpFile(fileStream);
            var actualPixels = blpFile.GetPixels(mipMapLevel, out var actualWidth, out var actualHeight);

            Assert.AreEqual(expectedWidth, actualWidth);
            Assert.AreEqual(expectedHeight, actualHeight);
            Assert.AreEqual(expectedPixelHash, Convert.ToHexString(SHA256.HashData(actualPixels)));
        }

        [TestMethod]
        [DynamicData(nameof(GetBlpImageData))]
        public void TestGetBlpPixelsAsRgba(
            string inputImagePath,
            int mipMapLevel,
            int expectedWidth,
            int expectedHeight,
            string expectedPixelHash)
        {
            using var fileStream = File.OpenRead(inputImagePath);
            using var blpFile = new BlpFile(fileStream);
            var actualPixels = blpFile.GetPixels(mipMapLevel, out var actualWidth, out var actualHeight, bgra: false);
            for (var i = 0; i < actualPixels.Length; i += 4)
            {
                (actualPixels[i], actualPixels[i + 2]) = (actualPixels[i + 2], actualPixels[i]);
            }

            Assert.AreEqual(expectedWidth, actualWidth);
            Assert.AreEqual(expectedHeight, actualHeight);
            Assert.AreEqual(expectedPixelHash, Convert.ToHexString(SHA256.HashData(actualPixels)));
        }

        private static IEnumerable<object[]> GetBlpImageData()
        {
            yield return new object[] { TestDataProvider.GetPath("Blp/colorJpg75Mip8Blp1.blp"), 0, 128, 128, "4B5A4A9DB32D37EFEE97AF2FE26BE62D9A819AAA3B39717C199214C6C0CB455A" };
            yield return new object[] { TestDataProvider.GetPath("Blp/colorPalettedMip8Blp1.blp"), 0, 128, 128, "4B5A4A9DB32D37EFEE97AF2FE26BE62D9A819AAA3B39717C199214C6C0CB455A" };

            yield return new object[] { TestDataProvider.GetPath("Blp/colorDxtMip8Blp2.blp"), 0, 128, 128, "4B5A4A9DB32D37EFEE97AF2FE26BE62D9A819AAA3B39717C199214C6C0CB455A" };
            yield return new object[] { TestDataProvider.GetPath("Blp/colorPalettedMip8Blp2.blp"), 0, 128, 128, "4B5A4A9DB32D37EFEE97AF2FE26BE62D9A819AAA3B39717C199214C6C0CB455A" };

            yield return new object[] { TestDataProvider.GetPath("Blp/map101.blp"), 0, 256, 256, "AE79440EB62C1ECD2E1FFB0E1983721EB662A4AD75306375A036841D19411AF9" };
        }
    }
}