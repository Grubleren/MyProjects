using System;
using System.Runtime.InteropServices;

namespace suffolk
{
    public unsafe class SoundSystem
    {
        [DllImport("libsoundsystem.dll", EntryPoint = "SoundSystemInit", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern void Init(ref IntPtr captureHandle, string soundCard, int fs);

        public static void Read(IntPtr captureHandle, byte[] buffer, int frame)
        {
            fixed (byte* pBuffer = buffer)
                ReadA(captureHandle, pBuffer, frame);
        }

        [DllImport("libsoundsystem.dll", EntryPoint = "SoundSystemRead", SetLastError = true, CallingConvention = CallingConvention.Cdecl)]
        public static extern void ReadA(IntPtr captureHandle, byte* pBuffer, int frames);
    }
}
