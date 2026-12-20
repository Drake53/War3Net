namespace War3Net.Drawing.Blp.Tests
{
    [TestClass]
    public class BlpEncoderRoundtripTest
    {
        [TestMethod]
        public void TestRoundtrip_VillageFallStonePath()
        {
            var inputBlpPath = TestDataProvider.GetPath("Blp/VillageFallStonePath.blp");

            byte[] bgra;
            int width;
            int height;
            using (var inputStream = File.OpenRead(inputBlpPath))
            {
                using var inputBlpFile = new BlpFile(inputStream);
                bgra = inputBlpFile.GetPixels(0, out width, out height, bgra: true);
            }

            Console.WriteLine($"Loaded BLP: {width}x{height} from {inputBlpPath}");

            var encoder = new BlpEncoder();
            using var blpStream = new MemoryStream();
            encoder.Encode(blpStream, width, height, bgra);
            blpStream.Position = 0;

            using var blpFile = new BlpFile(blpStream);

            Console.WriteLine($"BLP contains {blpFile.MipMapCount} mipmap levels");
            Console.WriteLine($"Base dimensions: {blpFile.Width}x{blpFile.Height}");

            for (var level = 0; level < blpFile.MipMapCount; level++)
            {
                var pixels = blpFile.GetPixels(level, out var mipWidth, out var mipHeight, bgra: true);

                var expectedWidth = Math.Max(1, width >> level);
                var expectedHeight = Math.Max(1, height >> level);
                Assert.AreEqual(expectedWidth, mipWidth, $"Mipmap {level} width mismatch");
                Assert.AreEqual(expectedHeight, mipHeight, $"Mipmap {level} height mismatch");

                if (level != 0)
                {
                    continue;
                }

                var differences = 0;
                var maxDiff = 0;
                long totalDiff = 0;

                for (var i = 0; i < bgra.Length; i++)
                {
                    var diff = Math.Abs(bgra[i] - pixels[i]);
                    if (diff > 0)
                    {
                        differences++;
                        totalDiff += diff;
                        maxDiff = Math.Max(maxDiff, diff);
                    }
                }

                var avgDiff = differences > 0 ? (double)totalDiff / differences : 0;
                Console.WriteLine($"  Comparison with original:");
                Console.WriteLine($"    Pixels different: {differences} / {bgra.Length} ({100.0 * differences / bgra.Length:F2}%)");
                Console.WriteLine($"    Max difference: {maxDiff}");
                Console.WriteLine($"    Avg difference: {avgDiff:F2}");

                Assert.IsLessThan(50, maxDiff, $"Max pixel difference too high: {maxDiff}");
            }
        }
    }
}