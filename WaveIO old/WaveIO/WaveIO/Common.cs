using System;
using System.Collections.Generic;
using System.Text;

namespace Wave_IO
{
    public partial class WaveIO
    {
        public enum SweepTypes
        {
            Linear,
            Exponential
        }

        SweepTypes sweepType;
        int samplingFrequency;
        double sweepTime;
        double sweepStart;
        double beta;
        double linearSweepStop;

        uint length;
        uint size;
        short format;
        ushort numberOfChannels;
        uint bytesPerSecond;
        ushort blockAlign;
        ushort bitsPerSample;

        long dataStart;
        uint dataSize;

        public WaveIO()
        {
        }

        public WaveIO(SweepTypes sweepType, int samplingFrequency, double sweepTime,
                        double sweepStart, double beta, double linearSweepStop)
        {
            this.sweepType = sweepType;
            this.samplingFrequency = samplingFrequency;
            this.sweepTime = sweepTime;
            this.sweepStart = sweepStart;
            this.beta = beta;
            this.linearSweepStop = linearSweepStop;
        }

        public SweepTypes SweepType
        {
            get { return sweepType; }
            set { sweepType = value; }
        }

        public int SamplingFrequency
        {
            get { return samplingFrequency; }
            set { samplingFrequency = value; }
        }

        public double SweepTime
        {
            get { return sweepTime; }
            set { sweepTime = value; }
        }

        public double SweepStart
        {
            get { return sweepStart; }
            set { sweepStart = value; }
        }

        public double Beta
        {
            get { return beta; }
            set { beta = value; }
        }

        public double SweepStop
        {
            get { return linearSweepStop; }
            set { linearSweepStop = value; }
        }

        public uint Length
        {
            get { return length; }
        }

        public uint Size
        {
            get { return size; }
        }

        public short Format
        {
            get { return format; }
        }

        public ushort NumberOfChannels
        {
            get { return numberOfChannels; }
        }

        public uint BytesPerSecond
        {
            get { return bytesPerSecond; }
        }

        public ushort BlockAlign
        {
            get { return blockAlign; }
        }

        public ushort BitsPerSample
        {
            get { return bitsPerSample; }
        }

        public long DataStart
        {
            get { return dataStart; }
        }

        public uint DataSize
        {
            get { return dataSize; }
        }
    }
}
