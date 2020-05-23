using System;

namespace JH.Applications
{
    public class BBDetector : IFunctionBlock
    {

        private BufferData input;
        private DetectorData output;
        public BBDetectorSetup setup;

        private Detector detector;

        public BBDetector(DataType dataType)
        {
            output = new DetectorData(dataType);
        }

        public void Compute()
        {
            output.newData = false;
            if (input.newData)
            {
                detector.Compute();
                output.newData = true;
            }
        }

        public void Reset()
        {
            detector.Reset();
        }

        public void UpdateSettings()
        {
            detector = new Detector(output.dataType);
            detector.input = input.buffer;
            detector.Init(setup.N, setup.samplingFrequency);
            output = detector.output;
        }

        public void SetInput(FunctionBlockData measureData)
        {
            input = (BufferData)measureData;
        }

        public FunctionBlockData GetOutput()
        {
            return output;
        }
    }

    public class BBDetectorSetup
    {
        public int samplingFrequency;
        public int N;
    }
}
