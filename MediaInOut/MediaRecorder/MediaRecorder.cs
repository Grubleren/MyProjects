using System;
using System.Runtime.InteropServices;

namespace JH.Applications
{
    public unsafe class MediaRecorder
    {
        public void InitRecorder(int nChannels, int fs, int internalBufLen, int externalBufLen)
        {
            InitRecorderC(nChannels, fs, internalBufLen, externalBufLen);
        }

        public bool Record(int nBuffer, byte[] buffer)
        {
            bool result;
            fixed (byte* pBuffer = buffer)
            {
                result = RecordC(nBuffer, pBuffer);
            }
            return result;
        }

        public void StopRecorder()
        {
            StopRecorderC();
        }

        [DllImport("PlayerRecorderWin32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "InitRecorder")]
        static extern bool InitRecorderC(int nChannels, int fs, int internalBufLen, int externalBufLen);
        [DllImport("PlayerRecorderWin32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "Record")]
        static extern bool RecordC(int nBuffer, byte* pBuffer);
        [DllImport("PlayerRecorderWin32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "StopRecorder")]
        static extern void StopRecorderC();

    }
}
