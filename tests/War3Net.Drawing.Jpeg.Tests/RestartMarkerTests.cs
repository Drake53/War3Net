namespace War3Net.Drawing.Jpeg.Tests
{
    [TestClass]
    public class RestartMarkerTests
    {
        [TestMethod]
        [DataRow(1)]
        [DataRow(3)]
        [DataRow(16)]
        public void TestRestartEncodedFilesDecodeIdentically(int restartInterval)
        {
            var random = new Random(4242);
            var width = 128;
            var height = 96;
            var pixels = new byte[width * height * 4];
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = (byte)((i / 512) + random.Next(16));
            }

            var encoder = new JpegEncoder(new JpegEncoderOptions { Quality = 85, RestartInterval = restartInterval });
            var jpeg = encoder.Encode(pixels, width, height, 4);

            var restartMarkers = new List<int>();
            for (var i = 0; i < jpeg.Length - 1; i++)
            {
                if (jpeg[i] == 0xFF && jpeg[i + 1] >= 0xD0 && jpeg[i + 1] <= 0xD7)
                {
                    restartMarkers.Add(jpeg[i + 1] - 0xD0);
                }
            }

            var mcuCount = (width / 8) * (height / 8);
            var expectedRestartCount = (mcuCount - 1) / restartInterval;
            Assert.AreEqual(expectedRestartCount, restartMarkers.Count, "restart marker count");
            for (var i = 0; i < restartMarkers.Count; i++)
            {
                Assert.AreEqual(i & 7, restartMarkers[i], $"restart marker {i} must cycle RST0-RST7");
            }

            var decoder = new JpegDecoder(jpeg);
            var own = decoder.Decode();

            var plainJpeg = new JpegEncoder(new JpegEncoderOptions { Quality = 85 }).Encode(pixels, width, height, 4);
            var plainDecoder = new JpegDecoder(plainJpeg);
            var plain = plainDecoder.Decode();

            for (var i = 0; i < plain.Length; i++)
            {
                Assert.AreEqual(plain[i], own[i], "Restart markers must not change the decoded image.");
            }
        }
    }
}