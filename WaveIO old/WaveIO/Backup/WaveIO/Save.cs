using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using IPPWrapper;

namespace Wave_IO
{
    public partial class WaveIO
    {
        public void SaveRealData(string path, double[] result, double scale)
        {
            FileStream stream = new FileStream(path, FileMode.Create);
            BinaryWriter writer = new BinaryWriter(stream);
            SaveWaveHeader(writer, result.Length, 1);
            for (int i = 0; i < result.Length; i++)
                writer.Write((short)(result[i] * scale));
            AddSweepChunck(writer);
            writer.Close();
        }

        public void SaveComplexData(string path, Complex[] result, double scale)
        {
            FileStream stream = new FileStream(path, FileMode.Create);
            BinaryWriter writer = new BinaryWriter(stream);
            SaveWaveHeader(writer, result.Length, 2);
            for (int i = 0; i < result.Length; i++)
            {
                writer.Write((short)(result[i].re * scale));
                writer.Write((short)(result[i].im * scale));
            }
            AddSweepChunck(writer);
            writer.Close();
        }

        public void SaveRealPart(string path, Complex[] result, double scale)
        {
            FileStream stream = new FileStream(path, FileMode.Create);
            BinaryWriter writer = new BinaryWriter(stream);
            SaveWaveHeader(writer, result.Length, 1);
            for (int i = 0; i < result.Length; i++)
                writer.Write((short)(result[i].re * scale));
            AddSweepChunck(writer);
            writer.Close();
        }

        public void SaveImagPart(string path, Complex[] result, double scale)
        {
            FileStream stream = new FileStream(path, FileMode.Create);
            BinaryWriter writer = new BinaryWriter(stream);
            SaveWaveHeader(writer, result.Length, 1);
            for (int i = 0; i < result.Length; i++)
                writer.Write((short)(result[i].im * scale));
            AddSweepChunck(writer);
            writer.Close();
        }

        public void SaveMagnitude(string path, Complex[] data, double scale)
        {
            double[] result = new double[data.Length];

            for (int i = 0; i < result.Length; i++)
            {
                result[i] = 10 * Math.Log10(Math.Pow(data[i].re, 2) + Math.Pow(data[i].im, 2)) * 500 + 20000;
            }

            FileStream stream = new FileStream(path, FileMode.Create);
            BinaryWriter writer = new BinaryWriter(stream);
            SaveWaveHeader(writer, result.Length, 1);
            for (int i = 0; i < result.Length; i++)
            {
                double d = result[i] * scale;
                short s;
                if (double.IsInfinity(d) || double.IsNaN(d))
                    s = short.MinValue;
                else
                    s = (short)d;
                writer.Write(s);
            }
            AddSweepChunck(writer);
            writer.Close();
        }

        public void SavePhase(string path, Complex[] data)
        {
            double[] phase = new double[data.Length];
            double pOld = Math.Atan2(data[0].im, data[0].re);
            for (int i = 1; i < phase.Length; i++)
            {
                double p = Math.Atan2(data[i].im, data[i].re);
                phase[i] = phase[i - 1] + (p - pOld);
                if (p - pOld > Math.PI)
                    phase[i] -= 2 * Math.PI;
                if (pOld - p > Math.PI)
                    phase[i] += 2 * Math.PI;
                pOld = p;
            }
            FileStream stream = new FileStream(path, FileMode.Create);
            BinaryWriter writer = new BinaryWriter(stream);
            SaveWaveHeader(writer, phase.Length, 1);
            for (int i = 0; i < phase.Length; i++)
                writer.Write((short)(((phase[i]/* - (double)i / phase.Length * 10000*/)) * 10));
            AddSweepChunck(writer);
            writer.Close();
        }

        public void SaveWaveHeader(BinaryWriter writer, int dataLength, short noChannels)
        {
            short bitsPerSample = 16;
            short blockAllign = (short)(noChannels * bitsPerSample / 8);
            int size = blockAllign * dataLength;       

            writer.Write((uint)0x46464952);                 // "RIFF"
            writer.Write(36 + size);                        // Total file size - 8, (Header length - 8 = 36)
            writer.Write((uint)0x45564157);                 // "WAVE"
            writer.Write((uint)0x20746d66);                 // "fmt "
            writer.Write((uint)16);                         // "fmt " chunck size = 16
            writer.Write((ushort)1);                        // Format (no compression = 1)
            writer.Write(noChannels);
            writer.Write(samplingFrequency);
            writer.Write(blockAllign * samplingFrequency);
            writer.Write(blockAllign);
            writer.Write(bitsPerSample);
            writer.Write((uint)0x61746164);                 // "data"
            writer.Write((uint)(size));                     // "data" chunck size
        }

        public void AddSweepChunck(BinaryWriter writer)
        {
            switch (sweepType)
            {
                case SweepTypes.Linear:
                    SaveLSweepChunck(writer, sweepTime, sweepStart, linearSweepStop);
                    break;
                case SweepTypes.Exponential:
                    SaveESweepChunck(writer, sweepTime, sweepStart, beta);
                    break;
            }
        }

        public void SaveESweepChunck(BinaryWriter writer, double sweepTime, double sweepStart, double beta)
        {
            writer.Write((uint)0x20777365);                 // "esw "
            writer.Write((uint)24);                         // "esw " chunck size = 24
            writer.Write(sweepTime);
            writer.Write(sweepStart);
            writer.Write(beta);
            int size = (int)writer.BaseStream.Length - 8;
            writer.Seek(4, SeekOrigin.Begin);
            writer.Write(size);
        }

        public void SaveLSweepChunck(BinaryWriter writer, double sweepTime, double sweepStart, double sweepStop)
        {
            writer.Write((uint)0x2077736c);                 // "lsw "
            writer.Write((uint)24);                         // "lsw " chunck size = 24
            writer.Write(sweepTime);
            writer.Write(sweepStart);
            writer.Write(sweepStop);
            int size = (int)writer.BaseStream.Length - 8;
            writer.Seek(4, SeekOrigin.Begin);
            writer.Write(size);
        }
    }
}
