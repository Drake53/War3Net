namespace War3Net.Drawing.Jpeg.IO
{
    internal ref struct JpegBitWriter
    {
        private readonly PooledBufferWriter _output;
        private ulong _bitBuffer;
        private int _bitCount;

        public JpegBitWriter(PooledBufferWriter output)
        {
            _output = output;
            _bitBuffer = 0;
            _bitCount = 0;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteBits(uint bits, int count)
        {
            _bitBuffer = (_bitBuffer << count) | (bits & ((1U << count) - 1));
            _bitCount += count;
            if (_bitCount >= 32)
            {
                FlushWholeBytes();
            }
        }

        public void Flush()
        {
            FlushWholeBytes();
            var remainder = _bitCount;
            if (remainder > 0)
            {
                var padding = 8 - remainder;
                _bitBuffer = (_bitBuffer << padding) | ((1U << padding) - 1);
                _bitCount = 8;
                FlushWholeBytes();
            }
        }

        private void FlushWholeBytes()
        {
            var byteCount = _bitCount >> 3;
            if (byteCount == 0)
            {
                return;
            }

            var span = _output.GetSpan(16);
            var remainder = _bitCount & 7;

            var justified = (_bitBuffer >> remainder) << (64 - (8 * byteCount));
            var inverted = ~justified;
            if (((inverted - 0x0101010101010101UL) & ~inverted & 0x8080808080808080UL) == 0)
            {
                BinaryPrimitives.WriteUInt64BigEndian(span, justified);
                _output.Advance(byteCount);
                _bitCount = remainder;
                return;
            }

            var length = 0;
            while (_bitCount >= 8)
            {
                var value = (byte)(_bitBuffer >> (_bitCount - 8));
                span[length++] = value;
                if (value == 0xFF)
                {
                    span[length++] = 0x00;
                }

                _bitCount -= 8;
            }

            _output.Advance(length);
        }
    }
}