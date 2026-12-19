namespace War3Net.Build.Core.Tests.Object
{
    [TestClass]
    public class DoodadObjectDataTests
    {
        [TestMethod]
        [FlakyDynamicTestData(
            TestDataFileType.DoodadObjectData,
            "PKCompressed.w3x/war3map.w3d",
            "306913.w3x/war3map.w3d")]
        public void TestBinarySerialization(string filePath)
        {
            SerializationTestHelper.RunBinaryRWTest(
                filePath,
                BinaryReaderExtensions.ReadDoodadObjectData,
                BinaryWriterExtensions.Write);
        }

        [TestMethod]
        [FlakyDynamicTestData(
            TestDataFileType.DoodadObjectData,
            "PKCompressed.w3x/war3map.w3d",
            "306913.w3x/war3map.w3d")]
        public void TestJsonSerialization(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadDoodadObjectData,
                BinaryWriterExtensions.Write,
                false);
        }

        [TestMethod]
        [FlakyDynamicTestData(
            TestDataFileType.DoodadObjectData,
            "PKCompressed.w3x/war3map.w3d",
            "306913.w3x/war3map.w3d")]
        public void TestJsonSerializationStringEnums(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadDoodadObjectData,
                BinaryWriterExtensions.Write,
                true);
        }
    }
}