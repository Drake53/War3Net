namespace War3Net.Drawing.Jpeg.Tests
{
    [TestClass]
    public class JpegEncoderRoundtripTests
    {
        public static IEnumerable<object[]> GetRoundtripCases()
        {
            var color = TestImage.FromBlp("colorJpg75Mip8Blp1.blp");
            yield return new object[] { "colorJpg75Mip8Blp1.blp bgra q85", color.Pixels, color.Width, color.Height, 4, 85, 1, 55.0 };
            yield return new object[] { "colorJpg75Mip8Blp1.blp bgr q85", DropComponent(color.Pixels, 4, 3), color.Width, color.Height, 3, 85, 1, 55.0 };

            var map = TestImage.FromBlp("map101.blp");
            yield return new object[] { "map101.blp bgra q85", map.Pixels, map.Width, map.Height, 4, 85, 6, 62.0 };
            yield return new object[] { "map101.blp bgr q85", DropComponent(map.Pixels, 4, 3), map.Width, map.Height, 3, 85, 6, 60.8 };

            var village = TestImage.FromBlp("VillageFallStonePath.blp");
            yield return new object[] { "VillageFallStonePath.blp bgra q85", village.Pixels, village.Width, village.Height, 4, 85, 29, 36.5 };
            yield return new object[] { "VillageFallStonePath.blp bgr q85", DropComponent(village.Pixels, 4, 3), village.Width, village.Height, 3, 85, 29, 35.3 };
            yield return new object[] { "VillageFallStonePath.blp bgra q50", village.Pixels, village.Width, village.Height, 4, 50, 108, 30.5 };
            yield return new object[] { "VillageFallStonePath.blp bgra q95", village.Pixels, village.Width, village.Height, 4, 95, 13, 45.1 };
            yield return new object[] { "VillageFallStonePath.blp gray q85", DropComponent(village.Pixels, 4, 1), village.Width, village.Height, 1, 85, 28, 35.6 };

            yield return new object[] { "cropped 67x45 bgra q85", Crop(village.Pixels, village.Width, 67, 45), 67, 45, 4, 85, 24, 34.7 };

            yield return new object[] { "tiny 1x1 bgra q85", new byte[] { 12, 34, 56, 78 }, 1, 1, 4, 85, 1, 48.0 };
            yield return new object[] { "tiny 2x2 bgra q85", Crop(village.Pixels, village.Width, 2, 2), 2, 2, 4, 85, 2, 50.0 };
        }

        [TestMethod]
        [DynamicData(nameof(GetRoundtripCases))]
        public void TestEncodeDecodeRoundtrip(
            string name,
            byte[] pixels,
            int width,
            int height,
            int componentCount,
            int quality,
            int maxDiffBound,
            double psnrBound)
        {
            var encoder = new JpegEncoder(new JpegEncoderOptions { Quality = quality });
            var jpeg = encoder.Encode(pixels, width, height, componentCount);

            var decoder = new JpegDecoder(jpeg);

            Assert.AreEqual(width, decoder.Width, $"{name}: width");
            Assert.AreEqual(height, decoder.Height, $"{name}: height");
            Assert.AreEqual(componentCount, decoder.ComponentCount, $"{name}: component count");

            var decoded = decoder.Decode();

            var maxDiff = 0;
            var sumSquaredError = 0.0;
            for (var i = 0; i < pixels.Length; i++)
            {
                var diff = decoded[i] - pixels[i];
                maxDiff = Math.Max(maxDiff, Math.Abs(diff));
                sumSquaredError += (double)diff * diff;
            }

            var meanSquaredError = sumSquaredError / pixels.Length;
            var psnr = meanSquaredError == 0 ? double.PositiveInfinity : 10 * Math.Log10(255.0 * 255.0 / meanSquaredError);

            Assert.IsTrue(maxDiff <= maxDiffBound, $"{name}: max roundtrip difference was {maxDiff}, expected at most {maxDiffBound}.");
            Assert.IsTrue(psnr >= psnrBound, $"{name}: PSNR was {psnr:F2} dB, expected at least {psnrBound} dB.");
        }

        [TestMethod]
        public void TestEncodeRejectsPixelLengthMatchingOverflowedSize()
        {
            const int Width = 65535;
            const int Height = 16385;
            const int ComponentCount = 4;
            var overflowedSize = unchecked(Width * Height * ComponentCount);

            var encoder = new JpegEncoder();
            var exception = Assert.ThrowsExactly<ArgumentException>(() => encoder.Encode(new byte[overflowedSize], Width, Height, ComponentCount));

            Assert.AreEqual("pixels", exception.ParamName);
        }

        private static byte[] DropComponent(
            byte[] pixels,
            int sourceComponentCount,
            int targetComponentCount)
        {
            var pixelCount = pixels.Length / sourceComponentCount;
            var result = new byte[pixelCount * targetComponentCount];
            for (var i = 0; i < pixelCount; i++)
            {
                for (var componentIndex = 0; componentIndex < targetComponentCount; componentIndex++)
                {
                    result[(i * targetComponentCount) + componentIndex] = pixels[(i * sourceComponentCount) + componentIndex];
                }
            }

            return result;
        }

        private static byte[] Crop(
            byte[] bgraPixels,
            int sourceWidth,
            int width,
            int height)
        {
            var result = new byte[width * height * 4];
            for (var y = 0; y < height; y++)
            {
                bgraPixels.AsSpan(y * sourceWidth * 4, width * 4).CopyTo(result.AsSpan(y * width * 4));
            }

            return result;
        }
    }
}