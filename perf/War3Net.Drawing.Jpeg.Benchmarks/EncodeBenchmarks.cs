namespace War3Net.Drawing.Jpeg.Benchmarks
{
    [MemoryDiagnoser]
    public class EncodeBenchmarks
    {
        private const int Quality = 85;

        private byte[] _pixels = Array.Empty<byte>();
        private int _width;
        private int _height;

        [Params("Village512", "Map256", "Color128")]
        public string Image { get; set; } = string.Empty;

        [GlobalSetup]
        public void Setup()
        {
            var blpName = Image switch
            {
                "Village512" => "VillageFallStonePath.blp",
                "Map256" => "map101.blp",
                _ => "colorJpg75Mip8Blp1.blp",
            };

            var blp = File.ReadAllBytes(BenchmarkHelpers.GetTestDataPath(Path.Combine("Blp", blpName)));
            var decoder = new JpegDecoder(BenchmarkHelpers.ExtractMipmapJpeg(blp, 0));

            _pixels = decoder.Decode();
            _width = decoder.Width;
            _height = decoder.Height;
        }

        [Benchmark(Baseline = true)]
        public byte[] War3Net_Encode()
        {
            var encoder = new JpegEncoder(new JpegEncoderOptions { Quality = Quality });
            return encoder.Encode(_pixels, _width, _height, 4);
        }

        [Benchmark]
        public byte[] War3Net_Encode_Vector128()
        {
            SimdSupport.MaximumWidth = SimdWidth.Vector128;
            try
            {
                var encoder = new JpegEncoder(new JpegEncoderOptions { Quality = Quality });
                return encoder.Encode(_pixels, _width, _height, 4);
            }
            finally
            {
                SimdSupport.MaximumWidth = SimdWidth.Vector256;
            }
        }

        [Benchmark]
        public byte[] War3Net_Encode_Scalar()
        {
            SimdSupport.MaximumWidth = SimdWidth.Scalar;
            try
            {
                var encoder = new JpegEncoder(new JpegEncoderOptions { Quality = Quality });
                return encoder.Encode(_pixels, _width, _height, 4);
            }
            finally
            {
                SimdSupport.MaximumWidth = SimdWidth.Vector256;
            }
        }
    }
}