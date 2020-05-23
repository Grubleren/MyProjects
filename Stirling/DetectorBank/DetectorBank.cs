using System;

namespace JH.Applications
{
    public class DetectorBank : IFunctionBlock
    {
        private MultiBufferData input;
        private DetectorBankData output;
        public DetectorBankSetup setup;

        private Detector[] detectors;

        public DetectorBank(DataType dataType)
        {
            output = new DetectorBankData(dataType);
        }

        public void Compute()
        {
            output.newData = false;
            if (input.newData)
            {
                for (int i = 0; i < detectors.Length; i++)
                {
                    detectors[i].Compute();
                    output.leqTotal[i] = detectors[i].output.leqTotal;
                    for (int j = 0; j < detectors[i].output.rms.Length; j++)
                        output.rms[i][j] = detectors[i].output.rms[j];
                    output.leqTotal[i] = detectors[i].output.leqTotal;
                }
                output.newData = true;
            }
        }

        public void Reset()
        {
            for (int i = 0; i < detectors.Length; i++)
                detectors[i].Reset();
        }

        public void UpdateSettings()
        {
            detectors = new Detector[setup.nDetectors];
            for (int i = 0; i < detectors.Length; i++)
            {
                detectors[i] = new Detector(DataType.None);
                detectors[i].input = input.buffer[i];
                detectors[i].Init(setup.N, setup.samplingFrequency);
            }
            output.Allocate(setup.nDetectors, detectors[0].output.rms.Length);
        }

        public void SetInput(FunctionBlockData measureData)
        {
            input = (MultiBufferData)measureData;
        }

        public FunctionBlockData GetOutput()
        {
            return output;
        }
    }

    public class DetectorBankData : FunctionBlockData
    {
        public DetectorBankData(DataType dataType) : base(dataType)
        {
        }

        public void Allocate(int nDetectors, int nBlocks)
        {
            leqTotal = new double[nDetectors];
            rms = new double[nDetectors][];
            for (int i = 0; i < nDetectors; i++)
                rms[i] = new double[nBlocks];
        }

        public override object Clone()
        {
            DetectorBankData data = new DetectorBankData(dataType);
            data.leqTotal = (double[])leqTotal.Clone();
            data.rms = (double[][])rms.Clone();
            data.count = count;
            return data;
        }

        public double[] leqTotal;
        public double[][] rms;
        public int count;
    }

    public class DetectorBankSetup
    {
        public int nDetectors;
        public int samplingFrequency;
        public int N;
    }
}