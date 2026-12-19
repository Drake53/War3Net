namespace War3Net.Build.Core.Tests.Object
{
    [TestClass]
    public class ObjectDataTests
    {
        [TestMethod]
        public void TestCreateNewObjectData()
        {
            var objectData = new ObjectData(ObjectDataFormatVersion.v2)
            {
                UnitData = new UnitObjectData(ObjectDataFormatVersion.v2),
                ItemData = new ItemObjectData(ObjectDataFormatVersion.v2),
                DestructableData = new DestructableObjectData(ObjectDataFormatVersion.v2),
                DoodadData = new DoodadObjectData(ObjectDataFormatVersion.v2),
                AbilityData = new AbilityObjectData(ObjectDataFormatVersion.v2),
                BuffData = new BuffObjectData(ObjectDataFormatVersion.v2),
                UpgradeData = new UpgradeObjectData(ObjectDataFormatVersion.v2),
            };

            using var memoryStream = new MemoryStream();
            using var writer = new BinaryWriter(memoryStream);
            writer.Write(objectData);

            memoryStream.Position = 0;

            using var reader = new BinaryReader(memoryStream);
            reader.ReadObjectData();
        }

        [TestMethod]
        [DynamicTestData(TestDataFileType.ObjectData)]
        public void TestBinarySerialization(string filePath)
        {
            SerializationTestHelper.RunBinaryRWTest(
                filePath,
                BinaryReaderExtensions.ReadObjectData,
                BinaryWriterExtensions.Write);
        }

        [TestMethod]
        [DynamicTestData(TestDataFileType.ObjectData)]
        public void TestJsonSerialization(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadObjectData,
                BinaryWriterExtensions.Write,
                false);
        }

        [TestMethod]
        [DynamicTestData(TestDataFileType.ObjectData)]
        public void TestJsonSerializationStringEnums(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadObjectData,
                BinaryWriterExtensions.Write,
                true);
        }
    }
}