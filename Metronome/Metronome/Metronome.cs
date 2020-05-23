using System;
using System.IO;

namespace JH.Applications
{
    public class MetronomeBeat : RTGeneratorBase
    {
        private int blockStart;
        double[] data;
        int count;
        int nextSample;
        int delay;
        int beat;
        int del;
        bool running;

        public MetronomeBeat()
        {
            random = new Random();
        }

        public override void InitializeTables(double f0, double f1, double T)
        {
            FileStream stream = new FileStream("c:/users/jhee/desktop/beat.wav", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);
            WaveIO waveIO = new WaveIO();
            waveIO.ReadWaveFileInfo(reader);
            stream.Seek(waveIO.DataStart, SeekOrigin.Begin);
            data = new double[waveIO.DataSize / waveIO.BlockAlign];
            waveIO.ReadSamples(reader, data);
            samplingFrequency = waveIO.SamplingFrequency;
            bufferSize = 0x00010000;

            int sweepLength = (int)(samplingFrequency * T);
            noBlocksToPlay = (int)Math.Ceiling((double)sweepLength / bufferSize);
            bufferSizeLast = sweepLength % bufferSize;
            if (bufferSizeLast == 0)
                bufferSizeLast = bufferSize;

            buffer = new short[2][];
            buffer[0] = new short[bufferSize];
            buffer[1] = new short[bufferSize];
        }

        public override void Initialize()
        {
            base.Initialize();
            blockStart = 0;
            nextSample = 0;
            count = 0;
        }

        public bool Running
        {
            set { running = value; }
        }
        public double Beat
        {
            set
            {
                beat = (int)(60 / value * samplingFrequency * 1000);
            }
        }

        public int Delay
        {
            set
            {
                lock (this)
                {
                    delay = (int)(value * samplingFrequency / 1000);
                    if (!running)
                    del = delay;
                }
            }
        }

        public override void GenerateNextBuffer()
        {
            lock (this)
            {
                short[] buf = buffer[activeBuffer];

                for (int n = 0; n < bufferSize; n++)
                {
                    if (count >= del && count < data.Length + del)
                    {
                        buf[n] = (short)(data[nextSample] / (1 << 16));
                        nextSample++;
                    }
                    else
                    {
                        buf[n] = 0;
                        nextSample = 0;
                    }
                    count++;
                    if (count >= beat)
                    {
                        del = delay;
                        count = 0;
                    }
                }
                blockStart += bufferSize;
                blockCounter++;
                activeBuffer = activeBuffer == 0 ? 1 : 0;
            }
        }
    }
}
