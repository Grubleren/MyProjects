using System;
namespace suffolk
{

    public class RMSDetector
    {

        public IntPtr Input;
        public IntPtr Output;
        private IntPtr rmsOutput;
        private IntPtr state;
        private BiQuad biQuad;
        private int[] rms;
        private int noOutputs;

        public RMSDetector(int noOutputs, int outputLength)
        {
            this.noOutputs = noOutputs;
            Output = Allocator.Allocate(noOutputs);
            rmsOutput = Allocator.Allocate(outputLength);
            rms = new int[noOutputs];
            biQuad = new BiQuad();

            biQuad.a1 = -0.992;
            biQuad.a2 = 0;
            biQuad.b0 = 0.008;
            biQuad.b1 = 0;
            biQuad.b2 = 0;

            int noBits = 30;
            int size = 1 + (5 + 2);
            int[] stateInt = new int[size];

            stateInt[0] = 1;

            stateInt[1] = (int)(biQuad.a1 * (1 << noBits));
            stateInt[2] = (int)(biQuad.a2 * (1 << noBits));
            stateInt[3] = (int)(biQuad.b0 * (1 << noBits));
            stateInt[4] = (int)(biQuad.b1 * (1 << noBits));
            stateInt[5] = (int)(biQuad.b2 * (1 << noBits));

            stateInt[6] = 0;
            stateInt[7] = 0;

            state = Iirfilter.BiQuads(stateInt);
        }

        public void Connect(IntPtr input)
        {
            Input = input;
        }

        public void Compute()
        {
            int[] dose = Detectors.Rms(Input, rmsOutput, state);
            for (int i = 0; i < noOutputs; i++)
            {
                rms[i] = (int)(100 * 10 * Math.Log10(dose[i]));
            }
            Allocator.Copy(rms, Output);
            dose = null;
            //System.out.println(rms[0]);
        }
    }
}