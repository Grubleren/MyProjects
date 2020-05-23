using System.Runtime.InteropServices;
using System;
namespace suffolk
{
    public unsafe class Allocator
    {
        public static IntPtr Allocate(int size)
        {
            return AllocateC(size);
        }
        [DllImport("SuffolkC.dll", EntryPoint = "Allocate", SetLastError=true, CallingConvention=CallingConvention.Cdecl)]
        public static extern IntPtr AllocateC(int size);

        public static void Free(int size, IntPtr data)
        {
            FreeC(size, data);
        }
        [DllImport("SuffolkC.dll", EntryPoint = "Free", SetLastError=true, CallingConvention = CallingConvention.Cdecl)]
        public static extern void FreeC(int size, IntPtr data);

        public static int[] DeRefInt(int size, IntPtr data)
        {
            int[] dataOut = new int[size];
            fixed (int* pData = dataOut)
            {
                DeRefIntC(size, data, pData);
            }
            return dataOut; 
        }
        [DllImport("SuffolkC.dll", EntryPoint = "DeRefInt", SetLastError=true , CallingConvention=CallingConvention.Cdecl)]
        public static extern void DeRefIntC(int size, IntPtr data, int* pData);

        public static long[] DeRefLong(int size, IntPtr data)
        {
            long[] dataOut = new long[size];
            fixed (long* pData = dataOut)
            {
                DeRefLongC(size, data, pData);
            }
            return dataOut;
        }
        [DllImport("SuffolkC.dll", EntryPoint = "DeRefLong", SetLastError=true , CallingConvention=CallingConvention.Cdecl)]
        public static extern void DeRefLongC(int size, IntPtr data, long* pData);



        public static void Copy(int[] dataIn, IntPtr dataOut) 
        {
            int size = dataIn.Length;

            fixed (int* pDataIn = dataIn)
            {
                CopyC(size, pDataIn, dataOut);
            }
        }
        [DllImport("SuffolkC.dll", EntryPoint = "Copy", SetLastError=true , CallingConvention=CallingConvention.Cdecl)]
        public static extern void CopyC(int size, int* pDataIn, IntPtr dataOut);


        public static void CopyBytes(byte[] dataIn, IntPtr dataOut) 
        {
            int size = dataIn.Length;

            fixed (byte* pDataIn = dataIn)
            {
                CopyBytesC(size, pDataIn, dataOut);
            }
        }
        [DllImport("SuffolkC.dll", EntryPoint = "CopyBytes", SetLastError=true , CallingConvention=CallingConvention.Cdecl)]
        public static extern void CopyBytesC(int size, byte* pDataIn, IntPtr dataOut);
    }
}

