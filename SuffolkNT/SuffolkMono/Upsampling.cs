using System;
using System.Runtime.InteropServices;
namespace suffolk
{

    public unsafe class Upsampling
    {
        public static IntPtr Init(int down, int up, int[] coef)
        {
            int size = coef.Length;
            IntPtr state;

            fixed (int* pCoef = coef)
            {
                state = InitC(size, down, up, pCoef);
            }

            return state;
        }
        [DllImport("SuffolkC.dll", EntryPoint = "Init", SetLastError=true , CallingConvention=CallingConvention.Cdecl)]
        public static extern IntPtr InitC(int size, int down, int up, int* pCoef);

        public static void Resample(int size, IntPtr input, IntPtr output, IntPtr state)
        {
            ResampleC(size, input, output, state);
        }
        [DllImport("SuffolkC.dll", EntryPoint = "Resample", SetLastError=true , CallingConvention=CallingConvention.Cdecl)]
        public static extern void ResampleC(int size, IntPtr input, IntPtr output, IntPtr state);
    }
}