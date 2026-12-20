namespace War3Net.Drawing.Jpeg
{
    /// <summary>Options for <see cref="JpegEncoder"/>.</summary>
    public sealed class JpegEncoderOptions
    {
        /// <summary>
        /// Gets or sets the libjpeg-style quality factor (1-100) used to scale the standard quantization tables.
        /// The default is 85.
        /// </summary>
        public int Quality { get; set; } = 85;

        /// <summary>
        /// Gets or sets the restart interval in MCUs, or 0 (the default) to encode without restart markers.
        /// </summary>
        public int RestartInterval { get; set; }

        /// <summary>
        /// Gets or sets a custom quantization table (64 elements of 1-255, natural order) shared by all components,
        /// used instead of the quality-scaled standard luminance table.
        /// </summary>
        public ushort[]? QuantizationTable { get; set; }
    }
}