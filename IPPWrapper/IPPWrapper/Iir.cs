using System;

namespace JH.Applications
{
    public unsafe class IIR
    {
        struct IIRState
        {
            public IntPtr state;
            public IntPtr pBuffer;
            public IntPtr pDlyLine;
        }

        IIRState ippState = new IIRState();

        public IIR()
        {
        }

        public void Init(BiQuad[] biQuads, int noBiQuads)
        {
            double[,] tabVals = new double[biQuads.Length, 6];

            for (int i = 0; i < biQuads.Length; i++)
            {
                tabVals[i, 0] = biQuads[i].b0;
                tabVals[i, 1] = biQuads[i].b1;
                tabVals[i, 2] = biQuads[i].b2;
                tabVals[i, 3] = biQuads[i].a0;
                tabVals[i, 4] = biQuads[i].a1;
                tabVals[i, 5] = biQuads[i].a2;
            }

            fixed (double* pTabVals = tabVals)
            {
                Status status;
                int pBufferSize;
                status = IppWrapper.ippsIIRGetStateSize_BiQuad_64f(noBiQuads, out pBufferSize);
                ippState.pBuffer = IppWrapper.ippsMalloc_8u(pBufferSize*8);
                ippState.pDlyLine = IppWrapper.ippsMalloc_8u(2 * tabVals.Length*8);
                IppWrapper.ippsZero_8u(ippState.pDlyLine, 2 * tabVals.Length*8);
                status = IppWrapper.ippsIIRInit_BiQuad_64f(ref ippState.state, pTabVals, noBiQuads, ippState.pDlyLine, ippState.pBuffer);
            }
        }

        public void Free()
        {
            IppWrapper.ippsFree(ippState.state);
            IppWrapper.ippsFree(ippState.pBuffer);
        }

        public void Iir(double[] inData, double[] outData)
        {
                Status status;

            fixed (double* pSrc = inData)
            {
                fixed (double* pDest = outData)
                {
                    status =IppWrapper.ippsIIR_64f(pSrc, pDest, inData.Length, ippState.state);
                }
            }
        }
    }

    public struct BiQuad
    {
        public BiQuad(double b1, double b2, double a1, double a2)
        {
            this.b0 = 1;
            this.b1 = b1;
            this.b2 = b2;
            this.a0 = 1;
            this.a1 = a1;
            this.a2 = a2;
        }

        public double b0;
        public double b1;
        public double b2;
        public double a0;
        public double a1;
        public double a2;
    }
}
