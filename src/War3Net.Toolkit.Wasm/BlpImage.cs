namespace War3Net.Toolkit.Wasm
{
    internal sealed class BlpImage : IImage
    {
        private const byte PalettedEncoding = 1;
        private const byte DxtEncoding = 2;
        private const byte RawEncoding = 3;

        private readonly BlpFile _blpFile;

        internal BlpImage(byte[] fileBytes)
        {
            _blpFile = new BlpFile(new MemoryStream(fileBytes));
        }

        public int LevelCount => Math.Max(1, _blpFile.MipMapCount);

        public bool HasAlpha => _blpFile.AlphaDepth > 0;

        public string Details => $"{_blpFile.FileFormatVersion} {(_blpFile.IsJpeg ? "JPEG" : GetEncodingName(_blpFile.ColorEncoding))}";

        public ImageLevel DecodeLevel(int level)
        {
            var pixels = _blpFile.GetPixels(level, out var width, out var height, bgra: false);
            if (!HasAlpha)
            {
                for (var i = 3; i < pixels.Length; i += 4)
                {
                    pixels[i] = byte.MaxValue;
                }
            }

            return new ImageLevel(width, height, pixels);
        }

        public void Dispose()
        {
            _blpFile.Dispose();
        }

        private static string GetEncodingName(byte colorEncoding)
        {
            return colorEncoding switch
            {
                PalettedEncoding => "Paletted",
                DxtEncoding => "DXT",
                RawEncoding => "BGRA",
                _ => "Unknown",
            };
        }
    }
}