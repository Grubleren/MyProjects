using System;
namespace suffolk
{

    public class LeqDetectorBank
    {

        private LeqDetector[] leqDetectors;
        public IntPtr[] Output;
        int noDetectors;

        public LeqDetectorBank(int numberOfLeqDetectors)
        {
            this.noDetectors = numberOfLeqDetectors;
            leqDetectors = new LeqDetector[numberOfLeqDetectors];
            Output = new IntPtr[numberOfLeqDetectors];
            for (int i = 0; i < numberOfLeqDetectors; i++)
            {
                leqDetectors[i] = new LeqDetector();
                Output[i] = leqDetectors[i].Output;
            }
        }

        public void Connect(IntPtr[] input)
        {
            for (int i = 0; i < noDetectors; i++)
            {
                leqDetectors[i].Connect(input[i]);
            }
        }

        public void Compute()
        {
            for (int i = 0; i < noDetectors; i++)
            {
                leqDetectors[i].Compute();
            }
        }
    }
}