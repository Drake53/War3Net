namespace War3Net.Build.Core.Tests.Environment
{
    [TestClass]
    public class MapPathingMapTests
    {
        [TestMethod]
        [DynamicTestData(TestDataFileType.MapPathingMap)]
        public void TestBinarySerialization(string filePath)
        {
            SerializationTestHelper.RunBinaryRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapPathingMap,
                BinaryWriterExtensions.Write);
        }

        [TestMethod]
        [DynamicTestData(TestDataFileType.MapPathingMap)]
        public void TestJsonSerialization(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapPathingMap,
                BinaryWriterExtensions.Write,
                false);
        }

        [TestMethod]
        [DynamicTestData(TestDataFileType.MapPathingMap)]
        public void TestJsonSerializationStringEnums(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapPathingMap,
                BinaryWriterExtensions.Write,
                true);
        }
    }
}