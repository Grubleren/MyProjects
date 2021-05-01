using System.Runtime.InteropServices;

namespace JH.Applications
{

    public unsafe class Mp3Decoder
    {
        [DllImport("libMp3Decoder.so", EntryPoint ="Mp3Decoder_Init")]
        public static extern void Init();

        public static int DecodeFrame(int size, byte[] input, short[] outputLeft, short[] outputRight)
        {
            fixed (byte* pInput = input)
            {
                fixed (short* pLeft = outputLeft)
                {
                    fixed (short* pRight = outputRight)
                    {
                        return Mp3Decoder_DecodeFrame(size, pInput, pLeft, pRight);
                    }
                }
            }
        }
        [DllImport("libMp3Decoder.so")]
        public static extern int Mp3Decoder_DecodeFrame(int size, byte* pInput, short* pLeft, short* pRight);

        public static int GetSamplingFrequency(int size, byte[] input)
        {
            fixed (byte* pInput = input)
            {
                return Mp3Decoder_GetSamplingFrequency(size, pInput);
            }
        }
        [DllImport("libMp3Decoder.so")]
        public static extern int Mp3Decoder_GetSamplingFrequency(int size, byte* input);

    }
}