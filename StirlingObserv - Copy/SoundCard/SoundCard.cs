using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

namespace JH.Applications
{
    public unsafe class SoundCard : FunctionBlock, ISoundCardBase, IObservable<DataObject>
    {
        short[] buffer;
        short[] mixBuffer;
        short[] outBuffer;
        SoundCardSetup setup;
        double[][] outputData;
        SoundCardDelegate callBack;
        object monitor;
        int outLength;
        double phi;
        double phi0;
        double delta;
        double deltaReset;
        double delta0;
        double T;

        public SoundCard(SoundCardDelegate callBack)
        {
            output = new DataObject();
            setup = new SoundCardSetup();
            this.callBack = callBack;
            monitor = new object();
            double f0 = 10;
            double f1 = 10100;
            T = 1;
            int fs = 48000;

            double S = (f1 - f0) / T;
            delta = -Math.PI * S / fs / fs + 2 * Math.PI * f0 / fs;
            deltaReset = delta;
            phi = 0;
            delta0 = 2 * Math.PI * S / fs / fs;


        }

        public void Compute()
        {
            int status = 0;
            phi = -phi0;
            InitPlayer(2, outLength * 2*2, setup.samplingFrequency);
            try
            {
                for (int k =0;k<T*10+10;k++)
                {
                    lock (this)
                    {
                        fixed (short* pBuffer = buffer)
                            status = Wait(pBuffer);
                    }
                    if (k >= 10)
                    {
                        if(k>1115)
                        {
                            GenerateOutputZero();
                        fixed (short* pBuffer = outBuffer)
                                Play(outLength * 2, pBuffer);
                        }

                        GenerateOutput();
                        fixed (short* pBuffer = outBuffer)
                            Play(outLength * 2, pBuffer);

                        // Console.WriteLine(status);
                        for (int j = 0; j < setup.nChannels; j++)
                            for (int i = 0; i < setup.length; i++)
                                outputData[j][i] = buffer[setup.nChannels * i + j] * setup.sesitivity;
                        for (int j = 0; j < 2; j++)
                            for (int i = 0; i < setup.length; i++)
                                outputData[j + setup.nChannels][i] = mixBuffer[2 * i + j];

                        if (!setup.paused)
                            TraverseSubscribers();

                    }
                }
                setup.running = false;
                StopPlaying();
                Reset();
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
            bool result = Monitor.TryEnter(monitor);
            if (result)
            {
                outLength = setup.length * 2;
                buffer = new short[outLength];
                mixBuffer = new short[outLength];
                outBuffer = new short[outLength];
                Stop();
                callBack(Start(setup.nChannels, setup.length, setup.samplingFrequency));
                Monitor.Exit(monitor);
                phi = 0;
                delta = deltaReset;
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
                    outputData = new double[3][];
                    output.dataElements = new DataObjectElement[3];
                    for (int i = 0; i < 3; i++)
                    {
                        output.dataElements[i] = new DataObjectElement("", i);
                        outputData[i] = new double[s.length];
                        output.dataElements[i].data = outputData[i];
                    }
                }
               
                setup.Copy(s);
            }
        }

        void GenerateOutput()
        {
            double deltaStart = delta;
            double phiStart = phi;
            for (int i = 0; i < mixBuffer.Length / 2; i++)
            {
                mixBuffer[2 * i + 1] = (short)(20000 * Math.Sin(phi + phi0));
                mixBuffer[2 * i] = 0;
                delta += delta0;
                phi += delta;
            }
            Buffer.BlockCopy(mixBuffer, 0, outBuffer, 0, outBuffer.Length * 2);
            delta = deltaStart;
            phi = phiStart;
            for (int i = 0; i < mixBuffer.Length / 2; i++)
            {
                mixBuffer[2 * i] = (short)(20000 * Math.Cos(phi + phi0));
                delta += delta0;
                phi += delta;
            }
        }

        void GenerateOutputZero()
        {
            double deltaStart = delta;
            double phiStart = phi;
            for (int i = 0; i < mixBuffer.Length / 2; i++)
            {
                mixBuffer[2 * i + 1] = (short)(20000 * Math.Sin(phi + phi0));
                mixBuffer[2 * i] = 0;
                delta += delta0;
                phi += delta;
                outBuffer[2 * i] = 0;
                outBuffer[2 * i+1] = 0;
            }

            delta = deltaStart;
            phi = phiStart;
            for (int i = 0; i < mixBuffer.Length / 2; i++)
            {
                mixBuffer[2 * i] = (short)(20000 * Math.Cos(phi + phi0));
                delta += delta0;
                phi += delta;
            }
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
        static extern int Play(int nBuffer, short* pBuffer);
        [DllImport("PlayerRecorder1Win32.dll", CallingConvention = CallingConvention.Cdecl)]
        static extern bool StopPlaying();
    }


}
