using System;

namespace suffolk
{
    public unsafe class SoundCard : ISoundCard
    {
        public IntPtr[] output;
        private byte[] buffer16;
        private int[] buffer;
        public float gain = 0;
        public Boolean select = true;
        IntPtr captureHandle;
        int length;

        public SoundCard(int fs, int length)
        {
            this.length = length;
            output = new IntPtr[1];
            output[0] = Allocator.Allocate(length);
            buffer16 = new byte[4 * length];
            buffer = new int[length];
            captureHandle = new IntPtr();
            string soundCard = "hw:1,0";
            SoundSystem.Init(ref captureHandle, soundCard, fs);
        }


        public void Compute()
        {
            SoundSystem.Read(captureHandle, buffer16, length);
            for (int i = 0; i < buffer.Length; i++)
            {
                int b0 = (int)buffer16[4 * i] & 0xff;
                int b1 = (int)buffer16[4 * i + 1] & 0xff;
                int b = (b0 << 16 | b1 << 24) >> 16;
                buffer[i] = (int)(b * 6.3);
            }
            Allocator.Copy(buffer, output[0]);
        }

        public IntPtr[] Output()
        {
            return output;
        }
    }

}
