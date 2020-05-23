using System;
using JH.Applications;

namespace JH.Applications
{
    public class PNoise : RTGeneratorBase
    {
        IIR iir;
        double[] bufIn;
        double[] bufOut;

        public PNoise()
        {
            BiQuad[] biQuads = new BiQuad[6];
            biQuads[0].b0 = 1;
            biQuads[0].b1 = -2.56844202;
            biQuads[0].b2 = 1.56506905;
            biQuads[0].a0 = 1;
            biQuads[0].a1 = -1.98072197;
            biQuads[0].a2 = 0.98075285;


            biQuads[1].b0 = 1;
            biQuads[1].b1 = 1.73426543;
            biQuads[1].b2 = -2.54797922;
            biQuads[1].a0 = 1;
            biQuads[1].a1 = -0.84194940;
            biQuads[1].a2 = -0.01610819;


            biQuads[2].b0 = 1;
            biQuads[2].b1 = -1.08656555;
            biQuads[2].b2 = 2.01550308;
            biQuads[2].a0 = 1;
            biQuads[2].a1 = -0.53450611;
            biQuads[2].a2 = 0.45095548;


            biQuads[3].b0 = 1;
            biQuads[3].b1 = 0.51721001;
            biQuads[3].b2 = 1.41528161;
            biQuads[3].a0 = 1;
            biQuads[3].a1 = 0.36515561;
            biQuads[3].a2 = 0.68775994;


            biQuads[4].b0 = 1;
            biQuads[4].b1 = 1.45395627;
            biQuads[4].b2 = 1.25996400;
            biQuads[4].a0 = 1;
            biQuads[4].a1 = 1.15941857;
            biQuads[4].a2 = 0.78965766;


            biQuads[5].b0 = 1;
            biQuads[5].b1 = 2.23375027;
            biQuads[5].b2 = 1.41536127;
            biQuads[5].a0 = 1;
            biQuads[5].a1 = 1.59672263;
            biQuads[5].a2 = 0.71978979;
            
            iir = new IIR();
            iir.Init(biQuads, 6);
        }

        public PNoise(int b3)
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
            biQuads[1].b2 = 0.60309539;
            biQuads[1].a0 = 1;
            biQuads[1].a1 = -1.80921983;
            biQuads[1].a2 = 0.81394754;


            biQuads[2].b0 = 1;
            biQuads[2].b1 = 0.01331928;
            biQuads[2].b2 = 0;
            biQuads[2].a0 = 1;
            biQuads[2].a1 = -0.32338673;
            biQuads[2].a2 = 0;

            iir = new IIR();
            iir.Init(biQuads, 3);
        }

        public override void Initialize(int fs, double f0, double f1, double T, int nData)
        {
            base.Initialize(fs, f0, f1, T, nData);
            bufIn = new double[nData];
            bufOut = new double[nData];
            elapsedTime = 0;
        }

        public override byte[] GenerateNextBuffer()
        {

            for (int n = 0; n < nData; n++)
            {
                bufIn[n] = 100 * random.RandomGauss();
            }
            iir.Iir(bufIn, bufOut);
            for (int n = 0; n < nData; n++)
            {
                short data = (short)(bufOut[n]);
                ToStereoBuffer(data, n);
                UpdataElapsedTime();
            }

            return buffer;
        }
    }
}
