namespace War3Net.Drawing.Jpeg.Benchmarks
{
    internal sealed class RawBlockWriter : JpegLibrary.JpegBlockOutputWriter
    {
        private readonly byte[] _output;
        private readonly int _width;
        private readonly int _height;
        private readonly int _componentCount;

        public RawBlockWriter(
            byte[] output,
            int width,
            int height,
            int componentCount)
        {
            _output = output;
            _width = width;
            _height = height;
            _componentCount = componentCount;
        }

        public override void WriteBlock(
            ref short blockRef,
            int componentIndex,
            int x,
            int y)
        {
            if (x >= _width || y >= _height)
            {
                return;
            }

            var writeWidth = Math.Min(_width - x, 8);
            var writeHeight = Math.Min(_height - y, 8);

            for (var row = 0; row < writeHeight; row++)
            {
                for (var column = 0; column < writeWidth; column++)
                {
                    var value = Unsafe.Add(ref blockRef, (row * 8) + column);
                    value = Math.Clamp(value, (short)0, (short)255);
                    _output[((((y + row) * _width) + x + column) * _componentCount) + componentIndex] = (byte)value;
                }
            }
        }
    }
}