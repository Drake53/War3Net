namespace War3Net.Drawing.Jpeg
{
#if NET7_0_OR_GREATER
    internal static partial class Vector128Operations
    {
        public static bool IsSupported => Vector128.IsHardwareAccelerated;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> Add(
            Vector128<float> left,
            Vector128<float> right)
        {
            return left + right;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> Subtract(
            Vector128<float> left,
            Vector128<float> right)
        {
            return left - right;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> Multiply(
            Vector128<float> left,
            Vector128<float> right)
        {
            return left * right;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> Min(
            Vector128<float> left,
            Vector128<float> right)
        {
            return Vector128.Min(left, right);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> Max(
            Vector128<float> left,
            Vector128<float> right)
        {
            return Vector128.Max(left, right);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<T> And<T>(
            Vector128<T> left,
            Vector128<T> right)
            where T : struct
        {
            return left & right;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<T> Or<T>(
            Vector128<T> left,
            Vector128<T> right)
            where T : struct
        {
            return left | right;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<ushort> ShiftLeft(
            Vector128<ushort> value,
            byte shiftCount)
        {
            return Vector128.ShiftLeft(value, shiftCount);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<uint> ShiftLeft(
            Vector128<uint> value,
            byte shiftCount)
        {
            return Vector128.ShiftLeft(value, shiftCount);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<ushort> WidenLower(Vector128<byte> value)
        {
            return Vector128.WidenLower(value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<int> WidenLower(Vector128<short> value)
        {
            return Vector128.WidenLower(value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<int> WidenUpper(Vector128<short> value)
        {
            return Vector128.WidenUpper(value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<uint> WidenLower(Vector128<ushort> value)
        {
            return Vector128.WidenLower(value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<uint> WidenUpper(Vector128<ushort> value)
        {
            return Vector128.WidenUpper(value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<float> ConvertToSingle(Vector128<int> value)
        {
            return Vector128.ConvertToSingle(value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<int> ConvertToInt32(Vector128<float> value)
        {
            return Vector128.ConvertToInt32(value);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<short> Narrow(
            Vector128<int> lower,
            Vector128<int> upper)
        {
            return Vector128.Narrow(lower, upper);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<byte> Narrow(
            Vector128<ushort> lower,
            Vector128<ushort> upper)
        {
            return Vector128.Narrow(lower, upper);
        }
    }
#endif
}