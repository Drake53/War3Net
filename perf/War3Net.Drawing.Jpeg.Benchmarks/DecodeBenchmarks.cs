namespace War3Net.Drawing.Jpeg.Benchmarks
{
    [MemoryDiagnoser]
    public class DecodeBenchmarks
    {
        private readonly Dictionary<string, byte[]> _jpegFiles = new();

        private byte[] _jpeg = Array.Empty<byte>();

        [Params("Village512", "Map256", "Color128", "Color16")]
        public string Image { get; set; } = string.Empty;

        [GlobalSetup]
        public void Setup()
        {
            var village = File.ReadAllBytes(BenchmarkHelpers.GetTestDataPath(Path.Combine("Blp", "VillageFallStonePath.blp")));
            var map = File.ReadAllBytes(BenchmarkHelpers.GetTestDataPath(Path.Combine("Blp", "map101.blp")));
            var color = File.ReadAllBytes(BenchmarkHelpers.GetTestDataPath(Path.Combine("Blp", "colorJpg75Mip8Blp1.blp")));

            _jpegFiles["Village512"] = BenchmarkHelpers.ExtractMipmapJpeg(village, 0);
            _jpegFiles["Map256"] = BenchmarkHelpers.ExtractMipmapJpeg(map, 0);
            _jpegFiles["Color128"] = BenchmarkHelpers.ExtractMipmapJpeg(color, 0);
            _jpegFiles["Color16"] = BenchmarkHelpers.ExtractMipmapJpeg(color, 3);

            _jpeg = _jpegFiles[Image];
        }

        [Benchmark(Baseline = true)]
        public byte[] JpegLibrary_Decode()
        {
            var decoder = new JpegLibrary.JpegDecoder();
            decoder.SetInput(_jpeg);
            decoder.Identify();

            var output = new byte[decoder.Width * decoder.Height * decoder.NumberOfComponents];
            decoder.SetOutputWriter(new RawBlockWriter(output, decoder.Width, decoder.Height, decoder.NumberOfComponents));
            decoder.Decode();
            return output;
        }

        [Benchmark]
        public byte[] War3Net_Decode()
        {
            return new JpegDecoder(_jpeg).Decode();
        }

        [Benchmark]
        public byte[] War3Net_Decode_Vector128()
        {
            SimdSupport.MaximumWidth = SimdWidth.Vector128;
            try
            {
                return new JpegDecoder(_jpeg).Decode();
            }
            finally
            {
                SimdSupport.MaximumWidth = SimdWidth.Vector256;
            }
        }

        [Benchmark]
        public byte[] War3Net_Decode_Scalar()
        {
            SimdSupport.MaximumWidth = SimdWidth.Scalar;
            try
            {
                return new JpegDecoder(_jpeg).Decode();
            }
            finally
            {
                SimdSupport.MaximumWidth = SimdWidth.Vector256;
            }
        }

#if WINDOWS
        [Benchmark]
        public byte[] Wpf_Decode()
        {
            var decoder = new System.Windows.Media.Imaging.JpegBitmapDecoder(
                new MemoryStream(_jpeg),
                System.Windows.Media.Imaging.BitmapCreateOptions.PreservePixelFormat,
                System.Windows.Media.Imaging.BitmapCacheOption.Default);

            var bitmap = decoder.Frames[0];
            var bytesPerPixel = (bitmap.Format.BitsPerPixel + 7) / 8;
            var stride = bitmap.PixelWidth * bytesPerPixel;

            var pixelData = new byte[stride * bitmap.PixelHeight];
            bitmap.CopyPixels(pixelData, stride, 0);

            for (var i = 0; i < pixelData.Length; i++)
            {
                pixelData[i] = (byte)(255 - pixelData[i]);
            }

            return pixelData;
        }
#endif
    }
}