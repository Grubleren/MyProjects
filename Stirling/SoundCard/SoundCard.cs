using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Rnd = JH.Applications;

namespace JH.Applications
{
    public unsafe class SoundCard : SoundCardBase
    {
        private BufferData output;
        private short[] buffer;
        private bool newData;

        public SoundCard(DataType dataType)
        {
            output = new BufferData(dataType);
        }

        public override void Compute()
        {
            output.newData = false;
            if (newData)
            {
                newData = false;
                output.newData = true;
            }
        }

        public void Go()
        {
            while (true)
            {
                IntPtr pBuffer = new IntPtr();
                pBuffer = Wait();
                if (!dataRequested)
                    Console.WriteLine("Sound card GAP");
                Marshal.Copy(pBuffer, buffer, 0, buffer.Length);
                for (int i = 0; i < setup.bufferSize; i++)
                    output.buffer[i] = buffer[2*i+1]/2;
                newData = true;
            }
        }

        public override void Reset()
        {
            dataRequested = true;
            Stop();
            Start();
            output.newData = false;
            Thread thread = new Thread(new ThreadStart(Go));
            thread.Start();
        }

        public override void UpdateSettings()
        {
            output.Allocate(setup.bufferSize);
            buffer = new short[setup.bufferSize*2];
        }

        public override void SetInput(FunctionBlockData measureData)
        {
        }

        public override FunctionBlockData GetOutput()
        {
            return output;
        }

        [DllImport("RecorderWin32.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern void Start();
        [DllImport("RecorderWin32.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern void Stop();
        [DllImport("RecorderWin32.dll", CallingConvention = CallingConvention.Cdecl)]
        private static extern IntPtr Wait();
}


}
