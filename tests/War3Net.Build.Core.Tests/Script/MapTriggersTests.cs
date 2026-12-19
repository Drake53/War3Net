namespace War3Net.Build.Core.Tests.Script
{
    [TestClass]
    public class MapTriggersTests
    {
        [FlakyTestMethod]
        [DynamicTestData(TestDataFileType.MapTriggers)]
        public void TestBinarySerialization(string filePath)
        {
            SerializationTestHelper.RunBinaryRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapTriggers,
                BinaryWriterExtensions.Write);
        }

        [FlakyTestMethod]
        [DynamicTestData(TestDataFileType.MapTriggers)]
        public void TestJsonSerialization(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapTriggers,
                BinaryWriterExtensions.Write,
                false);
        }

        [FlakyTestMethod]
        [DynamicTestData(TestDataFileType.MapTriggers)]
        public void TestJsonSerializationStringEnums(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapTriggers,
                BinaryWriterExtensions.Write,
                true);
        }
    }
}