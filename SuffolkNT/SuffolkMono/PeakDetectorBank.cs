using System;
namespace suffolk
{

    public class PeakDetectorBank
    {

        private PeakDetector[] peakDetectors;
        public IntPtr[] Output;
        int noDetectors;

        public PeakDetectorBank(int numberOfDetectors)
        {
            this.noDetectors = numberOfDetectors;
            peakDetectors = new PeakDetector[numberOfDetectors];
            Output = new IntPtr[numberOfDetectors];
            for (int i = 0; i < numberOfDetectors; i++)
            {
                peakDetectors[i] = new PeakDetector();
                Output[i] = peakDetectors[i].Output;
            }
        }

        public void Connect(IntPtr[] input)
        {
            for (int i = 0; i < noDetectors; i++)
            {
                peakDetectors[i].Connect(input[i]);
            }
        }

        public void Compute()
        {
            for (int i = 0; i < noDetectors; i++)
            {
                peakDetectors[i].Compute();
            }
        }
    }
}