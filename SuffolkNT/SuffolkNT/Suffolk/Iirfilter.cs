using System;
using System.Runtime.InteropServices;
namespace suffolk
{

    public unsafe class Iirfilter
    {
        public static IntPtr BiQuads(int[] biQuads)
        {
            IntPtr biQuadsOut;

            int size = biQuads.Length;

            fixed (int* pBiQuads = biQuads)
            {
                biQuadsOut = BiQuadsC(size, pBiQuads);
            }

            return biQuadsOut;
        }
        [DllImport("SuffolkC.dll", EntryPoint = "BiQuads", SetLastError=true , CallingConvention=CallingConvention.Cdecl)]
        public static extern IntPtr BiQuadsC(int size, int* pBiQuads);


        public static void Filter(int length, IntPtr input, IntPtr output, IntPtr state)
        {
            FilterC(length, input, output, state);
        }
        [DllImport("SuffolkC.dll", EntryPoint = "Filter", SetLastError=true , CallingConvention=CallingConvention.Cdecl)]
        public static extern void FilterC(int length, IntPtr input, IntPtr output, IntPtr state);
    }
}