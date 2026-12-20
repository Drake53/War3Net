namespace War3Net.Drawing.Jpeg.Tests
{
    [TestClass]
    public class JpegDecoderTests
    {
        [TestMethod]
        public void TestDecodeIntoCallerProvidedBuffer()
        {
            var jpeg = File.ReadAllBytes(TestDataProvider.GetPath("Blp/VillageFallStonePath.jpg"));

            var decoder = new JpegDecoder(jpeg);

            var expected = decoder.Decode();
            var buffer = new byte[expected.Length + 100];
            buffer.AsSpan().Fill(0xAB);
            decoder.Decode(buffer);

            Assert.IsTrue(buffer.AsSpan(0, expected.Length).SequenceEqual(expected));
            for (var i = expected.Length; i < buffer.Length; i++)
            {
                Assert.AreEqual(0xAB, buffer[i], "Decode must not write past the image size.");
            }
        }

        [TestMethod]
        public void TestDecodeNeverWritesPastImageSizeWhenInputChanges()
        {
            var random = new Random(42);
            var smallPixels = new byte[8 * 8 * 4];
            var largePixels = new byte[16 * 16 * 4];
            random.NextBytes(smallPixels);
            random.NextBytes(largePixels);

            var encoder = new JpegEncoder();
            var smallJpeg = encoder.Encode(smallPixels, 8, 8, 4);
            var largeJpeg = encoder.Encode(largePixels, 16, 16, 4);

            var input = new byte[Math.Max(smallJpeg.Length, largeJpeg.Length)];
            smallJpeg.CopyTo(input, 0);

            var decoder = new JpegDecoder(input);

            largeJpeg.CopyTo(input, 0);

            var destination = new byte[largePixels.Length];
            destination.AsSpan().Fill(0xAB);

            decoder.Decode(destination);

            var largeDecoded = new JpegDecoder(largeJpeg).Decode();
            for (var y = 0; y < 8; y++)
            {
                var expectedRow = largeDecoded.AsSpan(y * 16 * 4, 8 * 4);
                var actualRow = destination.AsSpan(y * 8 * 4, 8 * 4);
                Assert.IsTrue(expectedRow.SequenceEqual(actualRow), $"Row {y} must hold the first block of the changed input.");
            }

            for (var i = smallPixels.Length; i < destination.Length; i++)
            {
                Assert.AreEqual(0xAB, destination[i], "Decode must not write past the image size.");
            }
        }

        [TestMethod]
        public void TestTrailingDataAfterEndOfImageIsIgnored()
        {
            var jpeg = File.ReadAllBytes(TestDataProvider.GetPath("Blp/VillageFallStonePath.jpg"));

            var expected = new JpegDecoder(jpeg).Decode();

            var withTrailingData = new byte[jpeg.Length + 128];
            jpeg.CopyTo(withTrailingData, 0);
            new Random(42).NextBytes(withTrailingData.AsSpan(jpeg.Length));

            var actual = new JpegDecoder(withTrailingData).Decode();

            Assert.IsTrue(expected.AsSpan().SequenceEqual(actual));
        }
    }
}