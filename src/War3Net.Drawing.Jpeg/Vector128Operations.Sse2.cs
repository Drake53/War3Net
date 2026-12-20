namespace War3Net.Drawing.Jpeg
{
#if !NET7_0_OR_GREATER
    internal static partial class Vector128Operations
    {
        public static bool IsSupported => Sse2.IsSupported;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> Add(
            Vector128<float> left,
            Vector128<float> right)
        {
            return Sse.Add(left, right);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> Subtract(
            Vector128<float> left,
            Vector128<float> right)
        {
            return Sse.Subtract(left, right);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> Multiply(
            Vector128<float> left,
            Vector128<float> right)
        {
            return Sse.Multiply(left, right);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> Min(
            Vector128<float> left,
            Vector128<float> right)
        {
            return Sse.Min(left, right);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> Max(
            Vector128<float> left,
            Vector128<float> right)
        {
            return Sse.Max(left, right);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<T> And<T>(
            Vector128<T> left,
            Vector128<T> right)
            where T : struct
        {
            return Sse2.And(left.AsByte(), right.AsByte()).As<byte, T>();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<T> Or<T>(
            Vector128<T> left,
            Vector128<T> right)
            where T : struct
        {
            return Sse2.Or(left.AsByte(), right.AsByte()).As<byte, T>();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<ushort> ShiftLeft(
            Vector128<ushort> value,
            byte shiftCount)
        {
            return Sse2.ShiftLeftLogical(value, shiftCount);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<uint> ShiftLeft(
            Vector128<uint> value,
            byte shiftCount)
        {
            return Sse2.ShiftLeftLogical(value, shiftCount);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<ushort> WidenLower(Vector128<byte> value)
        {
            return Sse2.UnpackLow(value, Vector128<byte>.Zero).AsUInt16();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<int> WidenLower(Vector128<short> value)
        {
            return Sse2.ShiftRightArithmetic(Sse2.UnpackLow(value, value).AsInt32(), 16);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<int> WidenUpper(Vector128<short> value)
        {
            return Sse2.ShiftRightArithmetic(Sse2.UnpackHigh(value, value).AsInt32(), 16);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<uint> WidenLower(Vector128<ushort> value)
        {
            return Sse2.UnpackLow(value, Vector128<ushort>.Zero).AsUInt32();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<uint> WidenUpper(Vector128<ushort> value)
        {
            return Sse2.UnpackHigh(value, Vector128<ushort>.Zero).AsUInt32();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> ConvertToSingle(Vector128<int> value)
        {
            return Sse2.ConvertToVector128Single(value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<int> ConvertToInt32(Vector128<float> value)
        {
            return Sse2.ConvertToVector128Int32WithTruncation(value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<short> Narrow(
            Vector128<int> lower,
            Vector128<int> upper)
        {
            var lowerTruncated = Sse2.ShiftRightArithmetic(Sse2.ShiftLeftLogical(lower, 16), 16);
            var upperTruncated = Sse2.ShiftRightArithmetic(Sse2.ShiftLeftLogical(upper, 16), 16);

            return Sse2.PackSignedSaturate(lowerTruncated, upperTruncated);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<byte> Narrow(
            Vector128<ushort> lower,
            Vector128<ushort> upper)
        {
            var lowByteMask = Vector128.Create((ushort)0x00FF);

            return Sse2.PackUnsignedSaturate(Sse2.And(lower, lowByteMask).AsInt16(), Sse2.And(upper, lowByteMask).AsInt16());
        }
    }
#endif
}