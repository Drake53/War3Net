namespace War3Net.Drawing.Jpeg.Benchmarks
{
    internal sealed class BufferInputReader : JpegLibrary.JpegBlockInputReader
    {
        private readonly int _width;
        private readonly int _height;
        private readonly int _componentCount;
        private readonly byte[] _buffer;

        public BufferInputReader(
            int width,
            int height,
            int componentCount,
            byte[] buffer)
        {
            _width = width;
            _height = height;
            _componentCount = componentCount;
            _buffer = buffer;
        }

        public override int Width => _width;

        public override int Height => _height;

        public override void ReadBlock(
            ref short blockRef,
            int componentIndex,
            int x,
            int y)
        {
            for (var row = 0; row < 8; row++)
            {
                for (var column = 0; column < 8; column++)
                {
                    var pixelX = x + column;
                    var pixelY = y + row;
                    short value = 0;
                    if (pixelX < _width && pixelY < _height)
                    {
                        value = _buffer[(((pixelY * _width) + pixelX) * _componentCount) + componentIndex];
                    }

                    Unsafe.Add(ref blockRef, (row * 8) + column) = value;
                }
            }
        }
    }
}