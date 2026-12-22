namespace War3Net.Toolkit.Wasm
{
    internal static class ImageFormats
    {
        internal static readonly Dictionary<string, Func<byte[], IImage>> OpenByExtension = new(StringComparer.OrdinalIgnoreCase)
        {
            [".blp"] = static fileBytes => new BlpImage(fileBytes),
        };
    }
}