using System;
using System.Runtime.InteropServices;

namespace JH.Applications
{
    public unsafe class MediaPlayer
    {
        public void InitPlayer(int nChannels, int fs, int internalBufLen, int externalBufLen)
        {
            InitPlayerC(nChannels, fs, internalBufLen, externalBufLen);
        }

        public bool Play(int nBuffer, byte[] buffer) 
        {
            bool result;
            fixed (byte* pBuffer = buffer)
            {
                result = PlayC(nBuffer, pBuffer);
            }
            return result;
        }

        public void StopPlayer()
        {
            StopPlayerC();
        }

        [DllImport("PlayerRecorderWin32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint="InitPlayer")]
        static extern bool InitPlayerC(int nChannels, int fs, int internalBufLen, int externalBufLen);
        [DllImport("PlayerRecorderWin32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint="Play")]
        static extern bool PlayC(int nBuffer, byte* pBuffer);
        [DllImport("PlayerRecorderWin32.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint="StopPlayer")]
        static extern void StopPlayerC();

    }
}
