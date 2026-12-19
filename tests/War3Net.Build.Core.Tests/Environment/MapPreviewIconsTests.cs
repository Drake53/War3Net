namespace War3Net.Build.Core.Tests.Environment
{
    [TestClass]
    public class MapPreviewIconsTests
    {
        [TestMethod]
        [DynamicTestData(TestDataFileType.MapPreviewIcons)]
        public void TestBinarySerialization(string filePath)
        {
            SerializationTestHelper.RunBinaryRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapPreviewIcons,
                BinaryWriterExtensions.Write);
        }

        [TestMethod]
        [DynamicTestData(TestDataFileType.MapPreviewIcons)]
        public void TestJsonSerialization(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapPreviewIcons,
                BinaryWriterExtensions.Write,
                false);
        }

        [TestMethod]
        [DynamicTestData(TestDataFileType.MapPreviewIcons)]
        public void TestJsonSerializationStringEnums(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapPreviewIcons,
                BinaryWriterExtensions.Write,
                true);
        }

#if false
        [TestMethod]
        [DynamicData(nameof(GetMapPreviewIconsMapFolders))]
        public void TestGenerateMapPreviewIcons(string mapFolder)
        {
            var map = Map.Open(mapFolder);

            var expected = map.PreviewIcons;
            var actual = MapFileFactory.PreviewIcons(map);

            Assert.AreEqual(expected.Icons.Count, actual.Icons.Count);

            for (var i = 0; i < expected.Icons.Count; i++)
            {
                var expectedIcon = expected.Icons[i];
                var actualIcon = actual.Icons[i];

                const int delta = 1;
                Assert.AreEqual(expectedIcon.IconType, actualIcon.IconType);
                Assert.AreEqual(expectedIcon.X, actualIcon.X, delta);
                Assert.AreEqual(expectedIcon.Y, actualIcon.Y, delta);
                Assert.AreEqual(expectedIcon.Color.ToArgb(), actualIcon.Color.ToArgb());
            }
        }

        private static IEnumerable<object[]> GetMapPreviewIconsMapFolders()
        {
            yield return new[] { TestDataProvider.GetPath("MapFiles/TestIcons1") };
            yield return new[] { TestDataProvider.GetPath("MapFiles/TestIcons2") };
        }
#endif
    }
}