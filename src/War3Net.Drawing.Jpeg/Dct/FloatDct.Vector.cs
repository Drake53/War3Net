using System.Runtime.Intrinsics.Arm;
using static War3Net.Drawing.Jpeg.Vector128Operations;

namespace War3Net.Drawing.Jpeg.Dct
{
    internal static partial class FloatDct
    {
        private static void InverseTransformVector128(Span<float> block)
        {
            ref var blockRef = ref MemoryMarshal.GetReference(block);

            var l0 = Load(ref blockRef, 0);
            var h0 = Load(ref blockRef, 4);
            var l1 = Load(ref blockRef, 8);
            var h1 = Load(ref blockRef, 12);
            var l2 = Load(ref blockRef, 16);
            var h2 = Load(ref blockRef, 20);
            var l3 = Load(ref blockRef, 24);
            var h3 = Load(ref blockRef, 28);
            var l4 = Load(ref blockRef, 32);
            var h4 = Load(ref blockRef, 36);
            var l5 = Load(ref blockRef, 40);
            var h5 = Load(ref blockRef, 44);
            var l6 = Load(ref blockRef, 48);
            var h6 = Load(ref blockRef, 52);
            var l7 = Load(ref blockRef, 56);
            var h7 = Load(ref blockRef, 60);

            InverseButterfly(ref l0, ref l1, ref l2, ref l3, ref l4, ref l5, ref l6, ref l7);
            InverseButterfly(ref h0, ref h1, ref h2, ref h3, ref h4, ref h5, ref h6, ref h7);

            Transpose8x8(ref l0, ref l1, ref l2, ref l3, ref l4, ref l5, ref l6, ref l7, ref h0, ref h1, ref h2, ref h3, ref h4, ref h5, ref h6, ref h7);

            InverseButterfly(ref l0, ref l1, ref l2, ref l3, ref l4, ref l5, ref l6, ref l7);
            InverseButterfly(ref h0, ref h1, ref h2, ref h3, ref h4, ref h5, ref h6, ref h7);

            Transpose8x8(ref l0, ref l1, ref l2, ref l3, ref l4, ref l5, ref l6, ref l7, ref h0, ref h1, ref h2, ref h3, ref h4, ref h5, ref h6, ref h7);

            Store(l0, ref blockRef, 0);
            Store(h0, ref blockRef, 4);
            Store(l1, ref blockRef, 8);
            Store(h1, ref blockRef, 12);
            Store(l2, ref blockRef, 16);
            Store(h2, ref blockRef, 20);
            Store(l3, ref blockRef, 24);
            Store(h3, ref blockRef, 28);
            Store(l4, ref blockRef, 32);
            Store(h4, ref blockRef, 36);
            Store(l5, ref blockRef, 40);
            Store(h5, ref blockRef, 44);
            Store(l6, ref blockRef, 48);
            Store(h6, ref blockRef, 52);
            Store(l7, ref blockRef, 56);
            Store(h7, ref blockRef, 60);
        }

