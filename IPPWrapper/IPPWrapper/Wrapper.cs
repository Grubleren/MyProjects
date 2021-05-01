using System;
using System.Runtime.InteropServices;
using System.Security;

namespace JH.Applications
{
    public static unsafe class IppWrapper
    {
        [SuppressUnmanagedCodeSecurityAttribute()]
        [DllImport("ipps.dll")]
        public static extern IntPtr ippsMalloc_8u(int size);

        [SuppressUnmanagedCodeSecurityAttribute()]
        [DllImport("ipps.dll")]
        public static extern IntPtr ippsZero_8u(IntPtr buf, int size);

        [SuppressUnmanagedCodeSecurityAttribute()]
        [DllImport("ipps.dll")]
        public static extern Status ippsFree(IntPtr pFFTSpec);


        [SuppressUnmanagedCodeSecurityAttribute()]
        [DllImport("ipps.dll")]
        public static extern Status ippsFFTGetSize_C_64fc(int order, FFTFactor flag, IppHintAlgorithm hint, out int pSpecSize, out int pSpecBufferSize, out int pBufferSize);

        [SuppressUnmanagedCodeSecurityAttribute()]
        [DllImport("ipps.dll")]
        public static extern Status ippsFFTInit_C_64fc(ref IntPtr ppFFTSpec, int order, FFTFactor flag, IppHintAlgorithm hint, IntPtr pSpec, IntPtr pSpecBuffer);

        [SuppressUnmanagedCodeSecurityAttribute()]
        [DllImport("ipps.dll")]
        public static extern Status ippsFFTFwd_CToC_64fc_I(Complex* pSrcDst, IntPtr pFFTSpec, IntPtr pBuffer);

        [SuppressUnmanagedCodeSecurityAttribute()]
        [DllImport("ipps.dll")]
        public static extern Status ippsFFTInv_CToC_64fc_I(Complex* pSrcDst, IntPtr pFFTSpec, IntPtr pBuffer);

        
        [SuppressUnmanagedCodeSecurityAttribute()]
        [DllImport("ipps.dll")]
        public static extern Status ippsIIRGetStateSize_BiQuad_64f(int numBq, out int pBufferSize);

        [SuppressUnmanagedCodeSecurityAttribute()]
        [DllImport("ipps.dll")]
        public static extern Status ippsIIRInit_BiQuad_64f(ref IntPtr ppIIRState, double* pTaps, int numBq, IntPtr pDlyLine, IntPtr pBuf);

        [SuppressUnmanagedCodeSecurityAttribute()]
        [DllImport("ipps.dll")]
        public static extern Status ippsIIR_64f(double* pSrc, double* pDst, int len, IntPtr pIIRState);


        [SuppressUnmanagedCodeSecurityAttribute()]
        [DllImport("ipps.dll")]
        public static extern Status ippsFIRSRGetSize(int tapsLen, int tapsType, out int pSpecSize, out int pBufSize);

        [SuppressUnmanagedCodeSecurityAttribute()]
        [DllImport("ipps.dll")]
        public static extern Status ippsFIRSRInit_64f(double* pTaps, int tapsLen, int algType, IntPtr pSpec);

        [SuppressUnmanagedCodeSecurityAttribute()]
        [DllImport("ipps.dll")]
        public static extern Status ippsFIRSR_64f(double* pSrc, double* pDst, int numIters, IntPtr pSpec, IntPtr pDlySrc, IntPtr pDlyDst, IntPtr pBuf);


        [DllImport("FFTC.dll", CallingConvention=CallingConvention.Cdecl)]
        public static extern IntPtr Init_Fft_JH(int M);

        [DllImport("FFTC.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void Free_Fft_JH(IntPtr state);

        [DllImport("FFTC.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void FftFwd_JH(int M, Complex* X, IntPtr state);

        [DllImport("FFTC.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void FftInv_JH(int M, Complex* X, IntPtr state);

    }
}
