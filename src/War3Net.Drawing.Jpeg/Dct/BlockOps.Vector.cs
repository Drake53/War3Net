using static War3Net.Drawing.Jpeg.Vector128Operations;

namespace War3Net.Drawing.Jpeg.Dct
{
    internal static partial class BlockOps
    {
        private static void DequantizeToFloatVector128(
            ReadOnlySpan<short> coefficients,
            float[] dequantizationTable,
            Span<float> destination)
        {
            ref var coefficientsRef = ref MemoryMarshal.GetReference(coefficients);
            ref var tableRef = ref MemoryMarshal.GetReference(dequantizationTable.AsSpan());
            ref var destinationRef = ref MemoryMarshal.GetReference(destination);

            for (nuint i = 0; i < 64; i += 8)
            {
                var coefficientRow = Load(ref coefficientsRef, i);
                var lower = WidenLower(coefficientRow);
                var upper = WidenUpper(coefficientRow);

                var lowerResult = Multiply(ConvertToSingle(lower), Load(ref tableRef, i));
                var upperResult = Multiply(ConvertToSingle(upper), Load(ref tableRef, i + 4));

                Store(lowerResult, ref destinationRef, i);
                Store(upperResult, ref destinationRef, i + 4);
            }

            destination[0] += 128f;
        }

        private static void DequantizeToFloatVector256(
            ReadOnlySpan<short> coefficients,
            float[] dequantizationTable,
            Span<float> destination)
        {
            ref var coefficientsRef = ref MemoryMarshal.GetReference(coefficients);
            ref var tableRef = ref MemoryMarshal.GetReference(dequantizationTable.AsSpan());
            ref var destinationRef = ref MemoryMarshal.GetReference(destination);

            for (nuint i = 0; i < 64; i += 8)
            {
                var coefficientRow = Avx2.ConvertToVector256Int32(Load(ref coefficientsRef, i));
                var result = Avx.Multiply(Avx.ConvertToVector256Single(coefficientRow), Vector256Operations.Load(ref tableRef, i));
                Vector256Operations.Store(result, ref destinationRef, i);
            }

            destination[0] += 128f;
        }

        private static void ConvertClampToBytesVector256(
            ReadOnlySpan<float> source,
            Span<byte> destination)
        {
            const byte RestoreLaneOrder = 0b11011000;

            ref var sourceRef = ref MemoryMarshal.GetReference(source);
            ref var destinationRef = ref MemoryMarshal.GetReference(destination);

            var zero = Vector256<float>.Zero;
            var max = Vector256.Create(255f);
            var half = Vector256.Create(0.5f);

            for (nuint i = 0; i < 64; i += 16)
            {
                var rounded0 = Avx.ConvertToVector256Int32WithTruncation(Avx.Add(Avx.Min(Avx.Max(Vector256Operations.Load(ref sourceRef, i), zero), max), half));
                var rounded1 = Avx.ConvertToVector256Int32WithTruncation(Avx.Add(Avx.Min(Avx.Max(Vector256Operations.Load(ref sourceRef, i + 8), zero), max), half));

                var shorts = Avx2.Permute4x64(Avx2.PackSignedSaturate(rounded0, rounded1).AsInt64(), RestoreLaneOrder).AsInt16();
                var bytes = Sse2.PackUnsignedSaturate(shorts.GetLower(), shorts.GetUpper());

                Store(bytes, ref destinationRef, i);
            }
        }

        private static void ConvertClampToBytesVector128(
            ReadOnlySpan<float> source,
            Span<byte> destination)
        {
            ref var sourceRef = ref MemoryMarshal.GetReference(source);
            ref var destinationRef = ref MemoryMarshal.GetReference(destination);

            var zero = Vector128<float>.Zero;
            var max = Vector128.Create(255f);
            var half = Vector128.Create(0.5f);

            for (nuint i = 0; i < 64; i += 16)
            {
                var rounded0 = ConvertToInt32(Add(Min(Max(Load(ref sourceRef, i), zero), max), half));
                var rounded1 = ConvertToInt32(Add(Min(Max(Load(ref sourceRef, i + 4), zero), max), half));
                var rounded2 = ConvertToInt32(Add(Min(Max(Load(ref sourceRef, i + 8), zero), max), half));
                var rounded3 = ConvertToInt32(Add(Min(Max(Load(ref sourceRef, i + 12), zero), max), half));

                var shorts0 = Narrow(rounded0, rounded1);
                var shorts1 = Narrow(rounded2, rounded3);
                var bytes = Narrow(shorts0.AsUInt16(), shorts1.AsUInt16());

                Store(bytes, ref destinationRef, i);
            }
        }

        private static void QuantizeFromFloatVector128(
            ReadOnlySpan<float> dct,
            float[] reciprocalTable,
            Span<short> destination)
        {
            ref var dctRef = ref MemoryMarshal.GetReference(dct);
            ref var tableRef = ref MemoryMarshal.GetReference(reciprocalTable.AsSpan());
            ref var destinationRef = ref MemoryMarshal.GetReference(destination);

            var half = Vector128.Create(0.5f);
            var signMask = Vector128.Create(-0.0f);

            for (nuint i = 0; i < 64; i += 8)
            {
                var lower = Multiply(Load(ref dctRef, i), Load(ref tableRef, i));
                var upper = Multiply(Load(ref dctRef, i + 4), Load(ref tableRef, i + 4));

                lower = Add(lower, Or(And(lower, signMask), half));
                upper = Add(upper, Or(And(upper, signMask), half));

                var result = Narrow(ConvertToInt32(lower), ConvertToInt32(upper));
                Store(result, ref destinationRef, i);
            }
        }
    }
}