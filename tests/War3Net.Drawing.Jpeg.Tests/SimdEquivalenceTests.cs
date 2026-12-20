namespace War3Net.Drawing.Jpeg.Tests
{
    [TestClass]
    public class SimdEquivalenceTests
    {
        [TestMethod]
        [DataRow(SimdWidth.Vector128)]
        [DataRow(SimdWidth.Vector256)]
        public void TestDecodeIsIdenticalToScalar(object width)
        {
            var jpegFiles = new List<byte[]>
            {
                File.ReadAllBytes(TestDataProvider.GetPath("Blp/VillageFallStonePath.jpg")),
            };

            var blp = File.ReadAllBytes(TestDataProvider.GetPath("Blp/colorJpg75Mip8Blp1.blp"));
            for (var mipmapLevel = 0; mipmapLevel < BlpJpegExtractor.GetMipmapCount(blp); mipmapLevel++)
            {
                jpegFiles.Add(BlpJpegExtractor.ExtractMipmapJpeg(blp, mipmapLevel));
            }

            try
            {
                for (var i = 0; i < jpegFiles.Count; i++)
                {
                    var decoder = new JpegDecoder(jpegFiles[i]);

                    SimdSupport.MaximumWidth = SimdWidth.Scalar;
                    var scalar = decoder.Decode();

                    EnableSimdWidth((SimdWidth)width);
                    var simd = decoder.Decode();

                    Assert.IsTrue(scalar.AsSpan().SequenceEqual(simd), $"{width} and scalar decode outputs differ for file {i}.");
                }
            }
            finally
            {
                SimdSupport.MaximumWidth = SimdWidth.Vector256;
            }
        }

        [TestMethod]
        [DataRow(SimdWidth.Vector128)]
        [DataRow(SimdWidth.Vector256)]
        public void TestEncodeIsIdenticalToScalar(object width)
        {
            var image = TestImage.FromBlp("VillageFallStonePath.blp");

            try
            {
                var encoder = new JpegEncoder();

                SimdSupport.MaximumWidth = SimdWidth.Scalar;
                var scalar = encoder.Encode(image.Pixels, image.Width, image.Height, 4);

                EnableSimdWidth((SimdWidth)width);
                var simd = encoder.Encode(image.Pixels, image.Width, image.Height, 4);

                Assert.IsTrue(scalar.AsSpan().SequenceEqual(simd), $"{width} and scalar encode outputs differ.");
            }
            finally
            {
                SimdSupport.MaximumWidth = SimdWidth.Vector256;
            }
        }

        private static void EnableSimdWidth(SimdWidth width)
        {
            SimdSupport.MaximumWidth = width;

            var isActive = width == SimdWidth.Vector256 ? SimdSupport.UseVector256 : SimdSupport.UseVector128;
            if (!isActive)
            {
                Assert.Inconclusive($"{width} is not supported on this hardware.");
            }
        }
    }
}