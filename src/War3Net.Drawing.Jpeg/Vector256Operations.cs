namespace War3Net.Drawing.Jpeg
{
    internal static class Vector256Operations
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector256<T> Load<T>(
            ref T source,
            nuint elementOffset)
            where T : struct
        {
            return Unsafe.ReadUnaligned<Vector256<T>>(ref Unsafe.As<T, byte>(ref Unsafe.Add(ref source, elementOffset)));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Store<T>(
            Vector256<T> value,
            ref T destination,
            nuint elementOffset)
            where T : struct
        {
            Unsafe.WriteUnaligned(ref Unsafe.As<T, byte>(ref Unsafe.Add(ref destination, elementOffset)), value);
        }
    }
}