using System;
using System.Runtime.InteropServices;

namespace JH.Applications
{
    public class CpuTimes
    {
        public IntPtr Clock()
        {
            return ClockC();
        }

        public double CpuTime(IntPtr end , IntPtr start)
        {
            return CpuTimeC(end, start);
        }

        [DllImport("CpuTimeWin32.dll",EntryPoint="Clock",CallingConvention=CallingConvention.Cdecl)]
        public static extern IntPtr ClockC();

        [DllImport("CpuTimeWin32.dll", EntryPoint = "CpuTime", CallingConvention = CallingConvention.Cdecl)]
        public static extern double CpuTimeC(IntPtr end, IntPtr start);
    }


}
