using System;
namespace suffolk
{

    public class RMSDetectorBank
    {

        private RMSDetector[] rmsDetectors;
        public IntPtr[] Output;
        int noDetectors;

        public RMSDetectorBank(int noOutputs, int length, int numberOfRmsDetectors)
        {
            this.noDetectors = numberOfRmsDetectors;
            rmsDetectors = new RMSDetector[numberOfRmsDetectors];
            Output = new IntPtr[numberOfRmsDetectors];
            for (int i = 0; i < numberOfRmsDetectors; i++)
            {
                rmsDetectors[i] = new RMSDetector(noOutputs, length);
                Output[i] = rmsDetectors[i].Output;
            }
        }

        public void Connect(IntPtr[] input)
        {
            for (int i = 0; i < noDetectors; i++)
            {
                rmsDetectors[i].Connect(input[i]);
            }
        }

        public void Compute()
        {
            for (int i = 0; i < noDetectors; i++)
            {
                rmsDetectors[i].Compute();
            }
        }

    }
}