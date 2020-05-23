using JH.Applications;
using System;

namespace JH.Applications
{
    public class Afilter : IFunctionBlock
    {
        private BufferData input;
        private BufferData output;
        public AfilterSetup setup;

    	private BiQuad[] biQuads;
	    private IIR iir;

        public Afilter(DataType dataType)
        {
            output = new BufferData(dataType);
        }

        public void Compute()
        {
            output.newData = false;
            if (input.newData)
            {
		        iir.Iir(input.buffer, output.buffer, input.buffer.Length);
                output.newData = true;
            }
        }

        public void Reset()
        {
        }

        public void UpdateSettings()
        {
            iir = new IIR();
            biQuads = new BiQuad[3];
            for (int i = 0; i < biQuads.Length; i++)
            {
                biQuads[i] = new BiQuad();
            }

            biQuads[0].a0 = 1;
            biQuads[0].a1 = -1.99461445598;
            biQuads[0].a2 = 0.99462170700;
            biQuads[0].b0 = 0.58996991564;
            biQuads[0].b1 = -1.17993983129;
            biQuads[0].b2 = 0.58996991564;

            biQuads[1].a0 = 1;
            biQuads[1].a1 = -1.89387049481;
            biQuads[1].a2 = 0.89515976917;
            biQuads[1].b0 = 1.00000000000;
            biQuads[1].b1 = -2.00000000000;
            biQuads[1].b2 = 1.00000000000;

            biQuads[2].a0 = 1;
            biQuads[2].a1 = -0.70000000000;
            biQuads[2].a2 = 0.12250000000;
            biQuads[2].b0 = 1.00000000000;
            biQuads[2].b1 = 0.01096390300;
            biQuads[2].b2 = -0.16100075600;

            iir.Init(biQuads, biQuads.Length);

            output.Allocate(input.buffer.Length);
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

    public class AfilterSetup
    {
    }
}
