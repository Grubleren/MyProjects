using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace JH.Applications
{
    public unsafe class SoundCard : FunctionBlock, ISoundCardBase, IObservable<DataObject>
    {
        short[] buffer;
        SoundCardSetup setup;
        double[][] outputData;
        SoundCardDelegate callBack;
        object monitor;
        short []outBuffer;
        byte[] bBuffer;
        double phi;

        public SoundCard(SoundCardDelegate callBack)
        {
            output = new DataObject();
            setup = new SoundCardSetup();
            this.callBack = callBack;
            monitor = new object();
        }

        public void Compute()
        {
            int status = 0;
            try
            {
                while (setup.running)
                {
                    lock (this)
                    {
                        fixed (short* pBuffer = buffer)
                            status = Wait(pBuffer);
                    }

                    // Console.WriteLine(status);
                    for (int j = 0; j < setup.nChannels; j++)
                        for (int i = 0; i < setup.length; i++)
                            outputData[j][i] = buffer[setup.nChannels * i + j] * setup.sesitivity;

                    if (!setup.paused)
                        TraverseSubscribers();
                }

                foreach (IObserver<DataObject> subscriber in subscribers)
                    subscriber.OnCompleted();
            }
            catch
            {
                Monitor.Enter(monitor);
                foreach (IObserver<DataObject> subscriber in subscribers)
                    subscriber.OnError(new Exception(ToString()));
                Monitor.Exit(monitor);
            }
        }

        public override void Reset()
        {
            InitWin(4, 56, 67);
            bool result = Monitor.TryEnter(monitor);
            if (result)
            {
                buffer = new short[setup.length * setup.nChannels];
                outBuffer = new short[setup.length];
                bBuffer = new byte[setup.length * 2];
                Stop();
                callBack(Start(setup.nChannels, setup.length, setup.samplingFrequency));
                StopPlayer();
                Monitor.Exit(monitor);
            }
        }

        public override ISetup Settings
        {
            get
            {
                return (ISetup)setup.Clone();
            }
            set
            {
                SoundCardSetup s = value as SoundCardSetup;

                if (setup == null ||
                    s.length != setup.length ||
                    s.nChannels != setup.nChannels)
                {
                    outputData = new double[s.nChannels+1][];
                    output.dataElements = new DataObjectElement[s.nChannels+1];
                    for (int i = 0; i < s.nChannels+1; i++)
                    {
                        output.dataElements[i] = new DataObjectElement("", i);
                        outputData[i] = new double[s.length];
                        output.dataElements[i].data = outputData[i];
                    }

                    InitPlayer(1, s.length, s.samplingFrequency);

                }

                setup.Copy(s);
            }
        }

        void GenerateOutput()
        {
            for (int i=0;i<outBuffer.Length;i++)
            {
                outBuffer[i] =(short)(20000*Math.Sin(phi));
                phi += 2*Math.PI/setup.samplingFrequency*1000;
            }
            Buffer.BlockCopy(outBuffer,0,bBuffer,0,outBuffer.Length);
        }

        [DllImport("PlayerRecorder1Win32.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern bool Start(int nChannels, int bufferlength, int fs);
        [DllImport("PlayerRecorder1Win32.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern void Stop();
        [DllImport("PlayerRecorder1Win32.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern int Wait(short* pBuffer);

    
        [DllImport("PlayerRecorder1Win32.dll", CallingConvention = CallingConvention.Cdecl)]
    	static extern bool InitPlayer(int nChannels, int bufLen, int fs);
        [DllImport("PlayerRecorder1Win32.dll", CallingConvention = CallingConvention.Cdecl)]
    	static extern void StopPlayer();
        [DllImport("PlayerRecorder1Win32.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern bool Play(int nBuffer, byte* pBuffer);
        [DllImport("Win32Project1.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern bool InitWin(int nChannels, int bufLen, int fs);
    }


}
