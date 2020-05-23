using System;

namespace JH.Applications
{
    public class Detector
    {
        public double[] input;
        public DetectorData output;
        private int blockSize;
        private int nBlocks;
        private int N;

        public Detector(DataType dataType)
        {
            output = new DetectorData(dataType);
        }

        public void Compute()
        {
            double alpha;
            double rms = output.rms[nBlocks - 1];
            for (int j = 0; j < nBlocks; j++)
            {
                double sum = 0;
                for (int k = 0; k < blockSize; k++)
                    sum += input[k + j * blockSize] * input[k + j * blockSize];
                sum /= blockSize;
                alpha = 1.0 / (output.count + 1);
                output.leqTotal = (1 - alpha) * output.leqTotal + alpha * sum;
                if (output.count < N)
                    alpha = 1.0 / (output.count + 1);
                else
                    alpha = 2.0 / N;
                rms = (1 - alpha) * rms + alpha * sum;
                output.rms[j] = rms;
                output.count++;
            }
        }

        public void Reset()
        {
            output.leqTotal = 0;
            output.count = 0;
        }

        public void Init(int N, int samplingFrequency)
        {
            this.N = N;
            blockSize = samplingFrequency / 1000;
            nBlocks = input.Length / blockSize;
            output.Allocate(nBlocks);

            Reset();
        }

    }

    public class DetectorData : FunctionBlockData
    {
        public DetectorData(DataType dataType) : base(dataType)
        {

        }

        public void Allocate(int nBlocks)
        {
            rms = new double[nBlocks];
        }

        public override object Clone()
        {
            DetectorData data = new DetectorData(dataType);
            data.leqTotal = leqTotal;
            data.rms = (double[])rms.Clone();
            data.count = count;
            return data;
        }

        public double leqTotal;
        public double[] rms;
        public int count;
    }

}
