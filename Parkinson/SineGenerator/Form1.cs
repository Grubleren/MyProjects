using System;
using System.Windows.Forms;
using System.IO;
using JH.Applications;

namespace SineGenerator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int fs = 48000;
            double f =10000;
            int length = 60;

            FileStream stream = new FileStream(@"C:\Users\JHee\Desktop/Parkinson.wav", FileMode.Create, FileAccess.Write);
            BinaryWriter writer = new BinaryWriter(stream);

            WaveIO waveIO = new WaveIO();
            waveIO.SamplingFrequency = fs;
            waveIO.SaveWaveHeader(writer, fs * length, 16, 2);

            for (int j = 0; j < length / 2 * 5; j++)
            {
                for (int i = 0; i < fs / 5; i++)
                {
                    short l = (short)(30000 * Math.Sin(2 * Math.PI / fs * f * i) * Hanning(fs / 5, i));
                    byte[] b = BitConverter.GetBytes(l);
                    writer.Write((byte)b[0]);
                    writer.Write((byte)b[1]);
                    short r = (short)(30000 * Math.Sin(2 * Math.PI / fs * f * i - Math.PI / 4) * Hanning(fs / 5, i));
                    b = BitConverter.GetBytes(r);
                    writer.Write((byte)b[0]);
                    writer.Write((byte)b[1]);
                }

                for (int i = 0; i < fs / 5; i++)
                {
                    short l = 0;
                    byte[] b = BitConverter.GetBytes(l);
                    writer.Write((byte)b[0]);
                    writer.Write((byte)b[1]);
                    short r = 0;
                    b = BitConverter.GetBytes(r);
                    writer.Write((byte)b[0]);
                    writer.Write((byte)b[1]);
                }
            }
            writer.Close();

            Close();
        }

        double Hanning(int length, int i)
        {
            return 0.5 * (1 - Math.Cos(2 * Math.PI / length * i));
        }
    }
}
