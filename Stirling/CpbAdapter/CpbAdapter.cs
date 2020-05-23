using System;

namespace JH.Applications
{
    public class CpbAdapter : IFunctionBlock
    {
        public CpbData input;
        public BufferData output;
        public CpbAdapterSetup setup;

        public CpbAdapter(DataType dataType)
        {
            output = new BufferData(dataType);
        }

        public void Compute()
        {
            output.newData = false;
            if (input.newData)
            {
                for (int j = 0; j < output.buffer.Length; j++)
                {
                    output.buffer[j] = input.buffer[3][j];
                }
                output.newData = true;
            }
        }

        public void Reset()
        {
        }

        public void UpdateSettings()
        {
            output.Allocate(setup.bufferSize);
        }

        public void SetInput(FunctionBlockData measureData)
        {
            input = (CpbData)measureData;
        }

        public FunctionBlockData GetOutput()
        {
            return output;
        }

        public void SetSetup(CpbAdapterSetup setup)
        {
            this.setup = setup;
        }

    }
    public class CpbAdapterSetup
    {
        public int bufferSize;
    }


}


