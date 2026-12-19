namespace War3Net.Build.Core.Tests.Object
{
    [TestClass]
    public class AbilityObjectDataTests
    {
        [TestMethod]
        [DynamicTestData(TestDataFileType.AbilityObjectData)]
        public void TestBinarySerialization(string filePath)
        {
            SerializationTestHelper.RunBinaryRWTest(
                filePath,
                BinaryReaderExtensions.ReadAbilityObjectData,
                BinaryWriterExtensions.Write);
        }

        [TestMethod]
        [DynamicTestData(TestDataFileType.AbilityObjectData)]
        public void TestJsonSerialization(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadAbilityObjectData,
                BinaryWriterExtensions.Write,
                false);
        }

        [TestMethod]
        [DynamicTestData(TestDataFileType.AbilityObjectData)]
        public void TestJsonSerializationStringEnums(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadAbilityObjectData,
                BinaryWriterExtensions.Write,
                true);
        }
    }
}