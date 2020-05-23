using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using JH.Applications;

namespace Blind_RT_logging
{
    public partial class Form1 : Form
    {
        int fs;
        string fileIn;
        string fileLog;
        string fileRT;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            fileIn = @"C:\Users\JHee\Desktop\Coriolan og Udstillingsbilleder\Fredag\coriolan.wav";
            fileLog = "C:/users/jhee/log.wav";
            fileRT = "C:/users/jhee/rt.wav";

            CreateLog(5); // 50 ms logging

            CreateRT(100); // n samples in slope

        }

        void CreateLog(int logInterval)
        {
            FileStream streamIn = new FileStream(fileIn, FileMode.Open, FileAccess.Read);
            BinaryReader readerIn = new BinaryReader(streamIn);

            FileStream streamLog = new FileStream(fileLog, FileMode.Create, FileAccess.Write);
            BinaryWriter writerLog = new BinaryWriter(streamLog);

            WaveIO waveIOin = new WaveIO();
            waveIOin.ReadWaveFileInfo(readerIn);
            fs = waveIOin.SamplingFrequency;
            streamIn.Seek(waveIOin.DataStart, SeekOrigin.Begin);

            int lavg = fs / 1000 * logInterval;
            WaveIO waveIOlog = new WaveIO();
            waveIOlog.SamplingFrequency = fs / lavg;
            waveIOlog.SaveWaveHeader(writerLog, 0, 1);
            int dataStartLog = (int)writerLog.BaseStream.Position;

            int l = (int)waveIOin.DataSize / waveIOin.BlockAlign;
            int P = l / lavg;
            double sum;
            int k = 0;
            while (k < P)
            {
                sum = 0;
                for (int i = 0; i < lavg; i++)
                {
                    double data = readerIn.ReadInt16();
                    if (waveIOin.NumberOfChannels == 2)
                        readerIn.ReadInt16();
                    sum += data * data;
                }
                k++;

                sum /= lavg;
                writerLog.Write((short)(500 * 10 * Math.Log10(sum) - 20000));
            }

            int length = (int)writerLog.BaseStream.Length;
            writerLog.BaseStream.Seek(4, SeekOrigin.Begin);
            writerLog.Write(length - 8);
            writerLog.BaseStream.Seek(dataStartLog - 4, SeekOrigin.Begin);
            writerLog.Write((int)(length - dataStartLog));
            writerLog.Close();
            readerIn.Close();
        }

        void CreateRT(int lslope)
        {
            FileStream streamLog = new FileStream(fileLog, FileMode.Open, FileAccess.Read);
            BinaryReader readerLog = new BinaryReader(streamLog);

            FileStream streamRT = new FileStream(fileRT, FileMode.Create, FileAccess.Write);
            BinaryWriter writerRT = new BinaryWriter(streamRT);

            WaveIO waveIOlog = new WaveIO();
            waveIOlog.ReadWaveFileInfo(readerLog);
            streamLog.Seek(waveIOlog.DataStart, SeekOrigin.Begin);

            WaveIO waveIOrt = new WaveIO();
            waveIOrt.SamplingFrequency = waveIOlog.SamplingFrequency;
            waveIOrt.SaveWaveHeader(writerRT, 0, 1);
            int dataStartrt = (int)writerRT.BaseStream.Position;

            int l = (int)waveIOlog.DataSize / waveIOlog.BlockAlign;
            int P = l - lslope;
            double[] data = new double[lslope];
            int k = 0;
            while (k < P)
            {
                for (int i = 0; i < lslope; i++)
                {
                    data[i] = readerLog.ReadInt16();
                }
                readerLog.BaseStream.Seek(-lslope * 2 + 2, SeekOrigin.Current);
                k++;

                double alpha = CalcRT(data);

                double rt = -60 / (alpha / 500 * waveIOlog.SamplingFrequency);
                if (rt < 0)
                    rt = 0;
                if (rt > 3)
                    rt = 3;
                writerRT.Write((short)(rt * 10000));
            }

            int length = (int)writerRT.BaseStream.Length;
            writerRT.BaseStream.Seek(4, SeekOrigin.Begin);
            writerRT.Write(length - 8);
            writerRT.BaseStream.Seek(dataStartrt - 4, SeekOrigin.Begin);
            writerRT.Write((int)(length - dataStartrt));
            writerRT.Close();
            readerLog.Close();

        }


        double CalcRT(double[] data)
        {
            double sumX = 0;
            double sumX2 = 0;
            double sumY = 0;
            double sumY2 = 0;
            double sumXY = 0;

            for (int i = 0; i < data.Length; i++)
            {
                sumX += i;
                sumX2 += i * i;
                sumY += data[i];
                sumY2 += data[i] * data[i];
                sumXY += i * data[i];
            }

            return (data.Length * sumXY - sumX * sumY) / (data.Length * sumX2 - sumX * sumX);
        }

    }
}
