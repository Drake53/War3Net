namespace War3Net.Drawing.Jpeg.Dct
{
    internal static partial class BlockOps
    {
        private static ReadOnlySpan<double> AanScaleFactors => new double[]
        {
            1.0, 1.387039845, 1.306562965, 1.175875602,
            1.0, 0.785694958, 0.541196100, 0.275899379,
        };

        public static float[] BuildDequantizationTable(ReadOnlySpan<ushort> quantizationTable)
        {
            var scales = AanScaleFactors;
            var table = new float[64];
            for (var row = 0; row < 8; row++)
            {
                for (var column = 0; column < 8; column++)
                {
                    var i = (row * 8) + column;
                    table[i] = (float)(quantizationTable[i] * scales[row] * scales[column] * 0.125);
                }
            }

            return table;
        }

        public static float[] BuildQuantizationReciprocalTable(ReadOnlySpan<ushort> quantizationTable)
        {
            var scales = AanScaleFactors;
            var table = new float[64];
            for (var row = 0; row < 8; row++)
            {
                for (var column = 0; column < 8; column++)
                {
                    var i = (row * 8) + column;
                    table[i] = (float)(1.0 / (quantizationTable[i] * scales[row] * scales[column] * 8.0));
                }
            }

            return table;
        }

        public static void DequantizeToFloat(
            ReadOnlySpan<short> coefficients,
            float[] dequantizationTable,
            Span<float> destination)
        {
            if (SimdSupport.UseVector256)
            {
                DequantizeToFloatVector256(coefficients, dequantizationTable, destination);
                return;
            }

            if (SimdSupport.UseVector128)
            {
                DequantizeToFloatVector128(coefficients, dequantizationTable, destination);
                return;
            }

            for (var i = 0; i < 64; i++)
            {
                destination[i] = coefficients[i] * dequantizationTable[i];
            }

            destination[0] += 128f;
        }

        public static void ConvertClampToBytes(
            ReadOnlySpan<float> source,
            Span<byte> destination)
        {
            if (SimdSupport.UseVector256)
            {
                ConvertClampToBytesVector256(source, destination);
                return;
            }

            if (SimdSupport.UseVector128)
            {
                ConvertClampToBytesVector128(source, destination);
                return;
            }

            for (var i = 0; i < 64; i++)
            {
                var value = source[i];
                value = value < 0f ? 0f : (value > 255f ? 255f : value);
                destination[i] = (byte)(int)(value + 0.5f);
            }
        }

        public static void QuantizeFromFloat(
            ReadOnlySpan<float> dct,
            float[] reciprocalTable,
            Span<short> destination)
        {
            if (SimdSupport.UseVector128)
            {
                QuantizeFromFloatVector128(dct, reciprocalTable, destination);
                return;
            }

            for (var i = 0; i < 64; i++)
            {
                var value = dct[i] * reciprocalTable[i];
                destination[i] = (short)(int)(value + (value >= 0f ? 0.5f : -0.5f));
            }
        }
    }
}