        private static void InverseTransformVector256(Span<float> block)
        {
            ref var blockRef = ref MemoryMarshal.GetReference(block);

            var r0 = Vector256Operations.Load(ref blockRef, 0);
            var r1 = Vector256Operations.Load(ref blockRef, 8);
            var r2 = Vector256Operations.Load(ref blockRef, 16);
            var r3 = Vector256Operations.Load(ref blockRef, 24);
            var r4 = Vector256Operations.Load(ref blockRef, 32);
            var r5 = Vector256Operations.Load(ref blockRef, 40);
            var r6 = Vector256Operations.Load(ref blockRef, 48);
            var r7 = Vector256Operations.Load(ref blockRef, 56);

            InverseButterfly(ref r0, ref r1, ref r2, ref r3, ref r4, ref r5, ref r6, ref r7);
            Transpose8x8(ref r0, ref r1, ref r2, ref r3, ref r4, ref r5, ref r6, ref r7);
            InverseButterfly(ref r0, ref r1, ref r2, ref r3, ref r4, ref r5, ref r6, ref r7);
            Transpose8x8(ref r0, ref r1, ref r2, ref r3, ref r4, ref r5, ref r6, ref r7);

            Vector256Operations.Store(r0, ref blockRef, 0);
            Vector256Operations.Store(r1, ref blockRef, 8);
            Vector256Operations.Store(r2, ref blockRef, 16);
            Vector256Operations.Store(r3, ref blockRef, 24);
            Vector256Operations.Store(r4, ref blockRef, 32);
            Vector256Operations.Store(r5, ref blockRef, 40);
            Vector256Operations.Store(r6, ref blockRef, 48);
            Vector256Operations.Store(r7, ref blockRef, 56);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void InverseButterfly(
            ref Vector256<float> r0,
            ref Vector256<float> r1,
            ref Vector256<float> r2,
            ref Vector256<float> r3,
            ref Vector256<float> r4,
            ref Vector256<float> r5,
            ref Vector256<float> r6,
            ref Vector256<float> r7)
        {
            var tmp10 = Avx.Add(r0, r4);
            var tmp11 = Avx.Subtract(r0, r4);

            var tmp13 = Avx.Add(r2, r6);
            var tmp12 = Avx.Subtract(Avx.Multiply(Avx.Subtract(r2, r6), Vector256.Create(C1414)), tmp13);

            var tmp0 = Avx.Add(tmp10, tmp13);
            var tmp3 = Avx.Subtract(tmp10, tmp13);
            var tmp1 = Avx.Add(tmp11, tmp12);
            var tmp2 = Avx.Subtract(tmp11, tmp12);

            var z13 = Avx.Add(r5, r3);
            var z10 = Avx.Subtract(r5, r3);
            var z11 = Avx.Add(r1, r7);
            var z12 = Avx.Subtract(r1, r7);

            var tmp7 = Avx.Add(z11, z13);
            var tmp11Odd = Avx.Multiply(Avx.Subtract(z11, z13), Vector256.Create(C1414));

            var z5 = Avx.Multiply(Avx.Add(z10, z12), Vector256.Create(C1847));
            var tmp10Odd = Avx.Subtract(z5, Avx.Multiply(z12, Vector256.Create(C1082)));
            var tmp12Odd = Avx.Subtract(z5, Avx.Multiply(z10, Vector256.Create(C2613)));

            var tmp6 = Avx.Subtract(tmp12Odd, tmp7);
            var tmp5 = Avx.Subtract(tmp11Odd, tmp6);
            var tmp4 = Avx.Subtract(tmp10Odd, tmp5);

            r0 = Avx.Add(tmp0, tmp7);
            r7 = Avx.Subtract(tmp0, tmp7);
            r1 = Avx.Add(tmp1, tmp6);
            r6 = Avx.Subtract(tmp1, tmp6);
            r2 = Avx.Add(tmp2, tmp5);
            r5 = Avx.Subtract(tmp2, tmp5);
            r3 = Avx.Add(tmp3, tmp4);
            r4 = Avx.Subtract(tmp3, tmp4);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void Transpose8x8(
            ref Vector256<float> r0,
            ref Vector256<float> r1,
            ref Vector256<float> r2,
            ref Vector256<float> r3,
            ref Vector256<float> r4,
            ref Vector256<float> r5,
            ref Vector256<float> r6,
            ref Vector256<float> r7)
        {
            const byte LowerPairs = 0x44;
            const byte UpperPairs = 0xEE;
            const byte LowerLanes = 0x20;
            const byte UpperLanes = 0x31;

            var i0 = Avx.UnpackLow(r0, r1);
            var i1 = Avx.UnpackHigh(r0, r1);
            var i2 = Avx.UnpackLow(r2, r3);
            var i3 = Avx.UnpackHigh(r2, r3);
            var i4 = Avx.UnpackLow(r4, r5);
            var i5 = Avx.UnpackHigh(r4, r5);
            var i6 = Avx.UnpackLow(r6, r7);
            var i7 = Avx.UnpackHigh(r6, r7);

            var q0 = Avx.Shuffle(i0, i2, LowerPairs);
            var q1 = Avx.Shuffle(i0, i2, UpperPairs);
            var q2 = Avx.Shuffle(i1, i3, LowerPairs);
            var q3 = Avx.Shuffle(i1, i3, UpperPairs);
            var q4 = Avx.Shuffle(i4, i6, LowerPairs);
            var q5 = Avx.Shuffle(i4, i6, UpperPairs);
            var q6 = Avx.Shuffle(i5, i7, LowerPairs);
            var q7 = Avx.Shuffle(i5, i7, UpperPairs);

            r0 = Avx.Permute2x128(q0, q4, LowerLanes);
            r1 = Avx.Permute2x128(q1, q5, LowerLanes);
            r2 = Avx.Permute2x128(q2, q6, LowerLanes);
            r3 = Avx.Permute2x128(q3, q7, LowerLanes);
            r4 = Avx.Permute2x128(q0, q4, UpperLanes);
            r5 = Avx.Permute2x128(q1, q5, UpperLanes);
            r6 = Avx.Permute2x128(q2, q6, UpperLanes);
            r7 = Avx.Permute2x128(q3, q7, UpperLanes);
        }

        private static void ForwardTransformVector128(Span<float> block)
        {
            ref var blockRef = ref MemoryMarshal.GetReference(block);

            var l0 = Load(ref blockRef, 0);
            var h0 = Load(ref blockRef, 4);
            var l1 = Load(ref blockRef, 8);
            var h1 = Load(ref blockRef, 12);
            var l2 = Load(ref blockRef, 16);
            var h2 = Load(ref blockRef, 20);
            var l3 = Load(ref blockRef, 24);
            var h3 = Load(ref blockRef, 28);
            var l4 = Load(ref blockRef, 32);
            var h4 = Load(ref blockRef, 36);
            var l5 = Load(ref blockRef, 40);
            var h5 = Load(ref blockRef, 44);
            var l6 = Load(ref blockRef, 48);
            var h6 = Load(ref blockRef, 52);
            var l7 = Load(ref blockRef, 56);
            var h7 = Load(ref blockRef, 60);

            Transpose8x8(ref l0, ref l1, ref l2, ref l3, ref l4, ref l5, ref l6, ref l7, ref h0, ref h1, ref h2, ref h3, ref h4, ref h5, ref h6, ref h7);

            ForwardButterfly(ref l0, ref l1, ref l2, ref l3, ref l4, ref l5, ref l6, ref l7);
            ForwardButterfly(ref h0, ref h1, ref h2, ref h3, ref h4, ref h5, ref h6, ref h7);

            Transpose8x8(ref l0, ref l1, ref l2, ref l3, ref l4, ref l5, ref l6, ref l7, ref h0, ref h1, ref h2, ref h3, ref h4, ref h5, ref h6, ref h7);

            ForwardButterfly(ref l0, ref l1, ref l2, ref l3, ref l4, ref l5, ref l6, ref l7);
            ForwardButterfly(ref h0, ref h1, ref h2, ref h3, ref h4, ref h5, ref h6, ref h7);

            Store(l0, ref blockRef, 0);
            Store(h0, ref blockRef, 4);
            Store(l1, ref blockRef, 8);
            Store(h1, ref blockRef, 12);
            Store(l2, ref blockRef, 16);
            Store(h2, ref blockRef, 20);
            Store(l3, ref blockRef, 24);
            Store(h3, ref blockRef, 28);
            Store(l4, ref blockRef, 32);
            Store(h4, ref blockRef, 36);
            Store(l5, ref blockRef, 40);
            Store(h5, ref blockRef, 44);
            Store(l6, ref blockRef, 48);
            Store(h6, ref blockRef, 52);
            Store(l7, ref blockRef, 56);
            Store(h7, ref blockRef, 60);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void InverseButterfly(
            ref Vector128<float> r0,
            ref Vector128<float> r1,
            ref Vector128<float> r2,
            ref Vector128<float> r3,
            ref Vector128<float> r4,
            ref Vector128<float> r5,
            ref Vector128<float> r6,
            ref Vector128<float> r7)
        {
            var tmp10 = Add(r0, r4);
            var tmp11 = Subtract(r0, r4);

            var tmp13 = Add(r2, r6);
            var tmp12 = Subtract(Multiply(Subtract(r2, r6), Vector128.Create(C1414)), tmp13);

            var tmp0 = Add(tmp10, tmp13);
            var tmp3 = Subtract(tmp10, tmp13);
            var tmp1 = Add(tmp11, tmp12);
            var tmp2 = Subtract(tmp11, tmp12);

            var z13 = Add(r5, r3);
            var z10 = Subtract(r5, r3);
            var z11 = Add(r1, r7);
            var z12 = Subtract(r1, r7);

            var tmp7 = Add(z11, z13);
            var tmp11Odd = Multiply(Subtract(z11, z13), Vector128.Create(C1414));

            var z5 = Multiply(Add(z10, z12), Vector128.Create(C1847));
            var tmp10Odd = Subtract(z5, Multiply(z12, Vector128.Create(C1082)));
            var tmp12Odd = Subtract(z5, Multiply(z10, Vector128.Create(C2613)));

            var tmp6 = Subtract(tmp12Odd, tmp7);
            var tmp5 = Subtract(tmp11Odd, tmp6);
            var tmp4 = Subtract(tmp10Odd, tmp5);

            r0 = Add(tmp0, tmp7);
            r7 = Subtract(tmp0, tmp7);
            r1 = Add(tmp1, tmp6);
            r6 = Subtract(tmp1, tmp6);
            r2 = Add(tmp2, tmp5);
            r5 = Subtract(tmp2, tmp5);
            r3 = Add(tmp3, tmp4);
            r4 = Subtract(tmp3, tmp4);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void ForwardButterfly(
            ref Vector128<float> r0,
            ref Vector128<float> r1,
            ref Vector128<float> r2,
            ref Vector128<float> r3,
            ref Vector128<float> r4,
            ref Vector128<float> r5,
            ref Vector128<float> r6,
            ref Vector128<float> r7)
        {
            var tmp0 = Add(r0, r7);
            var tmp7 = Subtract(r0, r7);
            var tmp1 = Add(r1, r6);
            var tmp6 = Subtract(r1, r6);
            var tmp2 = Add(r2, r5);
            var tmp5 = Subtract(r2, r5);
            var tmp3 = Add(r3, r4);
            var tmp4 = Subtract(r3, r4);

            var tmp10 = Add(tmp0, tmp3);
            var tmp13 = Subtract(tmp0, tmp3);
            var tmp11 = Add(tmp1, tmp2);
            var tmp12 = Subtract(tmp1, tmp2);

            r0 = Add(tmp10, tmp11);
            r4 = Subtract(tmp10, tmp11);

            var z1 = Multiply(Add(tmp12, tmp13), Vector128.Create(C0707));
            r2 = Add(tmp13, z1);
            r6 = Subtract(tmp13, z1);

            tmp10 = Add(tmp4, tmp5);
            tmp11 = Add(tmp5, tmp6);
            tmp12 = Add(tmp6, tmp7);

            var z5 = Multiply(Subtract(tmp10, tmp12), Vector128.Create(C0382));
            var z2 = Add(Multiply(tmp10, Vector128.Create(C0541)), z5);
            var z4 = Add(Multiply(tmp12, Vector128.Create(C1306)), z5);
            var z3 = Multiply(tmp11, Vector128.Create(C0707));

            var z11 = Add(tmp7, z3);
            var z13 = Subtract(tmp7, z3);

            r5 = Add(z13, z2);
            r3 = Subtract(z13, z2);
            r1 = Add(z11, z4);
            r7 = Subtract(z11, z4);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void Transpose8x8(
            ref Vector128<float> l0,
            ref Vector128<float> l1,
            ref Vector128<float> l2,
            ref Vector128<float> l3,
            ref Vector128<float> l4,
            ref Vector128<float> l5,
            ref Vector128<float> l6,
            ref Vector128<float> l7,
            ref Vector128<float> h0,
            ref Vector128<float> h1,
            ref Vector128<float> h2,
            ref Vector128<float> h3,
            ref Vector128<float> h4,
            ref Vector128<float> h5,
            ref Vector128<float> h6,
            ref Vector128<float> h7)
        {
            Transpose4x4(ref l0, ref l1, ref l2, ref l3);
            Transpose4x4(ref h4, ref h5, ref h6, ref h7);

            var b0 = h0;
            var b1 = h1;
            var b2 = h2;
            var b3 = h3;

            h0 = l4;
            h1 = l5;
            h2 = l6;
            h3 = l7;
            Transpose4x4(ref h0, ref h1, ref h2, ref h3);

            l4 = b0;
            l5 = b1;
            l6 = b2;
            l7 = b3;
            Transpose4x4(ref l4, ref l5, ref l6, ref l7);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void Transpose4x4(
            ref Vector128<float> r0,
            ref Vector128<float> r1,
            ref Vector128<float> r2,
            ref Vector128<float> r3)
        {
            var i0 = InterleaveLower(r0, r1);
            var i1 = InterleaveUpper(r0, r1);
            var i2 = InterleaveLower(r2, r3);
            var i3 = InterleaveUpper(r2, r3);

            r0 = InterleaveLower64(i0, i2);
            r1 = InterleaveUpper64(i0, i2);
            r2 = InterleaveLower64(i1, i3);
            r3 = InterleaveUpper64(i1, i3);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Vector128<float> InterleaveLower(
            Vector128<float> a,
            Vector128<float> b)
        {
            if (Sse.IsSupported)
            {
                return Sse.UnpackLow(a, b);
            }

            if (AdvSimd.Arm64.IsSupported)
            {
                return AdvSimd.Arm64.ZipLow(a, b);
            }

            return Vector128.Create(a.GetElement(0), b.GetElement(0), a.GetElement(1), b.GetElement(1));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Vector128<float> InterleaveUpper(
            Vector128<float> a,
            Vector128<float> b)
        {
            if (Sse.IsSupported)
            {
                return Sse.UnpackHigh(a, b);
            }

            if (AdvSimd.Arm64.IsSupported)
            {
                return AdvSimd.Arm64.ZipHigh(a, b);
            }

            return Vector128.Create(a.GetElement(2), b.GetElement(2), a.GetElement(3), b.GetElement(3));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Vector128<float> InterleaveLower64(
            Vector128<float> a,
            Vector128<float> b)
        {
            if (Sse2.IsSupported)
            {
                return Sse2.UnpackLow(a.AsDouble(), b.AsDouble()).AsSingle();
            }

            if (AdvSimd.Arm64.IsSupported)
            {
                return AdvSimd.Arm64.ZipLow(a.AsDouble(), b.AsDouble()).AsSingle();
            }

            return Vector128.Create(a.GetElement(0), a.GetElement(1), b.GetElement(0), b.GetElement(1));
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Vector128<float> InterleaveUpper64(
            Vector128<float> a,
            Vector128<float> b)
        {
            if (Sse2.IsSupported)
            {
                return Sse2.UnpackHigh(a.AsDouble(), b.AsDouble()).AsSingle();
            }

            if (AdvSimd.Arm64.IsSupported)
            {
                return AdvSimd.Arm64.ZipHigh(a.AsDouble(), b.AsDouble()).AsSingle();
            }

            return Vector128.Create(a.GetElement(2), a.GetElement(3), b.GetElement(2), b.GetElement(3));
        }
    }
}