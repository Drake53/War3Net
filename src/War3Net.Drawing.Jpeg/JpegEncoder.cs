using War3Net.Drawing.Jpeg.Encoding;

namespace War3Net.Drawing.Jpeg
{
    /// <summary>Encodes interleaved component samples as a JPEG file.</summary>
    public sealed class JpegEncoder
    {
        private readonly int _restartInterval;
        private readonly ushort[] _quantizationTable;
        private readonly float[] _reciprocalTable;
        private readonly HuffmanEncodingTable _dcTable;
        private readonly HuffmanEncodingTable _acTable;

        /// <summary>Initializes a new instance of the <see cref="JpegEncoder"/> class.</summary>
        /// <param name="options">The encoding options, or <see langword="null"/> to use defaults.</param>
        public JpegEncoder(JpegEncoderOptions? options = null)
        {
            options ??= new JpegEncoderOptions();

            if (options.Quality < 1 ||
                options.Quality > 100)
            {
                throw new ArgumentException("The quality must be between 1 and 100.", nameof(options));
            }

            if (options.RestartInterval < 0 ||
                options.RestartInterval > JpegLimits.RestartInterval)
            {
                throw new ArgumentException("The restart interval must be between 0 and 65535.", nameof(options));
            }

            _restartInterval = options.RestartInterval;
            _quantizationTable = new ushort[64];

            if (options.QuantizationTable is null)
            {
                JpegStandardQuantizationTables.ScaleByQuality(JpegStandardQuantizationTables.Luminance, options.Quality, _quantizationTable);
            }
            else
            {
                if (options.QuantizationTable.Length != 64)
                {
                    throw new ArgumentException("The quantization table must have 64 elements.", nameof(options));
                }

                if (Array.Exists(options.QuantizationTable, static value => value < 1 || value > 255))
                {
                    throw new ArgumentException("The quantization table values must be between 1 and 255.", nameof(options));
                }

                options.QuantizationTable.CopyTo(_quantizationTable, 0);
            }

            _reciprocalTable = BlockOps.BuildQuantizationReciprocalTable(_quantizationTable);
            _dcTable = HuffmanEncodingTable.Build(JpegStandardHuffmanTables.LuminanceDc);
            _acTable = HuffmanEncodingTable.Build(JpegStandardHuffmanTables.LuminanceAc);
        }

        /// <summary>Encodes the given samples and returns the complete JPEG file.</summary>
        /// <param name="pixels">Interleaved samples, <c>width * height * componentCount</c> bytes.</param>
        /// <param name="width">The image width in pixels (1-65535).</param>
        /// <param name="height">The image height in pixels (1-65535).</param>
        /// <param name="componentCount">The number of components (1-4).</param>
        public byte[] Encode(
            ReadOnlySpan<byte> pixels,
            int width,
            int height,
            int componentCount)
        {
            ValidateArguments(pixels, width, height, componentCount);

            using var output = CreateBufferWriter(pixels.Length);
            EncodeCore(output, pixels, width, height, componentCount);
            return output.ToArray();
        }

        /// <summary>Encodes the given samples, writing the complete JPEG file to <paramref name="output"/>.</summary>
        /// <param name="output">The destination for the JPEG file.</param>
        /// <param name="pixels">Interleaved samples, <c>width * height * componentCount</c> bytes.</param>
        /// <param name="width">The image width in pixels (1-65535).</param>
        /// <param name="height">The image height in pixels (1-65535).</param>
        /// <param name="componentCount">The number of components (1-4).</param>
        public void Encode(
            IBufferWriter<byte> output,
            ReadOnlySpan<byte> pixels,
            int width,
            int height,
            int componentCount)
        {
            ValidateArguments(pixels, width, height, componentCount);

            using var buffer = CreateBufferWriter(pixels.Length);
            EncodeCore(buffer, pixels, width, height, componentCount);

            var written = buffer.WrittenSpan;
            written.CopyTo(output.GetSpan(written.Length));
            output.Advance(written.Length);
        }

        private static void ValidateArguments(
            ReadOnlySpan<byte> pixels,
            int width,
            int height,
            int componentCount)
        {
            if (width < 1 ||
                width > JpegLimits.Dimension)
            {
                throw new ArgumentOutOfRangeException(nameof(width), "The width must be between 1 and 65535.");
            }

            if (height < 1 ||
                height > JpegLimits.Dimension)
            {
                throw new ArgumentOutOfRangeException(nameof(height), "The height must be between 1 and 65535.");
            }

            if (componentCount < 1 ||
                componentCount > JpegLimits.ComponentCount)
            {
                throw new ArgumentOutOfRangeException(nameof(componentCount), "The component count must be between 1 and 4.");
            }

            var expectedLength = (long)width * height * componentCount;
            if (pixels.Length != expectedLength)
            {
                throw new ArgumentException($"The pixel data must contain exactly width * height * componentCount ({expectedLength}) bytes.", nameof(pixels));
            }
        }

        private static PooledBufferWriter CreateBufferWriter(int pixelDataLength)
        {
            return new PooledBufferWriter(1024 + (pixelDataLength / 4));
        }

        private void EncodeCore(
            PooledBufferWriter output,
            ReadOnlySpan<byte> pixels,
            int width,
            int height,
            int componentCount)
        {
            JpegHeaderWriter.WriteStartOfImage(output);
            JpegHeaderWriter.WriteQuantizationTable(output, _quantizationTable);
            JpegHeaderWriter.WriteFrameHeader(output, width, height, componentCount);
            JpegHeaderWriter.WriteHuffmanTables(output, JpegStandardHuffmanTables.LuminanceDc, JpegStandardHuffmanTables.LuminanceAc);

            if (_restartInterval > 0)
            {
                JpegHeaderWriter.WriteRestartInterval(output, _restartInterval);
            }

            JpegHeaderWriter.WriteScanHeader(output, componentCount);
            JpegScanEncoder.EncodeScan(output, pixels, width, height, componentCount, _reciprocalTable, _dcTable, _acTable, _restartInterval);
            JpegHeaderWriter.WriteEndOfImage(output);
        }
    }
}