namespace War3Net.Drawing.Jpeg
{
    internal static partial class Vector128Operations
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector128<T> Load<T>(
            ref T source,
            nuint elementOffset)
            where T : struct
        {
            return Unsafe.ReadUnaligned<Vector128<T>>(ref Unsafe.As<T, byte>(ref Unsafe.Add(ref source, elementOffset)));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Store<T>(
            Vector128<T> value,
            ref T destination,
            nuint elementOffset)
            where T : struct
        {
            Unsafe.WriteUnaligned(ref Unsafe.As<T, byte>(ref Unsafe.Add(ref destination, elementOffset)), value);
        }
    }
}