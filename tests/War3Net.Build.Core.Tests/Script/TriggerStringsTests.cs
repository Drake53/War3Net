namespace War3Net.Build.Core.Tests.Script
{
    [TestClass]
    public class TriggerStringsTests
    {
        [FlakyTestMethod]
        [DynamicTestData(TestDataFileType.TriggerStrings)]
        public void TestParseTriggerStrings(string triggerStringsFilePath)
        {
            using var expectedStream = MpqFile.OpenRead(triggerStringsFilePath);
            using var reader = new StreamReader(expectedStream, UTF8EncodingProvider.StrictUTF8);
            var triggerStrings = reader.ReadTriggerStrings();

            using var actualStream = new MemoryStream();
            using var writer = new StreamWriter(actualStream, reader.CurrentEncoding);
            writer.WriteTriggerStrings(triggerStrings);
            writer.Flush();

            StreamAssert.AreEqualText(expectedStream, actualStream, true);
        }
    }
}