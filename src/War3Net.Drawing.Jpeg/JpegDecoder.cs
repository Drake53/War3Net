using War3Net.Drawing.Jpeg.Decoding;

namespace War3Net.Drawing.Jpeg
{
    /// <summary>Decodes a JPEG file into interleaved component samples.</summary>
    public sealed class JpegDecoder
    {
        private const int MinimumBitsPerBlock = 2;

        private readonly ReadOnlyMemory<byte> _input;
        private readonly JpegFrameInfo _frame;
        private readonly float[]?[] _dequantizationTables = new float[]?[JpegLimits.TableCount];
        private readonly HuffmanDecodingTable?[] _dcTables = new HuffmanDecodingTable?[JpegLimits.TableCount];
        private readonly HuffmanDecodingTable?[] _acTables = new HuffmanDecodingTable?[JpegLimits.TableCount];
        private readonly int _restartInterval;
        private readonly int _scanPosition;
        private readonly int _outputSize;

        /// <summary>Initializes a new instance of the <see cref="JpegDecoder"/> class.</summary>
        /// <param name="input">The complete JPEG file.</param>
        /// <exception cref="InvalidDataException">The data is not a valid JPEG file.</exception>
        /// <exception cref="NotSupportedException">The JPEG file uses an unsupported feature.</exception>
        public JpegDecoder(ReadOnlyMemory<byte> input)
        {
            var data = input.Span;
            if (data.Length < 2 || data[0] != 0xFF || data[1] != (byte)JpegMarker.StartOfImage)
            {
                throw new InvalidDataException("The data does not start with a JPEG SOI marker.");
            }

            JpegFrameInfo? frame = null;
            var position = 2;
            _scanPosition = data.Length;

            while (TryReadSegment(data, ref position, out var segment))
            {
                if (segment.Marker == (byte)JpegMarker.StartOfScan)
                {
                    if (frame is null)
                    {
                        throw new InvalidDataException("Encountered SOS before a frame header.");
                    }

                    var blockCount = (long)((frame.Width + 7) / 8) * ((frame.Height + 7) / 8) * frame.ComponentCount;
                    if ((long)(data.Length - position) * 8 < blockCount * MinimumBitsPerBlock)
                    {
                        throw new InvalidDataException($"The file is too small to contain a {frame.Width}x{frame.Height} image with {frame.ComponentCount} components.");
                    }

                    _scanPosition = segment.Position;
                    break;
                }

                if (JpegMarkerHelper.IsSupportedStartOfFrameMarker(segment.Marker))
                {
                    if (frame is not null)
                    {
                        throw new InvalidDataException("The file contains multiple frame headers.");
                    }

                    frame = JpegFrameInfo.Parse(segment.Payload);
                    continue;
                }

                ParseTables(segment, _dequantizationTables, _dcTables, _acTables, ref _restartInterval);
            }

            if (frame is null)
            {
                throw new InvalidDataException("The file does not contain a frame header.");
            }

            _input = input;
            _frame = frame;
            _outputSize = frame.Width * frame.Height * frame.ComponentCount;
        }

        /// <summary>Gets the image width in pixels.</summary>
        public int Width => _frame.Width;

        /// <summary>Gets the image height in pixels.</summary>
        public int Height => _frame.Height;

        /// <summary>Gets the number of components.</summary>
        public int ComponentCount => _frame.ComponentCount;

        /// <summary>Decodes the image and returns <c>Width * Height * ComponentCount</c> interleaved samples.</summary>
        public byte[] Decode()
        {
            var destination = new byte[_outputSize];
            DecodeScans(destination);
            return destination;
        }

        /// <summary>Decodes the image into a caller-provided buffer of interleaved samples.</summary>
        /// <param name="destination">A buffer of at least <c>Width * Height * ComponentCount</c> bytes.</param>
        public void Decode(Span<byte> destination)
        {
            if (destination.Length < _outputSize)
            {
                throw new ArgumentException($"The destination buffer must have at least {_outputSize} bytes.", nameof(destination));
            }

            destination = destination[.._outputSize];
            destination.Clear();
            DecodeScans(destination);
        }

        private static bool TryReadSegment(
            ReadOnlySpan<byte> data,
            ref int position,
            out JpegSegment segment)
        {
            while (TryReadMarker(data, ref position, out var marker))
            {
                if (marker == (byte)JpegMarker.EndOfImage)
                {
                    break;
                }

                if (marker == (byte)JpegMarker.StartOfImage ||
                    marker == (byte)JpegMarker.Temporary ||
                    JpegMarkerHelper.IsRestartMarker(marker))
                {
                    continue;
                }

                if (position + 2 > data.Length)
                {
                    throw new InvalidDataException("Unexpected end of data while reading a segment length.");
                }

                int length = BinaryPrimitives.ReadUInt16BigEndian(data[position..]);
                if (length < 2 || position + length > data.Length)
                {
                    throw new InvalidDataException("A segment length exceeds the available data.");
                }

                segment = new JpegSegment(position - 2, marker, data.Slice(position + 2, length - 2));
                position += length;
                return true;
            }

            segment = default;
            return false;
        }

        private static bool TryReadMarker(
            ReadOnlySpan<byte> data,
            ref int position,
            out byte marker)
        {
            while (position + 1 < data.Length)
            {
                var value = data[position + 1];
                if (data[position] != 0xFF || value == 0x00)
                {
                    throw new InvalidDataException($"Expected a marker at position {position}.");
                }

                if (value == 0xFF)
                {
                    position++;
                    continue;
                }

                marker = value;
                position += 2;
                return true;
            }

            marker = 0;
            return false;
        }

