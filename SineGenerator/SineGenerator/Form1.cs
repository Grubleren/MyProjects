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
            double f = 1760;
            int length = 60;
            short[] dataLeft = new short[fs * length * 2];
            short[] dataRight = new short[fs * length * 2];

            FileStream streamLeft = new FileStream(@"C:\Users\JHee\Desktop/Left" + f.ToString() + ".wav", FileMode.Create, FileAccess.Write);
            FileStream streamRight = new FileStream(@"C:\Users\JHee\Desktop/Right" + f.ToString() + ".wav", FileMode.Create, FileAccess.Write);
            BinaryWriter writerLeft = new BinaryWriter(streamLeft);
            BinaryWriter writerRight = new BinaryWriter(streamRight);

            WaveIO waveIOLeft = new WaveIO();
            waveIOLeft.SamplingFrequency = fs;
            waveIOLeft.SaveWaveHeader(writerLeft, fs * length, 16, 2);
            WaveIO waveIORight = new WaveIO();
            waveIORight.SamplingFrequency = fs;
            waveIORight.SaveWaveHeader(writerRight, fs * length, 16, 2);

            for (int i = 0; i < fs * length; i++)
            {
                int l = (int)(32000 * Math.Sin(2 * Math.PI / fs * f * i));
                byte[] b =BitConverter.GetBytes(l);
                writerLeft.Write((byte)b[0]);
                writerLeft.Write((byte)b[1]);
                writerLeft.Write((short)0);

                writerRight.Write((short)0);
                int r = (int)(32000 * Math.Sin(2 * Math.PI / fs * f * i));
                b =BitConverter.GetBytes(r);
                writerRight.Write((byte)b[0]);
                writerRight.Write((byte)b[1]);
                //                f += 100.0 / fs;
            }

            writerLeft.Close();
            writerRight.Close();

            Close();
        }
    }
}
