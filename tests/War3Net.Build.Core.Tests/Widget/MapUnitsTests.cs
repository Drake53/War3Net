namespace War3Net.Build.Core.Tests.Widget
{
    [TestClass]
    public class MapUnitsTests
    {
        [TestMethod]
        [FlakyDynamicTestData(
            TestDataFileType.MapUnits,
            "Jurassic Park Survival EE v6.4.w3x/war3mapUnits.doo",
            "Units/war3mapUnits.doo")]
        public void TestBinarySerialization(string filePath)
        {
            SerializationTestHelper.RunBinaryRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapUnits,
                BinaryWriterExtensions.Write);
        }

        [TestMethod]
        [FlakyDynamicTestData(
            TestDataFileType.MapUnits,
            "Jurassic Park Survival EE v6.4.w3x/war3mapUnits.doo",
            "Units/war3mapUnits.doo")]
        public void TestJsonSerialization(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapUnits,
                BinaryWriterExtensions.Write,
                false);
        }

        [TestMethod]
        [FlakyDynamicTestData(
            TestDataFileType.MapUnits,
            "Jurassic Park Survival EE v6.4.w3x/war3mapUnits.doo",
            "Units/war3mapUnits.doo")]
        public void TestJsonSerializationStringEnums(string filePath)
        {
            SerializationTestHelper.RunJsonRWTest(
                filePath,
                BinaryReaderExtensions.ReadMapUnits,
                BinaryWriterExtensions.Write,
                true);
        }
    }
}