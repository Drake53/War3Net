namespace War3Net.Drawing.Jpeg.IO
{
    internal ref struct JpegBitReader
    {
        private const ulong Low7Bytes = 0x0101010101010101UL;
        private const ulong High8Bits = 0x8080808080808080UL;

        private readonly ReadOnlySpan<byte> _data;
        private int _position;
        private ulong _bitBuffer;
        private int _bitCount;
        private byte _pendingMarker;

        public JpegBitReader(ReadOnlySpan<byte> data, int start)
        {
            _data = data;
            _position = start;
            _bitBuffer = 0;
            _bitCount = 0;
            _pendingMarker = 0;
        }

        public readonly byte PendingMarker => _pendingMarker;

        public readonly bool IsTruncated => _bitCount < 0;

        public readonly int ResumePosition => _position;

        public readonly ulong BitBuffer => _bitBuffer;

        public readonly int BitCount => _bitCount;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Refill()
        {
            Refill(ref _bitBuffer, ref _bitCount);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Refill(ref ulong bitBuffer, ref int bitCount)
        {
            if (bitCount > 56)
            {
                return;
            }

            var position = _position;
            if (_pendingMarker == 0 && (uint)position + 8 <= (uint)_data.Length)
            {
                var chunk = BinaryPrimitives.ReadUInt64BigEndian(_data[position..]);

                var inverted = ~chunk;
                if (((inverted - Low7Bytes) & ~inverted & High8Bits) == 0)
                {
                    bitBuffer |= chunk >> bitCount;
                    _position = position + ((63 - bitCount) >> 3);
                    bitCount |= 56;
                    return;
                }
            }

            _bitBuffer = bitBuffer;
            _bitCount = bitCount;
            RefillSlow();
            bitBuffer = _bitBuffer;
            bitCount = _bitCount;
        }

        public void Store(ulong bitBuffer, int bitCount)
        {
            _bitBuffer = bitBuffer;
            _bitCount = bitCount;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly int Peek(int bits)
        {
            return (int)(_bitBuffer >> (64 - bits));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Consume(int bits)
        {
            _bitCount -= bits;
            _bitBuffer <<= bits;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ReadBits(int bits)
        {
            var value = (int)(_bitBuffer >> (64 - bits));
            Consume(bits);
            return value;
        }

        public bool TryConsumeRestartMarker(int restartIndex)
        {
            if (_bitCount >= 8)
            {
                return false;
            }

            _bitBuffer = 0;
            _bitCount = 0;

            if (_pendingMarker == 0)
            {
                ReadMarker();
            }

            if (_pendingMarker == (byte)JpegMarker.Restart0 + restartIndex)
            {
                _pendingMarker = 0;
                return true;
            }

            return false;
        }

        private void ReadMarker()
        {
            var data = _data;
            var position = _position;
            while (position + 1 < data.Length && data[position] == 0xFF)
            {
                var next = data[position + 1];
                if (next == 0xFF)
                {
                    position++;
                    continue;
                }

                if (next != 0x00)
                {
                    _pendingMarker = next;
                    _position = position + 2;
                }

                return;
            }
        }

        private void RefillSlow()
        {
            var data = _data;
            while (_bitCount <= 56)
            {
                if (_pendingMarker != 0 || _position >= data.Length)
                {
                    break;
                }

                var value = data[_position];
                if (value == 0xFF)
                {
                    if (_position + 1 >= data.Length)
                    {
                        _position++;
                        break;
                    }

                    var next = data[_position + 1];
                    if (next == 0x00)
                    {
                        _bitBuffer |= 0xFFUL << (56 - _bitCount);
                        _bitCount += 8;
                        _position += 2;
                        continue;
                    }

                    if (next == 0xFF)
                    {
                        _position++;
                        continue;
                    }

                    _pendingMarker = next;
                    _position += 2;
                    break;
                }

                _bitBuffer |= (ulong)value << (56 - _bitCount);
                _bitCount += 8;
                _position++;
            }
        }
    }
}