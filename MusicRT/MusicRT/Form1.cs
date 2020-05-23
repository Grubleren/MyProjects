using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JH.Applications
{
    public partial class Form1 : Form
    {
        string musicPath;
        string rtPath;
        string errorPath;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dig = new OpenFileDialog();

            DialogResult result = dig.ShowDialog();
            if (result == DialogResult.OK)
            {
                musicPath = dig.FileName;
                rtPath = Path.GetDirectoryName(musicPath) + "/" + Path.GetFileNameWithoutExtension(musicPath) + " RT.wav";
                Thread thread = new Thread(new ThreadStart(ProcessMusic));
                thread.Start();
            }
        }

        private void ProcessMusic()
        {
            WaveIO waveIO = new WaveIO();
            FileStream musicStream = new FileStream(musicPath, FileMode.Open, FileAccess.Read);
            BinaryReader musicReader = new BinaryReader(musicStream);
            FileStream rtStream = new FileStream(rtPath, FileMode.Create, FileAccess.Write);
            BinaryWriter rtWriter = new BinaryWriter(rtStream);
            waveIO.ReadWaveFileInfo(musicReader);
            musicStream.Seek(waveIO.DataStart, SeekOrigin.Begin);
            int length = 1000;
            int nSamples = 130;
            double[] dat;
            double[] data = new double[length];
            double[] buffer = new double[nSamples];
            double[] delayLine = new double[2 * nSamples - 1];
            double xi;
            double rt;
            double rtMin = double.MaxValue;
            waveIO.SaveWaveHeader(rtWriter, (int)(musicStream.Length / waveIO.BlockAlign - length), 1);
            while (musicStream.Position < musicStream.Length - length * waveIO.BlockAlign)
            {
                waveIO.ReadSamples(musicReader, data);

                for (int i = 0; i < nSamples - 1; i++)
                    delayLine[nSamples + i] = data[i]
;
                dat = delayLine;
                int k = 0;
                for (int i = 0; i < length; i++)
                {
                    if (i == nSamples)
                    {
                        k = nSamples;
                        dat = data;
                    }

                    for (int j = 0; j < nSamples; j++)
                        buffer[j] = dat[i + j - k] / (1 << 16) / 500;

                    rt = -60 / LinearRegression(buffer, nSamples, out xi) / 200;
                    if (rt < 0)
                        rt = 6;
                    if (rt > 6)
                        rt = 6;
                    if (xi<100&& rt<6)
                    rtMin = Math.Min(rt, rtMin);
                    if (rt < 2.5)
                        Console.WriteLine("{0}    {1}", rt, xi);
                    rtWriter.Write((short)(rt * 5000));
                }

                for (int i = 0; i < nSamples; i++)
                    delayLine[i] = data[length - nSamples + i];

            }
            musicReader.Close();
            rtWriter.Close();
        }

        private double LinearRegression(double[] data, int nSamples, out double xi)
        {
            double alpha = 0;
            double beta = 0;

            double sumX = 0;
            double sumX2 = 0;
            double sumY = 0;
            double sumY2 = 0;
            double sumXY = 0;
            int count = 0;

            for (int i = 0; i < nSamples; i++)
            {
                double level = data[i];
                sumX += i;
                sumY += level;
                sumX2 += i * i;
                sumY2 += level * level;
                sumXY += i * level;
                count++;
            }

            alpha = (count * sumXY - sumX * sumY) / (count * sumX2 - sumX * sumX);
            beta = sumY / count - alpha * sumX / count;

            xi = 0;
            for (int i = 0; i < nSamples; i++)
            {
                xi += Math.Pow (data[i]-alpha*i-beta,2);
            }
            xi /= count;

            xi = 1000 * (1 - (Math.Pow((count * sumXY - sumX * sumY), 2) / ((count * sumX2 - sumX * sumX) * (count * sumY2 - sumY * sumY))));

            return alpha;
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
