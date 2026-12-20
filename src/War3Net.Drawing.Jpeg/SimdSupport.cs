namespace War3Net.Drawing.Jpeg
{
    internal static class SimdSupport
    {
#if SIMD_TOGGLE_DISABLED
        public const SimdWidth MaximumWidth = SimdWidth.Vector256;
#else
        /// <summary>
        /// Gets or sets the cap on SIMD width, so the scalar, 128-bit, and 256-bit code paths can be compared on the same hardware in tests and benchmarks.
        /// </summary>
        public static SimdWidth MaximumWidth { get; set; } = SimdWidth.Vector256;
#endif

        public static bool UseVector128 => Vector128Operations.IsSupported && MaximumWidth >= SimdWidth.Vector128;

        public static bool UseVector256 => Avx2.IsSupported && MaximumWidth >= SimdWidth.Vector256;
    }
}