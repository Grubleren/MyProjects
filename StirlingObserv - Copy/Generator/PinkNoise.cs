using System;

namespace JH.Applications
{
    public class PinkNoise : IGenerator
    {
        GeneratorAbstraction abstraction;
        IIR iir;
        double[] bufIn;
        double[] bufOut;

        public PinkNoise()
        {
            BiQuad[] biQuads = new BiQuad[3];

            biQuads[0].b0 = 0.02395976;
            biQuads[0].b1 = -0.0475809;
            biQuads[0].b2 = 0.02362172;
            biQuads[0].a0 = 1;
            biQuads[0].a1 = -1.9943137;
            biQuads[0].a2 = 0.9943172;


            biQuads[1].b0 = 1;
            biQuads[1].b1 = -1.57857091;
            biQuads[1].b2 =  0.60309539;
            biQuads[1].a0 = 1;
            biQuads[1].a1 = -1.80921983;
            biQuads[1].a2 =  0.81394754;


            biQuads[2].b0 = 1;
            biQuads[2].b1 = 0.01331928;
            biQuads[2].b2 = 0;
            biQuads[2].a0 = 1;
            biQuads[2].a1 = -0.32338673;
            biQuads[2].a2 = 0;

            iir = new IIR();
            iir.Init(biQuads, 3);
        }

        public GeneratorAbstraction BaseClass
        {
            set { abstraction = value; }
        }

        public void GenerateNextBuffer()
        {
            for (int n = 0; n < abstraction.buffer.Length; n++)
            {
                bufIn[n] = abstraction.random.RandomGauss();
            }
            iir.Iir(bufIn, bufOut);

            for (int i = 0; i < abstraction.buffer.Length; i++)
            {
                abstraction.buffer[i] = abstraction.setup.level * bufOut[i];

            }
        }

        public void Init()
        {
            bufIn = new double[abstraction.buffer.Length];
            bufOut = new double[abstraction.buffer.Length];

        }

        public void Stop()
        {
        }

    }
}
