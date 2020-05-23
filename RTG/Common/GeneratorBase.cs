using System;

namespace JH.Applications
{
    public abstract class RTGeneratorBase : IRTGenerator
    {
        public RTGeneratorBase()
        {
        }

        public virtual void Initialize(int fs, double f0, double f1, double T, int nData)
        {
            this.fs =fs;
            this.T = T;
            this.nData = nData;
            buffer = new byte[4 * nData];
        }

        public abstract byte[] GenerateNextBuffer();

        protected void ToStereoBuffer(short data, int n)
        {
            buffer[4 * n] = (byte)(data & 0xff);
            buffer[4 * n + 1] = (byte)(data >> 8);
            buffer[4 * n + 2] = buffer[4 * n];
            buffer[4 * n + 3] = buffer[4 * n + 1];
        }

        protected Random random = new Random();

        public bool Running
        {
            get { return running; }
            set { running = value; }
        }

        protected void UpdataElapsedTime()
        {
            elapsedTime += 1.0 / fs;
            if (elapsedTime > T)
                running = false;
        }

        protected byte[] buffer;
        protected int nData;
        protected bool running;
        protected double elapsedTime;
        protected int fs;
        protected double T;
    }
}
