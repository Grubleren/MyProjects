using System;
using System.Windows.Forms;
using System.IO;
using System.Threading;

using User.Wave_IO;

namespace TachoTest
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
//            FileStream stream = new FileStream(@"..\..\..\Tacho2250-16bit-20Hz.wav", FileMode.Open, FileAccess.Read);
            FileStream stream = new FileStream(@"C:\Users\jhee\Desktop\TurboMeca\Project 021.FFT.Project\Soundrec 1.wav", FileMode.Open, FileAccess.Read);
            BinaryReader reader = new BinaryReader(stream);

            WaveIO waveIO = new WaveIO();
            waveIO.ReadWaveFileInfo(reader);

            long dataStart = waveIO.DataStart;
            long dataSize = waveIO.DataSize;

            stream.Seek(dataStart, SeekOrigin.Begin);
            double[] high = new double[dataSize / waveIO.BlockAlign];
            double[] lsb = new double[dataSize / waveIO.BlockAlign];
            int j = 0;

            for (int i = 0; i < dataSize / waveIO.BlockAlign; i++)
            {
                byte tachoData = (byte)(reader.ReadByte() & 0x01);
                byte dummy = reader.ReadByte();
                if ( waveIO.BlockAlign == 3)
                    dummy = reader.ReadByte();
                if (tachoData == 1)
                {
                    high[j] = i;
                    lsb[i] = 32767;
                    j++;
                }
            }

            double[] diff = new double[j];
            double[] difff = new double[j];
            for (int i = 0; i < j - 1; i++)
            {
                diff[i] = 1/(high[i + 1] - high[i]);
            }
            for (int i = 0; i < j - 1; i++)
            {
                difff[i] = diff[i + 1] - diff[i];
            }

            WaveIO waveIO1 = new WaveIO();
            waveIO1.SamplingFrequency = waveIO.SamplingFrequency;

            waveIO1.SaveRealData("C:/out.wav", diff, 200000);

            stream.Close();
        }
    }
}
