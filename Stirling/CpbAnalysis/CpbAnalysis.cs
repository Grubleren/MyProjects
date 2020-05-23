using System;

namespace JH.Applications
{
    public class CpbAnalysis : IFunctionBlock
    {
        private BufferData input;
        private CpbData output;
        public CpbSetup setup;
        
        private CPBFilterBank filterBank;

        public CpbAnalysis(DataType dataType)
        {
            output = new CpbData(dataType);
        }

        public void Compute()
        {
            output.newData = false;
            if (input.newData)
            {
                filterBank.Compute();
                output.newData = true;
            }
        }

        public void Reset()
        {
        }

        public void UpdateSettings()
        {
            filterBank = new CPBFilterBank(setup.filterType, setup.lowFrequency, setup.highFrequency, setup.samplingFrequency);
            filterBank.Input = input.buffer;
            filterBank.Init();
            output.Allocate(filterBank);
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

    public class CpbData : MultiBufferData
    {
        public CpbData(DataType dataType) : base(dataType)
        {

        }

        public void Allocate(CPBFilterBank filterBank)
        {
            buffer = new double[filterBank.noFilters][];
            for (int i = 0; i < filterBank.noFilters; i++)
                buffer[i] = filterBank.filters[i].Output;
        }
    }

    public class CpbSetup
    {
        public int lowFrequency;
        public int highFrequency;
        public OctaveFilterType filterType;
        public int samplingFrequency;
    }
}
