namespace War3Net.Drawing.Jpeg.Huffman
{
    internal sealed class HuffmanDecodingTable
    {
        private const int LookaheadBits = 8;

        private readonly ushort[] _lookahead;
        private readonly int[] _maxCode;
        private readonly int[] _valueOffset;
        private readonly byte[] _values;

        private HuffmanDecodingTable(
            ushort[] lookahead,
            int[] maxCode,
            int[] valueOffset,
            byte[] values)
        {
            _lookahead = lookahead;
            _maxCode = maxCode;
            _valueOffset = valueOffset;
            _values = values;
        }

        public static HuffmanDecodingTable Build(JpegHuffmanTableSpec spec)
        {
            var counts = spec.CodeLengthCounts;
            var values = spec.Values;

            Span<byte> codeSizes = stackalloc byte[JpegLimits.SymbolCount + 1];
            Span<int> codes = stackalloc int[JpegLimits.SymbolCount + 1];

            var total = 0;
            for (var length = 1; length <= JpegLimits.CodeLength; length++)
            {
                for (var i = 0; i < counts[length - 1]; i++)
                {
                    codeSizes[total++] = (byte)length;
                }
            }

            if (total != values.Length)
            {
                throw new InvalidDataException("Huffman table value count does not match its code length counts.");
            }

            var code = 0;
            var codeIndex = 0;
            for (var length = 1; length <= JpegLimits.CodeLength; length++)
            {
                while (codeIndex < total && codeSizes[codeIndex] == length)
                {
                    codes[codeIndex++] = code++;
                }

                if (code > (1 << length))
                {
                    throw new InvalidDataException("Huffman table contains an invalid code assignment.");
                }

                code <<= 1;
            }

            var maxCode = new int[JpegLimits.CodeLength + 2];
            var valueOffset = new int[JpegLimits.CodeLength + 2];
            codeIndex = 0;
            var previousBound = 0;
            for (var length = 1; length <= JpegLimits.CodeLength; length++)
            {
                if (counts[length - 1] > 0)
                {
                    valueOffset[length] = codeIndex - (codes[codeIndex] & 0xFFFF);
                    codeIndex += counts[length - 1];
                    previousBound = (codes[codeIndex - 1] + 1) << (JpegLimits.CodeLength - length);
                }

                maxCode[length] = previousBound;
            }

            maxCode[JpegLimits.CodeLength + 1] = int.MaxValue;

            var lookahead = new ushort[1 << LookaheadBits];
            for (var i = 0; i < total; i++)
            {
                int length = codeSizes[i];
                if (length > LookaheadBits)
                {
                    break;
                }

                var baseIndex = codes[i] << (LookaheadBits - length);
                var entry = (ushort)((length << 8) | values[i]);
                for (var j = 0; j < (1 << (LookaheadBits - length)); j++)
                {
                    lookahead[baseIndex + j] = entry;
                }
            }

            return new HuffmanDecodingTable(lookahead, maxCode, valueOffset, values);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int DecodeSymbol(ref JpegBitReader reader)
        {
            var entry = Lookup(reader.BitBuffer);
            reader.Consume(entry >> 8);
            return entry & 0xFF;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Lookup(ulong bitBuffer)
        {
            var entry = _lookahead[(int)(bitBuffer >> (64 - LookaheadBits))];
            return entry != 0 ? entry : LookupSlow((int)(bitBuffer >> (64 - JpegLimits.CodeLength)));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int LookupSlow(int code)
        {
            var length = LookaheadBits + 1;
            while (code >= _maxCode[length])
            {
                length++;
            }

            if (length > JpegLimits.CodeLength)
            {
                throw new InvalidDataException("The scan data contains a bit sequence that is not a valid huffman code.");
            }

            return (length << 8) | _values[_valueOffset[length] + (code >> (JpegLimits.CodeLength - length))];
        }
    }
}