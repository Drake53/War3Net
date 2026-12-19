namespace War3Net.Build.Core.Tests.Object
{
    [TestClass]
    public class BuffObjectDataTests
    {
        [TestMethod]
        [DynamicTestData(TestDataFileType.BuffObjectData)]
        public void TestBinarySerialization(string filePath)
        {
            SerializationTestHelper.RunBinaryRWTest(
                filePath,
                BinaryReaderExtensions.ReadBuffObjectData,
                BinaryWriterExtensions.Write);
        }

        [TestMethod]
        [DynamicTestData(TestDataFileType.BuffObjectData)]
        public void TestJsonSerialization(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadBuffObjectData,
                BinaryWriterExtensions.Write,
                false);
        }

        [TestMethod]
        [DynamicTestData(TestDataFileType.BuffObjectData)]
        public void TestJsonSerializationStringEnums(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadBuffObjectData,
                BinaryWriterExtensions.Write,
                true);
        }
    }
}