namespace War3Net.Build.Core.Tests.Environment
{
    [TestClass]
    public class MapShadowMapTests
    {
        [TestMethod]
        [DynamicTestData(TestDataFileType.MapShadowMap)]
        public void TestBinarySerialization(string filePath)
        {
            SerializationTestHelper.RunBinaryRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapShadowMap,
                BinaryWriterExtensions.Write);
        }

        [TestMethod]
        [DynamicTestData(TestDataFileType.MapShadowMap)]
        public void TestJsonSerialization(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapShadowMap,
                BinaryWriterExtensions.Write,
                false);
        }

        [TestMethod]
        [DynamicTestData(TestDataFileType.MapShadowMap)]
        public void TestJsonSerializationStringEnums(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapShadowMap,
                BinaryWriterExtensions.Write,
                true);
        }
    }
}