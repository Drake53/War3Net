namespace War3Net.Drawing.Jpeg
{
    internal static class JpegStandardQuantizationTables
    {
        public static ReadOnlySpan<ushort> Luminance => new ushort[]
        {
            16, 11, 10, 16, 24, 40, 51, 61,
            12, 12, 14, 19, 26, 58, 60, 55,
            14, 13, 16, 24, 40, 57, 69, 56,
            14, 17, 22, 29, 51, 87, 80, 62,
            18, 22, 37, 56, 68, 109, 103, 77,
            24, 35, 55, 64, 81, 104, 113, 92,
            49, 64, 78, 87, 103, 121, 120, 101,
            72, 92, 95, 98, 112, 100, 103, 99,
        };

        public static void ScaleByQuality(
            ReadOnlySpan<ushort> table,
            int quality,
            Span<ushort> destination)
        {
            if (table.Length < 64)
            {
                throw new ArgumentException("The quantization table must have 64 elements.", nameof(table));
            }

            if (destination.Length < 64)
            {
                throw new ArgumentException("The destination must have room for 64 elements.", nameof(destination));
            }

            if (quality < 1 ||
                quality > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(quality), "The quality must be between 1 and 100.");
            }

            var scale = quality < 50 ? 5000 / quality : 200 - (quality * 2);

            for (var i = 0; i < 64; i++)
            {
                var value = ((table[i] * scale) + 50) / 100;
                destination[i] = (ushort)Math.Clamp(value, 1, 255);
            }
        }
    }
}