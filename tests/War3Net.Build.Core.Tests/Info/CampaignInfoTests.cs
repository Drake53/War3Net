namespace War3Net.Build.Core.Tests.Info
{
    [TestClass]
    public class CampaignInfoTests
    {
        [TestMethod]
        [DynamicTestData(TestDataFileType.CampaignInfo)]
        public void TestBinarySerialization(string filePath)
        {
            SerializationTestHelper.RunBinaryRWTest(
                filePath,
                BinaryReaderExtensions.ReadCampaignInfo,
                BinaryWriterExtensions.Write);
        }

        [TestMethod]
        [DynamicTestData(TestDataFileType.CampaignInfo)]
        public void TestJsonSerialization(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadCampaignInfo,
                BinaryWriterExtensions.Write,
                false);
        }

        [TestMethod]
        [DynamicTestData(TestDataFileType.CampaignInfo)]
        public void TestJsonSerializationStringEnums(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadCampaignInfo,
                BinaryWriterExtensions.Write,
                true);
        }
    }
}