        private static bool TryFindNextMarker(
            ReadOnlySpan<byte> data,
            ref int position,
            out byte marker)
        {
            while (position + 1 < data.Length)
            {
                if (data[position] == 0xFF)
                {
                    var value = data[position + 1];
                    if (value == 0xFF)
                    {
                        position++;
                        continue;
                    }

                    if (value == 0x00)
                    {
                        position += 2;
                        continue;
                    }

                    marker = value;
                    position += 2;
                    return true;
                }

                position++;
            }

            marker = 0;
            return false;
        }

        private static void ParseTables(
            JpegSegment segment,
            float[]?[] dequantizationTables,
            HuffmanDecodingTable?[] dcTables,
            HuffmanDecodingTable?[] acTables,
            ref int restartInterval)
        {
            if (JpegMarkerHelper.IsUnsupportedStartOfFrameMarker(segment.Marker))
            {
                throw new NotSupportedException($"JPEG files using {JpegMarkerHelper.GetStartOfFrameDescription(segment.Marker)} coding are not supported; only baseline sequential huffman coding is supported.");
            }

            switch ((JpegMarker)segment.Marker)
            {
                case JpegMarker.DefineQuantizationTable:
                    ParseQuantizationTables(segment.Payload, dequantizationTables);
                    break;

                case JpegMarker.DefineHuffmanTable:
                    ParseHuffmanTables(segment.Payload, dcTables, acTables);
                    break;

                case JpegMarker.DefineRestartInterval:
                    if (segment.Payload.Length < 2)
                    {
                        throw new InvalidDataException("DRI segment is too short.");
                    }

                    restartInterval = BinaryPrimitives.ReadUInt16BigEndian(segment.Payload);
                    break;
            }
        }

        private static void ParseQuantizationTables(
            ReadOnlySpan<byte> payload,
            float[]?[] dequantizationTables)
        {
            var toNatural = ZigZag.ToNatural;
            while (payload.Length > 0)
            {
                var precision = payload[0] >> 4;
                var tableId = payload[0] & 0x0F;

                if (tableId >= JpegLimits.TableCount || precision > 1)
                {
                    throw new InvalidDataException("Invalid DQT table specification.");
                }

                var elementSize = precision == 0 ? 1 : 2;
                if (payload.Length < 1 + (64 * elementSize))
                {
                    throw new InvalidDataException("DQT segment is too short.");
                }

                var table = new ushort[64];
                for (var i = 0; i < 64; i++)
                {
                    var value = precision == 0
                        ? payload[1 + i]
                        : BinaryPrimitives.ReadUInt16BigEndian(payload[(1 + (2 * i))..]);

                    table[toNatural[i]] = value;
                }

                dequantizationTables[tableId] = BlockOps.BuildDequantizationTable(table);
                payload = payload[(1 + (64 * elementSize))..];
            }
        }

        private static void ParseHuffmanTables(
            ReadOnlySpan<byte> payload,
            HuffmanDecodingTable?[] dcTables,
            HuffmanDecodingTable?[] acTables)
        {
            while (payload.Length > 0)
            {
                var definition = JpegHuffmanTableDefinition.Parse(payload);
                var table = HuffmanDecodingTable.Build(definition.Spec);

                if (definition.TableClass == 0)
                {
                    dcTables[definition.TableId] = table;
                }
                else
                {
                    acTables[definition.TableId] = table;
                }

                payload = payload[definition.Length..];
            }
        }

        private void DecodeScans(Span<byte> output)
        {
            var data = _input.Span;
            var dequantizationTables = _dequantizationTables.AsSpan().ToArray();
            var dcTables = _dcTables.AsSpan().ToArray();
            var acTables = _acTables.AsSpan().ToArray();
            var restartInterval = _restartInterval;
            Span<bool> decodedComponents = stackalloc bool[JpegLimits.ComponentCount];
            decodedComponents.Clear();

            var position = _scanPosition;
            while (TryReadSegment(data, ref position, out var segment))
            {
                if (segment.Marker == (byte)JpegMarker.StartOfScan)
                {
                    var scan = JpegScanInfo.Parse(segment.Payload, _frame);
                    foreach (var scanComponent in scan.Components)
                    {
                        if (decodedComponents[scanComponent.FrameComponentIndex])
                        {
                            throw new InvalidDataException($"Component id {_frame.Components[scanComponent.FrameComponentIndex].Id} is coded by more than one scan.");
                        }

                        decodedComponents[scanComponent.FrameComponentIndex] = true;
                    }

                    var reader = new JpegBitReader(data, position);
                    JpegScanDecoder.DecodeScan(ref reader, _frame, scan, dcTables, acTables, dequantizationTables, restartInterval, output);

                    position = reader.ResumePosition;
                    if (reader.PendingMarker != 0 || TryFindNextMarker(data, ref position, out _))
                    {
                        position -= 2;
                    }

                    continue;
                }

                if (JpegMarkerHelper.IsSupportedStartOfFrameMarker(segment.Marker))
                {
                    throw new InvalidDataException("The file contains multiple frame headers.");
                }

                ParseTables(segment, dequantizationTables, dcTables, acTables, ref restartInterval);
            }

            for (var componentIndex = 0; componentIndex < _frame.ComponentCount; componentIndex++)
            {
                if (!decodedComponents[componentIndex])
                {
                    throw new InvalidDataException($"The file does not contain a scan for component id {_frame.Components[componentIndex].Id}.");
                }
            }
        }
    }
}