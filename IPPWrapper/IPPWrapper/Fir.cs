using System;

namespace JH.Applications
{
    public unsafe class FIR
    {
        struct FirState
        {
            public IntPtr pSpec;
            public IntPtr pBuf;
            public IntPtr pDlySrc;
            public IntPtr pDlyDst;
        }

        FirState ippState;

        public FIR()
        {
            ippState.pSpec = IntPtr.Zero;
            ippState.pBuf = IntPtr.Zero;
            ippState.pDlySrc = IntPtr.Zero;
            ippState.pDlyDst = IntPtr.Zero;
        }

        public void Init(double[] tabsVals, int noTabsVals)
        {
            Status stat;
            fixed (double* pTabs = tabsVals)
            {
            int pSpecSize;
            int pBufSize;
                stat = IppWrapper.ippsFIRSRGetSize(noTabsVals, 19, out pSpecSize, out pBufSize);
                Console.WriteLine(stat);
                ippState.pSpec = IppWrapper.ippsMalloc_8u(pSpecSize);
                ippState.pBuf = IppWrapper.ippsMalloc_8u(pBufSize);
                stat = IppWrapper.ippsFIRSRInit_64f(pTabs, noTabsVals, 0, ippState.pSpec);
                Console.WriteLine(stat);
            }
        }

        public void Free()
        {
            IppWrapper.ippsFree(ippState.pSpec);
            IppWrapper.ippsFree(ippState.pBuf);
        }

        public void Fir(double[] inData, double[] outData, int length)
        {
            fixed (double* pSrc = inData)
            {
                fixed (double* pDest = outData)
                {
                    IppWrapper.ippsFIRSR_64f(pSrc, pDest, length, ippState.pSpec, ippState.pDlySrc, ippState.pDlyDst, ippState.pBuf);
                }
            }
        }
    }
}
