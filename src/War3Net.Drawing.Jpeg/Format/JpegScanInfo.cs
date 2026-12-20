namespace War3Net.Drawing.Jpeg.Format
{
    internal sealed class JpegScanInfo
    {
        private JpegScanInfo(JpegScanComponent[] components)
        {
            Components = components;
        }

        public JpegScanComponent[] Components { get; }

        public int ComponentCount => Components.Length;

        public static JpegScanInfo Parse(
            ReadOnlySpan<byte> payload,
            JpegFrameInfo frame)
        {
            if (payload.Length < 1)
            {
                throw new InvalidDataException("SOS segment is too short.");
            }

            int componentCount = payload[0];
            if (componentCount < 1 ||
                componentCount > JpegLimits.ComponentCount)
            {
                throw new InvalidDataException($"SOS component count must be 1 to 4, but was {componentCount}.");
            }

            if (payload.Length < 1 + (2 * componentCount) + 3)
            {
                throw new InvalidDataException("SOS segment is too short for its component count.");
            }

            var components = new JpegScanComponent[componentCount];
            for (var i = 0; i < componentCount; i++)
            {
                var offset = 1 + (2 * i);
                var componentId = payload[offset];
                var tables = payload[offset + 1];

                var frameComponentIndex = frame.GetComponentIndex(componentId);
                if (frameComponentIndex < 0)
                {
                    throw new InvalidDataException($"SOS references component id {componentId}, which is not defined in the frame header.");
                }

                for (var previous = 0; previous < i; previous++)
                {
                    if (components[previous].FrameComponentIndex == frameComponentIndex)
                    {
                        throw new InvalidDataException($"SOS references component id {componentId} more than once.");
                    }
                }

                var dcTableId = tables >> 4;
                var acTableId = tables & 0x0F;
                if (dcTableId >= JpegLimits.TableCount || acTableId >= JpegLimits.TableCount)
                {
                    throw new InvalidDataException($"Invalid entropy coding table ids for component id {componentId}.");
                }

                components[i] = new JpegScanComponent(frameComponentIndex, dcTableId, acTableId);
            }

            var spectralStart = payload[1 + (2 * componentCount)];
            var spectralEnd = payload[2 + (2 * componentCount)];
            var approximation = payload[3 + (2 * componentCount)];

            if (spectralStart != 0 || spectralEnd != 63 || approximation != 0)
            {
                throw new NotSupportedException("JPEG scans with progressive spectral selection or successive approximation are not supported.");
            }

            return new JpegScanInfo(components);
        }
    }
}