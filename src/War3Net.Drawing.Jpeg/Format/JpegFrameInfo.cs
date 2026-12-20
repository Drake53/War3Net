namespace War3Net.Drawing.Jpeg.Format
{
    internal sealed class JpegFrameInfo
    {
        private JpegFrameInfo(
            int width,
            int height,
            JpegFrameComponent[] components)
        {
            Width = width;
            Height = height;
            Components = components;
        }

        public int Width { get; }

        public int Height { get; }

        public JpegFrameComponent[] Components { get; }

        public int ComponentCount => Components.Length;

        public int HorizontalSamplingFactor => Components[0].HorizontalSamplingFactor;

        public int VerticalSamplingFactor => Components[0].VerticalSamplingFactor;

        public static JpegFrameInfo Parse(ReadOnlySpan<byte> payload)
        {
            if (payload.Length < 6)
            {
                throw new InvalidDataException("SOF segment is too short.");
            }

            var precision = payload[0];
            int height = BinaryPrimitives.ReadUInt16BigEndian(payload[1..]);
            int width = BinaryPrimitives.ReadUInt16BigEndian(payload[3..]);
            int componentCount = payload[5];

            if (precision != 8)
            {
                throw new NotSupportedException($"JPEG precision must be 8 bits, but was {precision}.");
            }

            if (height == 0)
            {
                throw new NotSupportedException("JPEG files with DNL-deferred height are not supported.");
            }

            if (width == 0)
            {
                throw new InvalidDataException("JPEG width must not be zero.");
            }

            if (componentCount < 1 ||
                componentCount > JpegLimits.ComponentCount)
            {
                throw new NotSupportedException($"JPEG files must have 1 to 4 components, but found {componentCount}.");
            }

            if (payload.Length < 6 + (3 * componentCount))
            {
                throw new InvalidDataException("SOF segment is too short for its component count.");
            }

            var components = new JpegFrameComponent[componentCount];
            for (var i = 0; i < componentCount; i++)
            {
                var offset = 6 + (3 * i);
                var id = payload[offset];
                var sampling = payload[offset + 1];
                var quantizationTableId = payload[offset + 2];

                var horizontal = sampling >> 4;
                var vertical = sampling & 0x0F;

                if (horizontal < 1 ||
                    horizontal > 4 ||
                    vertical < 1 ||
                    vertical > 4)
                {
                    throw new InvalidDataException($"Invalid sampling factors {horizontal}x{vertical} for component {id}.");
                }

                if (quantizationTableId >= JpegLimits.TableCount)
                {
                    throw new InvalidDataException($"Invalid quantization table id {quantizationTableId} for component {id}.");
                }

                for (var previous = 0; previous < i; previous++)
                {
                    if (components[previous].Id == id)
                    {
                        throw new InvalidDataException($"The frame header defines component id {id} more than once.");
                    }
                }

                components[i] = new JpegFrameComponent(id, horizontal, vertical, quantizationTableId);
            }

            var horizontalSamplingFactor = components[0].HorizontalSamplingFactor;
            var verticalSamplingFactor = components[0].VerticalSamplingFactor;
            for (var i = 1; i < componentCount; i++)
            {
                if (components[i].HorizontalSamplingFactor != horizontalSamplingFactor || components[i].VerticalSamplingFactor != verticalSamplingFactor)
                {
                    throw new NotSupportedException("JPEG files with non-uniform component sampling factors (chroma subsampling) are not supported.");
                }
            }

            if (horizontalSamplingFactor > 2 || verticalSamplingFactor > 2)
            {
                throw new NotSupportedException($"JPEG files with uniform sampling factors greater than 2 are not supported (found {horizontalSamplingFactor}x{verticalSamplingFactor}).");
            }

            if ((long)width * height * componentCount > int.MaxValue)
            {
                throw new InvalidDataException($"JPEG dimensions {width}x{height} with {componentCount} components exceed the supported output size.");
            }

            return new JpegFrameInfo(width, height, components);
        }

        public int GetComponentIndex(byte componentId)
        {
            for (var i = 0; i < Components.Length; i++)
            {
                if (Components[i].Id == componentId)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}