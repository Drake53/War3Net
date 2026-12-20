namespace War3Net.Drawing.Jpeg.Tests
{
    [TestClass]
    public class MalformedInputTests
    {
        private readonly TestContext _testContext;

        public MalformedInputTests(TestContext testContext)
        {
            _testContext = testContext;
        }

        [TestMethod]
        [Timeout(60000, CooperativeCancellation = true)]
        public async Task TestTruncatedFilesNeverHangAsync()
        {
            var jpeg = File.ReadAllBytes(TestDataProvider.GetPath("Blp/VillageFallStonePath.jpg"));

            var lengths = new List<int>();
            for (var i = 0; i < Math.Min(jpeg.Length, 700); i += 7)
            {
                lengths.Add(i);
            }

            for (var i = 700; i < jpeg.Length; i += 997)
            {
                lengths.Add(i);
            }

            await Task.Run(() => DecodeTruncated(jpeg, lengths)).WaitAsync(_testContext.CancellationToken);
        }

        [TestMethod]
        [Timeout(60000, CooperativeCancellation = true)]
        public async Task TestBitFlippedFilesNeverHangAsync()
        {
            var jpeg = File.ReadAllBytes(TestDataProvider.GetPath("Blp/colorJpg75Mip8Blp1.blp"));
            var mipJpeg = BlpJpegExtractor.ExtractMipmapJpeg(jpeg, 0);

            await Task.Run(() => DecodeBitFlipped(mipJpeg)).WaitAsync(_testContext.CancellationToken);
        }

        [TestMethod]
        public void TestMissingSoi()
        {
            AssertIdentifyThrowsInvalidData(new byte[] { 0x12, 0x34, 0x56 });
            AssertIdentifyThrowsInvalidData(Array.Empty<byte>());
            AssertIdentifyThrowsInvalidData(new byte[] { 0xFF });
        }

        [TestMethod]
        public void TestScanBeforeFrameHeader()
        {
            AssertIdentifyThrowsInvalidData(new byte[] { 0xFF, 0xD8, 0xFF, 0xDA, 0x00, 0x08, 0x01, 0x01, 0x00, 0x00, 0x3F, 0x00 });
        }

        [TestMethod]
        public void TestInvalidSegmentLengths()
        {
            AssertIdentifyThrowsInvalidData(new byte[] { 0xFF, 0xD8, 0xFF, 0xDB, 0x00, 0x00 });
            AssertIdentifyThrowsInvalidData(new byte[] { 0xFF, 0xD8, 0xFF, 0xDB, 0x00, 0x01 });

            AssertIdentifyThrowsInvalidData(new byte[] { 0xFF, 0xD8, 0xFF, 0xDB, 0x0F, 0xFF, 0x00 });
        }

        [TestMethod]
        public void TestMissingScan()
        {
            var data = new List<byte> { 0xFF, 0xD8 };
            data.AddRange(BuildSof(8, 16, 16, 1));
            data.AddRange(new byte[] { 0xFF, 0xD9 });
            AssertDecodeThrowsInvalidData(data.ToArray());
        }

        [TestMethod]
        public void TestDimensionsTooLargeForTheScanDataAreRejectedByIdentify()
        {
            var data = new List<byte> { 0xFF, 0xD8 };
            data.AddRange(BuildSof(8, 4096, 4096, 4));
            data.AddRange(new byte[] { 0xFF, 0xDA, 0x00, 0x0E, 0x04, 0x01, 0x00, 0x02, 0x00, 0x03, 0x00, 0x04, 0x00, 0x00, 0x3F, 0x00 });
            data.AddRange(new byte[] { 0x00, 0x00, 0x00, 0x00, 0xFF, 0xD9 });

            _ = Assert.ThrowsExactly<InvalidDataException>(() => new JpegDecoder(data.ToArray()));
        }

        [TestMethod]
        public void TestTruncatedScanDataIsRejectedByDecode()
        {
            var jpeg = EncodeTestImage(restartInterval: 0);
            var truncated = jpeg.AsSpan(0, jpeg.Length - (jpeg.Length / 4)).ToArray();

            AssertDecodeThrowsInvalidData(truncated);
        }

        [TestMethod]
        public void TestMissingRestartMarkerIsRejectedByDecode()
        {
            var jpeg = EncodeTestImage(restartInterval: 4);
            var restartMarkerIndex = jpeg.AsSpan().IndexOf(new byte[] { 0xFF, (byte)JpegMarker.Restart0 });
            Assert.IsTrue(restartMarkerIndex >= 0, "The encoded data does not contain a restart marker.");
            jpeg[restartMarkerIndex + 1] = (byte)JpegMarker.Comment;

            AssertDecodeThrowsInvalidData(jpeg);
        }

        [TestMethod]
        public void TestZeroDimensionsAreRejected()
        {
            var zeroWidth = new List<byte> { 0xFF, 0xD8 };
            zeroWidth.AddRange(BuildSof(8, 0, 16, 1));
            AssertIdentifyThrowsInvalidData(zeroWidth.ToArray());

            var zeroHeight = new List<byte> { 0xFF, 0xD8 };
            zeroHeight.AddRange(BuildSof(8, 16, 0, 1));
            AssertIdentifyThrows<NotSupportedException>(zeroHeight.ToArray());
        }

        [TestMethod]
        public void TestInvalidComponentCounts()
        {
            var zeroComponents = new List<byte> { 0xFF, 0xD8 };
            zeroComponents.AddRange(BuildSof(8, 16, 16, 0));
            AssertIdentifyThrows<NotSupportedException>(zeroComponents.ToArray());

            var fiveComponents = new List<byte> { 0xFF, 0xD8 };
            fiveComponents.AddRange(BuildSof(8, 16, 16, 5));
            AssertIdentifyThrows<NotSupportedException>(fiveComponents.ToArray());
        }

        [TestMethod]
        public void TestInvalidHuffmanTables()
        {
            var overlongCounts = new List<byte> { 0xFF, 0xD8, 0xFF, 0xC4, 0x00, 0x15, 0x00 };
            overlongCounts.AddRange(new byte[] { 255, 255, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 });
            overlongCounts.AddRange(new byte[] { 1, 2 });
            overlongCounts.AddRange(BuildSof(8, 16, 16, 1));
            AssertIdentifyThrowsInvalidData(overlongCounts.ToArray());

            var overflow = new List<byte> { 0xFF, 0xD8, 0xFF, 0xC4, 0x00, 0x16, 0x00 };
            overflow.AddRange(new byte[] { 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 });
            overflow.AddRange(new byte[] { 1, 2, 3 });
            overflow.AddRange(BuildSof(8, 16, 16, 1));
            AssertIdentifyThrowsInvalidData(overflow.ToArray());
        }

        [TestMethod]
        public void TestScanComponentsListedOutOfFrameOrderAreDecodedByComponentId()
        {
            const int Width = 16;
            const int Height = 16;
            var storedChannelValues = new byte[] { 10, 80, 160, 240 };
            var pixels = new byte[Width * Height * 4];
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = storedChannelValues[i % 4];
            }

            var jpeg = new JpegEncoder(new JpegEncoderOptions { Quality = 100 }).Encode(pixels, Width, Height, 4);
            var startOfScanIndex = jpeg.AsSpan().IndexOf(new byte[] { 0xFF, (byte)JpegMarker.StartOfScan });
            Assert.IsTrue(startOfScanIndex >= 0, "The encoded data does not contain an SOS marker.");
            jpeg[startOfScanIndex + 5] = 2;
            jpeg[startOfScanIndex + 7] = 1;

            var decoder = new JpegDecoder(jpeg);
            var decoded = decoder.Decode();

            var expectedChannelValues = new byte[] { 80, 10, 160, 240 };
            for (var i = 0; i < decoded.Length; i++)
            {
                Assert.AreEqual(expectedChannelValues[i % 4], decoded[i], $"Sample {i}.");
            }
        }

        [TestMethod]
        public void TestOversizedAcMagnitudeCategoriesDoNotTruncateTheScan()
        {
            const int Width = 16;
            const int Height = 8;
            const byte ExpectedSecondBlockSample = 128;

            var dcSpec = new JpegHuffmanTableSpec(BuildCodeLengthCounts(codeLength: 1, codeCount: 1), new byte[] { 0x00 });
            var acSpec = new JpegHuffmanTableSpec(BuildCodeLengthCounts(codeLength: 16, codeCount: 2), new byte[] { 0x0F, 0x00 });
            const uint DcCategoryZeroCode = 0b0;
            const uint AcCategoryFifteenCode = 0x0000;
            const uint AcEndOfBlockCode = 0x0001;
            const uint CategoryFifteenMagnitude = 0x4000;

            using var output = new PooledBufferWriter(1024);
            JpegHeaderWriter.WriteStartOfImage(output);
            JpegHeaderWriter.WriteQuantizationTable(output, Enumerable.Repeat((ushort)1, 64).ToArray());
            JpegHeaderWriter.WriteFrameHeader(output, Width, Height, 1);
            JpegHeaderWriter.WriteHuffmanTables(output, dcSpec, acSpec);
            JpegHeaderWriter.WriteScanHeader(output, 1);

            var writer = new JpegBitWriter(output);
            writer.WriteBits(DcCategoryZeroCode, 1);
            for (var coefficientIndex = 1; coefficientIndex < 64; coefficientIndex++)
            {
                writer.WriteBits(AcCategoryFifteenCode, 16);
                writer.WriteBits(CategoryFifteenMagnitude, 15);
            }

            writer.WriteBits(DcCategoryZeroCode, 1);
            writer.WriteBits(AcEndOfBlockCode, 16);
            writer.Flush();
            JpegHeaderWriter.WriteEndOfImage(output);

            var decoder = new JpegDecoder(output.ToArray());
            var decoded = decoder.Decode();

            for (var y = 0; y < Height; y++)
            {
                for (var x = 8; x < Width; x++)
                {
                    Assert.AreEqual(ExpectedSecondBlockSample, decoded[(y * Width) + x], $"Sample at ({x}, {y}).");
                }
            }
        }

        [TestMethod]
        public void TestUndefinedAcSymbolIsRejectedByDecode()
        {
            using var output = new PooledBufferWriter(1024);
            WriteHeaders(output, 8, 8, 1, 1, BuildSingleCodeSpec(0x00), BuildSingleCodeSpec(0x10));

            var writer = new JpegBitWriter(output);
            writer.WriteBits(0, 1);
            writer.WriteBits(0, 1);
            writer.Flush();
            JpegHeaderWriter.WriteEndOfImage(output);

            AssertDecodeThrowsInvalidData(output.ToArray());
        }

        [TestMethod]
        public void TestZeroRunLengthExceedingTheBlockIsRejectedByDecode()
        {
            using var output = new PooledBufferWriter(1024);
            WriteHeaders(output, 8, 8, 1, 1, BuildSingleCodeSpec(0x00), BuildSingleCodeSpec(AcSymbol.ZeroRun));

            var writer = new JpegBitWriter(output);
            writer.WriteBits(0, 1);
            for (var zeroRunIndex = 0; zeroRunIndex < 4; zeroRunIndex++)
            {
                writer.WriteBits(0, 1);
            }

            writer.Flush();
            JpegHeaderWriter.WriteEndOfImage(output);

            AssertDecodeThrowsInvalidData(output.ToArray());
        }

        [TestMethod]
        public void TestComponentWithoutScanIsRejectedByDecode()
        {
            using var output = new PooledBufferWriter(1024);
            WriteHeaders(output, 8, 8, 2, 1, BuildSingleCodeSpec(0x00), BuildSingleCodeSpec(AcSymbol.EndOfBlock));

            var writer = new JpegBitWriter(output);
            writer.WriteBits(0, 1);
            writer.WriteBits(0, 1);
            writer.Flush();
            JpegHeaderWriter.WriteEndOfImage(output);

            AssertDecodeThrowsInvalidData(output.ToArray());
        }

        [TestMethod]
        public void TestComponentWithMultipleScansIsRejectedByDecode()
        {
            using var output = new PooledBufferWriter(1024);
            WriteHeaders(output, 8, 8, 1, 1, BuildSingleCodeSpec(0x00), BuildSingleCodeSpec(AcSymbol.EndOfBlock));

            var writer = new JpegBitWriter(output);
            writer.WriteBits(0, 1);
            writer.WriteBits(0, 1);
            writer.Flush();

            JpegHeaderWriter.WriteScanHeader(output, 1);
            writer.WriteBits(0, 1);
            writer.WriteBits(0, 1);
            writer.Flush();
            JpegHeaderWriter.WriteEndOfImage(output);

            AssertDecodeThrowsInvalidData(output.ToArray());
        }

        [TestMethod]
        public void TestDuplicateFrameComponentIdsAreRejectedByIdentify()
        {
            var data = new byte[]
            {
                0xFF, 0xD8,
                0xFF, 0xC0, 0x00, 0x0E, 0x08, 0x00, 0x10, 0x00, 0x10, 0x02,
                0x01, 0x11, 0x00,
                0x01, 0x11, 0x00,
            };

            _ = Assert.ThrowsExactly<InvalidDataException>(() => new JpegDecoder(data));
        }

        [TestMethod]
        public void TestDuplicateScanComponentIdsAreRejectedByDecode()
        {
            var jpeg = EncodeTestImage(restartInterval: 0);
            var startOfScanIndex = jpeg.AsSpan().IndexOf(new byte[] { 0xFF, (byte)JpegMarker.StartOfScan });
            Assert.IsTrue(startOfScanIndex >= 0, "The encoded data does not contain an SOS marker.");
            jpeg[startOfScanIndex + 7] = 1;

            AssertDecodeThrowsInvalidData(jpeg);
        }

        [TestMethod]
        public void TestOutOfSequenceRestartMarkerIsRejectedByDecode()
        {
            var jpeg = EncodeTestImage(restartInterval: 4);
            var restartMarkerIndex = jpeg.AsSpan().IndexOf(new byte[] { 0xFF, (byte)JpegMarker.Restart0 });
            Assert.IsTrue(restartMarkerIndex >= 0, "The encoded data does not contain a restart marker.");
            jpeg[restartMarkerIndex + 1] = (byte)JpegMarker.Restart0 + 1;

            AssertDecodeThrowsInvalidData(jpeg);
        }

        [TestMethod]
        public void TestExtraBytesBeforeRestartMarkerAreRejectedByDecode()
        {
            var jpeg = EncodeTestImage(restartInterval: 4).ToList();
            var restartMarkerIndex = jpeg.ToArray().AsSpan().IndexOf(new byte[] { 0xFF, (byte)JpegMarker.Restart0 });
            Assert.IsTrue(restartMarkerIndex >= 0, "The encoded data does not contain a restart marker.");
            jpeg.InsertRange(restartMarkerIndex, new byte[] { 0x00, 0x00 });

            AssertDecodeThrowsInvalidData(jpeg.ToArray());
        }

        [TestMethod]
        public void TestGarbageBetweenSegmentsIsRejectedByIdentify()
        {
            var data = new List<byte> { 0xFF, 0xD8, 0x12, 0x34 };
            data.AddRange(BuildSof(8, 16, 16, 1));

            _ = Assert.ThrowsExactly<InvalidDataException>(() => new JpegDecoder(data.ToArray()));
        }

        [TestMethod]
        public void TestDcCoefficientOutOfRangeIsRejectedByDecode()
        {
            const int MaximumDcMagnitudeCategory = 15;
            const uint MaximumDcDifference = 0x7FFF;

            using var output = new PooledBufferWriter(1024);
            WriteHeaders(output, 16, 8, 1, 1, BuildSingleCodeSpec(MaximumDcMagnitudeCategory), BuildSingleCodeSpec(AcSymbol.EndOfBlock));

            var writer = new JpegBitWriter(output);
            for (var blockIndex = 0; blockIndex < 2; blockIndex++)
            {
                writer.WriteBits(0, 1);
                writer.WriteBits(MaximumDcDifference, MaximumDcMagnitudeCategory);
                writer.WriteBits(0, 1);
            }

            writer.Flush();
            JpegHeaderWriter.WriteEndOfImage(output);

            AssertDecodeThrowsInvalidData(output.ToArray());
        }

        private static byte[] EncodeTestImage(int restartInterval)
        {
            const int Width = 64;
            const int Height = 64;
            var pixels = new byte[Width * Height * 4];
            for (var i = 0; i < pixels.Length; i++)
            {
                pixels[i] = (byte)((i * 31) ^ (i >> 3));
            }

            return new JpegEncoder(new JpegEncoderOptions { Quality = 100, RestartInterval = restartInterval }).Encode(pixels, Width, Height, 4);
        }

        private static JpegHuffmanTableSpec BuildSingleCodeSpec(byte symbol)
        {
            return new JpegHuffmanTableSpec(BuildCodeLengthCounts(codeLength: 1, codeCount: 1), new byte[] { symbol });
        }

        private static void WriteHeaders(
            PooledBufferWriter output,
            int width,
            int height,
            int frameComponentCount,
            int scanComponentCount,
            JpegHuffmanTableSpec dcSpec,
            JpegHuffmanTableSpec acSpec)
        {
            JpegHeaderWriter.WriteStartOfImage(output);
            JpegHeaderWriter.WriteQuantizationTable(output, Enumerable.Repeat((ushort)1, 64).ToArray());
            JpegHeaderWriter.WriteFrameHeader(output, width, height, frameComponentCount);
            JpegHeaderWriter.WriteHuffmanTables(output, dcSpec, acSpec);
            JpegHeaderWriter.WriteScanHeader(output, scanComponentCount);
        }

        private static void AssertDecodeThrowsInvalidData(byte[] data)
        {
            var decoder = new JpegDecoder(data);

            _ = Assert.ThrowsExactly<InvalidDataException>(() => decoder.Decode());
        }

        private static byte[] BuildCodeLengthCounts(int codeLength, byte codeCount)
        {
            var codeLengthCounts = new byte[16];
            codeLengthCounts[codeLength - 1] = codeCount;
            return codeLengthCounts;
        }

        private static IEnumerable<byte> BuildSof(int precision, int width, int height, int componentCount)
        {
            var payload = new List<byte>
            {
                (byte)precision,
                (byte)(height >> 8),
                (byte)height,
                (byte)(width >> 8),
                (byte)width,
                (byte)componentCount,
            };

            for (var i = 0; i < componentCount; i++)
            {
                payload.Add((byte)(i + 1));
                payload.Add(0x11);
                payload.Add(0x00);
            }

            var length = payload.Count + 2;
            var segment = new List<byte> { 0xFF, 0xC0, (byte)(length >> 8), (byte)length };
            segment.AddRange(payload);
            return segment;
        }

        private static void AssertIdentifyThrowsInvalidData(byte[] data)
        {
            AssertIdentifyThrows<InvalidDataException>(data);
        }

        private static void AssertIdentifyThrows<TException>(byte[] data)
            where TException : Exception
        {
            _ = Assert.ThrowsExactly<TException>(() => new JpegDecoder(data));
        }

        private static void DecodeTruncated(byte[] jpeg, List<int> lengths)
        {
            foreach (var length in lengths)
            {
                var truncated = jpeg.AsSpan(0, length).ToArray();
                try
                {
                    _ = new JpegDecoder(truncated).Decode();
                }
                catch (InvalidDataException)
                {
                }
                catch (NotSupportedException)
                {
                }
            }
        }

        private static void DecodeBitFlipped(byte[] mipJpeg)
        {
            var random = new Random(1234);
            for (var trial = 0; trial < 200; trial++)
            {
                var corrupted = (byte[])mipJpeg.Clone();
                for (var flips = 0; flips < 4; flips++)
                {
                    var index = random.Next(corrupted.Length);
                    corrupted[index] ^= (byte)(1 << random.Next(8));
                }

                try
                {
                    _ = new JpegDecoder(corrupted).Decode();
                }
                catch (InvalidDataException)
                {
                }
                catch (NotSupportedException)
                {
                }
            }
        }
    }
}