using System.Runtime.InteropServices;
using System;
using System.Threading;
namespace suffolk
{
    public unsafe class SoundCard : ISoundCard
    {

        public SoundCard(int fs, int length)
        {
        }

        public void Compute()
        {
        }

        public IntPtr[] Output()
        {
            return null;
        }
    }
}


