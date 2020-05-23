using System;
namespace suffolk
{
    public class AWeighting
    {

        public IntPtr[] Input;
        public IntPtr[] Output;
        private BiQuad[] biQuads;
        Iiir iir;
        int length;

        public AWeighting(int length)
        {
            this.length = length;
            Output = new IntPtr[1];
            Output[0] = Allocator.Allocate(length);
            iir = new IIRFactory().Create(3);
            biQuads = new BiQuad[3];
            for (int i = 0; i < biQuads.Length; i++)
            {
                biQuads[i] = new BiQuad();
            }

            biQuads[0].a1 = -1.99461445598;
            biQuads[0].a2 = 0.99462170700;
            biQuads[0].b0 = 0.58996991564;
            biQuads[0].b1 = -1.17993983129;
            biQuads[0].b2 = 0.58996991564;

            biQuads[1].a1 = -1.89387049481;
            biQuads[1].a2 = 0.89515976917;
            biQuads[1].b0 = 1.00000000000;
            biQuads[1].b1 = -2.00000000000;
            biQuads[1].b2 = 1.00000000000;

            biQuads[2].a1 = -0.70000000000;
            biQuads[2].a2 = 0.12250000000;
            biQuads[2].b0 = 1.00000000000;
            biQuads[2].b1 = 0.01096390300;
            biQuads[2].b2 = -0.16100075600;

            iir.Initialize(biQuads);
        }

        public void Connect(IntPtr[] input)
        {
            Input = input;
        }

        public void Compute()
        {
            iir.Iir(length, Input[0], Output[0]);
        }
    }
}