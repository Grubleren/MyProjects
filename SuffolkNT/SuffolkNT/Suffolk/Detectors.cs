using System;
using System.Runtime.InteropServices;
namespace suffolk
{

    public unsafe class Detectors
    {
        public static int recordLength;
        public static int length;

        public static void Square(IntPtr input, IntPtr output)
        {
            SquareC(recordLength, length, input, output);
        }
        [DllImport("SuffolkC.dll", EntryPoint = "Square", SetLastError=true , CallingConvention=CallingConvention.Cdecl)]
        public static extern void SquareC(int recordLength, int length, IntPtr input, IntPtr output);

        public static int Peak(IntPtr input, int max)
        {
            return PeakC(recordLength, input, max);
        }
        [DllImport("SuffolkC.dll", EntryPoint = "Peak", SetLastError=true , CallingConvention=CallingConvention.Cdecl)]
        public static extern int PeakC(int recordLength, IntPtr input, int max);

        public static int Leq(IntPtr input)
        {
            return LeqC(recordLength, input);
        }
        [DllImport("SuffolkC.dll", EntryPoint = "Leq", SetLastError=true , CallingConvention=CallingConvention.Cdecl)]
        public static extern int LeqC(int recordLength, IntPtr input);

        public static int[] Rms(IntPtr input, IntPtr rmsOutput, IntPtr state)
        {
            int[] dataOut = new int[recordLength];
            fixed (int* pData = dataOut)
            {
                RmsC(1, recordLength, input, rmsOutput, state, pData);
            }
            return dataOut;
        }
        [DllImport("SuffolkC.dll", EntryPoint = "Rms", SetLastError=true , CallingConvention=CallingConvention.Cdecl)]
        public static extern void RmsC(int recordLength, int length, IntPtr input, IntPtr rmsOutput, IntPtr state, int* pData);
    }
}