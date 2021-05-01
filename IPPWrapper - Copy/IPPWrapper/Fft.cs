using System;
using System.Runtime.InteropServices;

namespace JH.Applications
{
    public unsafe class FFT
    {
        struct FFTState
        {
            public IntPtr state;
            public IntPtr pSpec;
            public IntPtr pSpecBuffer;
            public IntPtr pBuffer;
        }

        FFTState ippState;

        public FFT()
        {
        }

        public void Init(int order, FFTFactor factor)
        {
            int pSpecSize;
            int pSpecBufferSize;
            int pBufferSize;
            IppWrapper.ippsFFTGetSize_C_64fc(order, factor, IppHintAlgorithm.ippAlgHintNone, out pSpecSize, out pSpecBufferSize, out pBufferSize);
            ippState.pSpec = IppWrapper.ippsMalloc_8u(pSpecSize);
            ippState.pSpecBuffer = IppWrapper.ippsMalloc_8u(pSpecBufferSize);
            ippState.pBuffer = IppWrapper.ippsMalloc_8u(pBufferSize);
            IppWrapper.ippsFFTInit_C_64fc(ref ippState.state, order, factor, IppHintAlgorithm.ippAlgHintNone, ippState.pSpec, ippState.pSpecBuffer);
        }

        public void Free()
        {
            IppWrapper.ippsFree(ippState.state);
            IppWrapper.ippsFree(ippState.pBuffer);
        }

        public void FftForward(Complex[] data)
        {
            fixed (Complex* pData = data)
            {
                IppWrapper.ippsFFTFwd_CToC_64fc_I(pData, ippState.state, ippState.pBuffer);
            }
        }

        public void FftInverse(Complex[] data)
        {
            fixed (Complex* pData = data)
            {
                IppWrapper.ippsFFTInv_CToC_64fc_I(pData, ippState.state, ippState.pBuffer);
            }
        }
    }
}
