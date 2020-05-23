using System;
using System.Runtime.InteropServices;
namespace suffolk
{
    public unsafe class Fft
    {
        static IntPtr stateOut;

        public static void Init(State state)
        {
            int M = state.M;
            int N = state.N;
            IntPtr W = state.W;
            IntPtr delayLine = state.delayLine;
            int numberOfAverages = state.numberOfAverages;
            int count = state.count;
            int blockExponent = state.blockExponent;
            int length = state.length;
            int autoSpectrumLength = state.autoSpectrumLength;

            stateOut = InitC(M, N, W, delayLine, numberOfAverages, count, blockExponent, length, autoSpectrumLength); 
        }
        [DllImport("SuffolkC.dll", EntryPoint = "InitFft", SetLastError=true , CallingConvention=CallingConvention.Cdecl)]
        public static extern IntPtr InitC(int M, int N, IntPtr W, IntPtr delayLine, int numberOfAverages, int count, int blockExponent, int length, int autoSpectrumLength);

        public static void AutoSpectrum(IntPtr input, IntPtr output, State state) 
        {
            AutoSpectrumC(input, output, stateOut);
        }
        [DllImport("SuffolkC.dll", EntryPoint = "AutoSpectrum", SetLastError=true , CallingConvention=CallingConvention.Cdecl)]
        public static extern void AutoSpectrumC(IntPtr input, IntPtr output, IntPtr stateOut);

        public static void Reset(IntPtr output, State state) 
        {
            ResetC(output, stateOut);
        }
        [DllImport("SuffolkC.dll", EntryPoint = "ResetFft", SetLastError=true , CallingConvention=CallingConvention.Cdecl)]
        public static extern void ResetC(IntPtr output,  IntPtr stateOut);

        public class State
        {
            public int M;
            public int N;
            public IntPtr W;
            public IntPtr delayLine;
            public int numberOfAverages;
            public int count;
            public int blockExponent;
            public int length;
            public int autoSpectrumLength;
        }
    }
}