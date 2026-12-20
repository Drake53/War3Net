namespace War3Net.Drawing.Jpeg.Dct
{
    internal static partial class FloatDct
    {
        private const float C1414 = 1.414213562f;
        private const float C1847 = 1.847759065f;
        private const float C1082 = 1.082392200f;
        private const float C2613 = 2.613125930f;
        private const float C0707 = 0.707106781f;
        private const float C0382 = 0.382683433f;
        private const float C0541 = 0.541196100f;
        private const float C1306 = 1.306562965f;

        public static void InverseTransform(Span<float> block)
        {
            if (SimdSupport.UseVector256)
            {
                InverseTransformVector256(block);
                return;
            }

            if (SimdSupport.UseVector128)
            {
                InverseTransformVector128(block);
                return;
            }

            InverseTransformScalar(block);
        }

        public static void ForwardTransform(Span<float> block)
        {
            if (SimdSupport.UseVector128)
            {
                ForwardTransformVector128(block);
                return;
            }

            ForwardTransformScalar(block);
        }

        internal static void InverseTransformScalar(Span<float> block)
        {
            for (var i = 0; i < 8; i++)
            {
                InverseTransform1D(block[i..], 8);
            }

            for (var i = 0; i < 8; i++)
            {
                InverseTransform1D(block[(i * 8)..], 1);
            }
        }

        internal static void ForwardTransformScalar(Span<float> block)
        {
            for (var i = 0; i < 8; i++)
            {
                ForwardTransform1D(block[(i * 8)..], 1);
            }

            for (var i = 0; i < 8; i++)
            {
                ForwardTransform1D(block[i..], 8);
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void InverseTransform1D(Span<float> data, int stride)
        {
            var tmp0 = data[0];
            var tmp1 = data[2 * stride];
            var tmp2 = data[4 * stride];
            var tmp3 = data[6 * stride];

            var tmp10 = tmp0 + tmp2;
            var tmp11 = tmp0 - tmp2;

            var tmp13 = tmp1 + tmp3;
            var tmp12 = ((tmp1 - tmp3) * C1414) - tmp13;

            tmp0 = tmp10 + tmp13;
            tmp3 = tmp10 - tmp13;
            tmp1 = tmp11 + tmp12;
            tmp2 = tmp11 - tmp12;

            var tmp4 = data[stride];
            var tmp5 = data[3 * stride];
            var tmp6 = data[5 * stride];
            var tmp7 = data[7 * stride];

            var z13 = tmp6 + tmp5;
            var z10 = tmp6 - tmp5;
            var z11 = tmp4 + tmp7;
            var z12 = tmp4 - tmp7;

            tmp7 = z11 + z13;
            tmp11 = (z11 - z13) * C1414;

            var z5 = (z10 + z12) * C1847;
            tmp10 = z5 - (z12 * C1082);
            tmp12 = z5 - (z10 * C2613);

            tmp6 = tmp12 - tmp7;
            tmp5 = tmp11 - tmp6;
            tmp4 = tmp10 - tmp5;

            data[0] = tmp0 + tmp7;
            data[7 * stride] = tmp0 - tmp7;
            data[stride] = tmp1 + tmp6;
            data[6 * stride] = tmp1 - tmp6;
            data[2 * stride] = tmp2 + tmp5;
            data[5 * stride] = tmp2 - tmp5;
            data[3 * stride] = tmp3 + tmp4;
            data[4 * stride] = tmp3 - tmp4;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void ForwardTransform1D(Span<float> data, int stride)
        {
            var tmp0 = data[0] + data[7 * stride];
            var tmp7 = data[0] - data[7 * stride];
            var tmp1 = data[stride] + data[6 * stride];
            var tmp6 = data[stride] - data[6 * stride];
            var tmp2 = data[2 * stride] + data[5 * stride];
            var tmp5 = data[2 * stride] - data[5 * stride];
            var tmp3 = data[3 * stride] + data[4 * stride];
            var tmp4 = data[3 * stride] - data[4 * stride];

            var tmp10 = tmp0 + tmp3;
            var tmp13 = tmp0 - tmp3;
            var tmp11 = tmp1 + tmp2;
            var tmp12 = tmp1 - tmp2;

            data[0] = tmp10 + tmp11;
            data[4 * stride] = tmp10 - tmp11;

            var z1 = (tmp12 + tmp13) * C0707;
            data[2 * stride] = tmp13 + z1;
            data[6 * stride] = tmp13 - z1;

            tmp10 = tmp4 + tmp5;
            tmp11 = tmp5 + tmp6;
            tmp12 = tmp6 + tmp7;

            var z5 = (tmp10 - tmp12) * C0382;
            var z2 = (C0541 * tmp10) + z5;
            var z4 = (C1306 * tmp12) + z5;
            var z3 = tmp11 * C0707;

            var z11 = tmp7 + z3;
            var z13 = tmp7 - z3;

            data[5 * stride] = z13 + z2;
            data[3 * stride] = z13 - z2;
            data[stride] = z11 + z4;
            data[7 * stride] = z11 - z4;
        }
    }
}