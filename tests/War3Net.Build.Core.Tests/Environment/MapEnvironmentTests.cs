namespace War3Net.Build.Core.Tests.Environment
{
    [TestClass]
    public class MapEnvironmentTests
    {
#if false
        [TestMethod]
        public void TestDefaultMapEnvironment()
        {
            // Get World Editor default environment file.
            using var defaultEnvironmentStream = File.OpenRead(TestDataProvider.GetPath("MapFiles/DefaultMapFiles/war3map.w3e"));
            using var defaultEnvironmentReader = new BinaryReader(defaultEnvironmentStream);
            var defaultMapEnvironment = defaultEnvironmentReader.ReadMapEnvironment();
            defaultEnvironmentStream.Position = 0;

            // Get War3Net default environment file.
            var mapEnvironment = MapEnvironment.Default;

            // Update defaults that are different.
            var tileEnumerator = defaultMapEnvironment.TerrainTiles.GetEnumerator();
            foreach (var tile in mapEnvironment)
            {
                tileEnumerator.MoveNext();
                tile.Variation = tileEnumerator.Current.Variation;
                tile.CliffVariation = tileEnumerator.Current.CliffVariation;
            }

            // Compare files.
            using var mapEnvironmentStream = new MemoryStream();
            mapEnvironment.SerializeTo(mapEnvironmentStream, true);
            mapEnvironmentStream.Position = 0;

            StreamAssert.AreEqual(defaultEnvironmentStream, mapEnvironmentStream);
        }
#endif

        [TestMethod]
        [DynamicTestData(TestDataFileType.MapEnvironment)]
        public void TestBinarySerialization(string filePath)
        {
            SerializationTestHelper.RunBinaryRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapEnvironment,
                BinaryWriterExtensions.Write);
        }

        [TestMethod]
        [DynamicTestData(TestDataFileType.MapEnvironment)]
        public void TestJsonSerialization(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapEnvironment,
                BinaryWriterExtensions.Write,
                false);
        }

        [TestMethod]
        [DynamicTestData(TestDataFileType.MapEnvironment)]
        public void TestJsonSerializationStringEnums(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapEnvironment,
                BinaryWriterExtensions.Write,
                true);
        }

        [TestMethod]
        [DynamicData(nameof(GetDefaultEnvironmentFiles))]
        public void TestDefaultTileset(string environmentFilePath)
        {
            using var fileStream = File.OpenRead(environmentFilePath);
            using var reader = new BinaryReader(fileStream);
            var environment = reader.ReadMapEnvironment();
            Assert.IsTrue(environment.IsDefaultTileset());
        }

        private static IEnumerable<object[]> GetDefaultEnvironmentFiles()
        {
            return TestDataProvider.GetDynamicData(
                $"*{MapEnvironment.FileExtension}",
                SearchOption.TopDirectoryOnly,
                Path.Combine("Environment", "Default"));
        }
    }
}