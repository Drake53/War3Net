namespace War3Net.Drawing.Jpeg.Tests
{
    [TestClass]
    public class JpegEncoderInteropTests
    {
        [TestMethod]
        public void TestEncodedStreamStructure()
        {
            var image = TestImage.FromBlp("VillageFallStonePath.blp");
            var jpeg = new JpegEncoder().Encode(image.Pixels, image.Width, image.Height, 4);

            Assert.AreEqual(0xFF, jpeg[0]);
            Assert.AreEqual(0xD8, jpeg[1]);
            Assert.AreEqual(0xFF, jpeg[^2]);
            Assert.AreEqual(0xD9, jpeg[^1]);

            var sofCount = 0;
            var dqtTableIds = new List<int>();
            var dhtTableSpecs = new List<int>();
            var sawScan = false;

            var position = 2;
            while (!sawScan)
            {
                Assert.AreEqual(0xFF, jpeg[position], $"Expected a marker at offset {position}.");
                var marker = jpeg[position + 1];
                var length = BinaryPrimitives.ReadUInt16BigEndian(jpeg.AsSpan(position + 2));
                var payload = jpeg.AsSpan(position + 4, length - 2);

                switch (marker)
                {
                    case 0xC0:
                        sofCount++;
                        Assert.AreEqual(8, payload[0], "SOF precision");
                        Assert.AreEqual(image.Height, BinaryPrimitives.ReadUInt16BigEndian(payload[1..]), "SOF height");
                        Assert.AreEqual(image.Width, BinaryPrimitives.ReadUInt16BigEndian(payload[3..]), "SOF width");
                        Assert.AreEqual(4, payload[5], "SOF component count");
                        for (var i = 0; i < 4; i++)
                        {
                            Assert.AreEqual(i + 1, payload[6 + (3 * i)], "component id");
                            Assert.AreEqual(0x11, payload[7 + (3 * i)], "sampling factors must be 1x1");
                            Assert.AreEqual(0, payload[8 + (3 * i)], "quantization table id");
                        }

                        break;

                    case 0xDB:
                        for (var offset = 0; offset < payload.Length; offset += 65)
                        {
                            Assert.AreEqual(0, payload[offset] >> 4, "DQT precision must be 8-bit");
                            dqtTableIds.Add(payload[offset] & 0x0F);
                        }

                        break;

                    case 0xC4:
                        var index = 0;
                        while (index < payload.Length)
                        {
                            dhtTableSpecs.Add(payload[index]);
                            var count = 0;
                            for (var i = 0; i < 16; i++)
                            {
                                count += payload[index + 1 + i];
                            }

                            index += 17 + count;
                        }

                        break;

                    case 0xDA:
                        Assert.AreEqual(4, payload[0], "SOS component count");
                        for (var i = 0; i < 4; i++)
                        {
                            Assert.AreEqual(i + 1, payload[1 + (2 * i)], "scan component id");
                            Assert.AreEqual(0x00, payload[2 + (2 * i)], "huffman table ids");
                        }

                        Assert.AreEqual(0, payload[9], "spectral start");
                        Assert.AreEqual(63, payload[10], "spectral end");
                        Assert.AreEqual(0, payload[11], "successive approximation");
                        sawScan = true;
                        break;

                    default:
                        Assert.Fail($"Unexpected marker 0xFF{marker:X2} in encoder output.");
                        break;
                }

                position += 2 + length;
            }

            Assert.AreEqual(1, sofCount);
            CollectionAssert.AreEquivalent(new[] { 0 }, dqtTableIds);
            CollectionAssert.AreEquivalent(new[] { 0x00, 0x10 }, dhtTableSpecs);

            for (var i = position; i < jpeg.Length - 2; i++)
            {
                if (jpeg[i] == 0xFF)
                {
                    var next = jpeg[i + 1];
                    Assert.IsTrue(next == 0x00 || (next >= 0xD0 && next <= 0xD7), $"Unstuffed 0xFF{next:X2} at offset {i} in entropy data.");
                    i++;
                }
            }
        }
    }
}