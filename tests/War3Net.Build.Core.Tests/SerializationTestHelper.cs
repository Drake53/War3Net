namespace War3Net.Build.Core.Tests
{
    internal static class SerializationTestHelper
    {
        internal static void RunBinaryRWTest<TFile>(
            string filePath,
            Func<BinaryReader, TFile> read,
            Action<BinaryWriter, TFile> write)
        {
            using var expectedStream = MpqFile.OpenRead(filePath);
            using var reader = new BinaryReader(expectedStream);
            var parsedFile = read(reader);

            using var actualStream = new MemoryStream();
            using var writer = new BinaryWriter(actualStream);
            write(writer, parsedFile);
            writer.Flush();

            StreamAssert.AreEqual(expectedStream, actualStream, true);
        }

        internal static void RunJsonRWTest<TFile>(
            string filePath,
            Func<BinaryReader, TFile> read,
            Action<BinaryWriter, TFile> write,
            bool useStringEnumConverter)
        {
            using var expectedStream = MpqFile.OpenRead(filePath);
            using var reader = new BinaryReader(expectedStream);
            var parsedFile = read(reader);

            var options = GetJsonSerializerOptions(useStringEnumConverter);
            var json = JsonSerializer.Serialize(parsedFile, options);
            var deserializedFile = JsonSerializer.Deserialize<TFile>(json, options);
            Assert.IsNotNull(deserializedFile);

            using var actualStream = new MemoryStream();
            using var writer = new BinaryWriter(actualStream);
            write(writer, deserializedFile);
            writer.Flush();

            StreamAssert.AreEqual(expectedStream, actualStream, true, false);
        }

        private static JsonSerializerOptions GetJsonSerializerOptions(bool useStringEnumConverter)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
            };

            options.Converters.Add(new JsonStringVersionConverter());
            if (useStringEnumConverter)
            {
                options.Converters.Add(new JsonStringEnumConverter());
            }

            return options;
        }
    }
}