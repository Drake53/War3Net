namespace War3Net.Drawing.Jpeg.Tests
{
    [TestClass]
    public class JpegBitReaderTests
    {
        [TestMethod]
        public void TestReadBitsMatchesReferenceWithStuffingAtEveryOffset()
        {
            for (var stuffOffset = 0; stuffOffset < 24; stuffOffset++)
            {
                var data = new List<byte>();
                var random = new Random(1000 + stuffOffset);
                for (var i = 0; i < 48; i++)
                {
                    if (i == stuffOffset)
                    {
                        data.Add(0xFF);
                        data.Add(0x00);
                    }
                    else
                    {
                        data.Add((byte)random.Next(0, 0xFF));
                    }
                }

                var bytes = data.ToArray();
                var expectedBits = GetUnstuffedBits(bytes);

                var reader = new JpegBitReader(bytes, 0);
                var bitIndex = 0;
                var step = 1;
                while (bitIndex + step <= expectedBits.Count && step <= 16)
                {
                    reader.Refill();
                    var actual = reader.ReadBits(step);
                    var expected = 0;
                    for (var i = 0; i < step; i++)
                    {
                        expected = (expected << 1) | expectedBits[bitIndex + i];
                    }

                    Assert.AreEqual(expected, actual, $"stuffOffset={stuffOffset}, bitIndex={bitIndex}, step={step}");
                    bitIndex += step;
                    step = (step % 16) + 1;
                }
            }
        }

        [TestMethod]
        public void TestFillBytesBeforeMarkerAreSkipped()
        {
            var bytes = new byte[] { 0xAB, 0xCD, 0xFF, 0xFF, 0xFF, 0xD9 };

            var reader = new JpegBitReader(bytes, 0);
            reader.Refill();
            Assert.AreEqual(0xAB, reader.ReadBits(8));
            Assert.AreEqual(0xCD, reader.ReadBits(8));

            reader.Refill();
            Assert.AreEqual((byte)JpegMarker.EndOfImage, reader.PendingMarker);
        }

        private static List<int> GetUnstuffedBits(byte[] data)
        {
            var bits = new List<int>();
            for (var i = 0; i < data.Length; i++)
            {
                var value = data[i];
                if (value == 0xFF)
                {
                    if (i + 1 < data.Length && data[i + 1] == 0x00)
                    {
                        i++;
                    }
                    else
                    {
                        break;
                    }
                }

                for (var bit = 7; bit >= 0; bit--)
                {
                    bits.Add((value >> bit) & 1);
                }
            }

            return bits;
        }
    }
}